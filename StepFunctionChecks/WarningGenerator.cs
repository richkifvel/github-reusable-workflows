using gfs.YamlDotNet.YamlPath;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Octokit;
using OneOf;
using YamlDotNet.RepresentationModel;
using YamlDotNet.Serialization;
using KeyPathsToLocationInfo = System.Collections.Generic.Dictionary<string, StepFunctionChecks.TokenLocationInfo>;

namespace StepFunctionChecks;

internal enum Priority
{
    High,
    Medium,
    Low
}

[Flags]
public enum WarningKind
{
    MissingComment,
    MissingTimeout,
    MissingRetry,
    MissingRetryAndCatch,
    InsufficientErrorHandling,
    InvalidStepFunction,
    ErrorWhileProcessing,
}

internal static class StepFunctionErrorEquals
{
    private static readonly string[] LambdaErrors =
    {
        "Lambda.ServiceException",
        "Lambda.AWSLambdaException",
        "Lambda.SdkClientException",
        "States.Timeout",
    };

    private static readonly string[] EcsErrors =
    {
        "Ecs.SdkClientException",
        "Ecs.ServerException",
    };

    private static readonly string[] SqsErrors =
    {
        "SQS.SdkClientException",
        "SQS.AmazonSQSException",
    };

    private static readonly string[] ElastiCacheErrors =
    {
        "ElastiCache.SdkClientException",
        "ElastiCache.ElastiCacheException",
    };

    private static bool IsService(this string? resource, string service) =>
        resource != null && (resource.StartsWith($"arn:aws:{service}") ||
                             resource.StartsWith($"arn:aws:states:::{service}") ||
                             resource.StartsWith($"arn:aws:states:::aws-sdk:{service}"));

    public static string[] AppropriateErrors(string? resource)
    {
        if (resource.IsService("lambda"))
        {
            return LambdaErrors;
        }

        if (resource.IsService("ecs"))
        {
            return EcsErrors;
        }

        if (resource.IsService("sqs"))
        {
            return SqsErrors;
        }

        if (resource.IsService("elasticache"))
        {
            return ElastiCacheErrors;
        }


        return new[] { "States.ALL" };
    }
}

internal class StateWarning
{
    private object RetryExample => new
    {
        Retry = new object[]
        {
            new
            {
                ErrorEquals = StepFunctionErrorEquals.AppropriateErrors(Resource),
                BackoffRate = 2,
                IntervalSeconds = 2,
                MaxAttempts = 8,
                JitterStrategy = "FULL"
            }
        }
    };

    private string RetryExampleJson => JsonConvert.SerializeObject(RetryExample, Formatting.Indented);
    private string RetryExampleYaml => new Serializer().Serialize(RetryExample);

    public required WarningKind WarningKind { get; init; }
    public string? Comment { get; init; }
    public required FileInfo FilePath { get; init; }
    public string? StateType { get; init; }
    public string? StateName { get; init; }
    public required string Description { get; init; }
    public string? Resource { get; init; }
    public required Priority Priority { get; init; }
    public required TokenLocationInfo TokenLocationInfo { get; init; }
    public bool IsIgnored => Comment?.ToLower().Contains($"ignore {WarningKind.ToString().ToLower()} because ") ?? false;

    public NewCheckRunAnnotation ToGitHubAnnotation()
    {
        var relativePath = Path.GetRelativePath(Directory.GetCurrentDirectory(), FilePath.FullName);

        var isYaml = FilePath.Extension is ".yml" or ".yaml";
        
        var relevantRetryExample = isYaml switch
        {
            true => RetryExampleYaml,
            _ => RetryExampleJson,
        };

        var suggestion = WarningKind switch
        {
            WarningKind.MissingRetry or WarningKind.MissingRetryAndCatch =>
                $"""

                 Consider adding a retry. For example:
                 {relevantRetryExample}
                 Note: "JitterStrategy": "FULL" will half delay time on average.
                 """,
            WarningKind.MissingTimeout => "\nConsider adding \"TimeoutSeconds\": <integer>",
            _ => "",
        };

        var emoji = Priority switch
        {
            Priority.High => "❗⚠️❗",
            Priority.Medium => "⚠️",
            Priority.Low => "ℹ️️",
            _ => throw new ArgumentOutOfRangeException()
        };

        var path = TokenLocationInfo.JsonPath.Any() ? TokenLocationInfo.JsonPath : "Top level";

        var ignoreLocal = WarningKind == WarningKind.MissingComment
            ? ""
            : isYaml
                ? $"""

                   This issue can be ignored here with `Comment: Ignore {WarningKind.ToString()} because ...`
                   """
                : $"""

                   This issue can be ignored here with `"Comment": "Ignore {WarningKind.ToString()} because ..."`
                   """;

        return new NewCheckRunAnnotation(
            path: relativePath,
            startLine: TokenLocationInfo.LineNumber,
            endLine: TokenLocationInfo.LineNumber,
            annotationLevel: CheckAnnotationLevel.Warning,
            message: $"""
                      {emoji} Issue: {Description}
                      at {path}{suggestion}{ignoreLocal}
                      To ignore this issue globally pass in to this program --ignore {WarningKind.ToString()}
                      """
        );
    }
}

internal class WarningGenerator
{
    private readonly KeyPathsToLocationInfo? _jsonPathsToLocationInfo;
    private readonly FileInfo _path;
    private YamlNode? _rootNode;

    private WarningGenerator(FileInfo path, KeyPathsToLocationInfo? jsonPathsToLocationInfo)
    {
        _path = path;
        _jsonPathsToLocationInfo = jsonPathsToLocationInfo;
    }

    internal static List<StateWarning> GenerateWarnings(
        string fileText,
        FileInfo fileInfo,
        List<WarningKind>? ignoredWarningKinds = null)
    {
        Console.WriteLine($"Generating warnings for {fileInfo.FullName}");

        var warnings = new List<StateWarning>();

        try
        {
            var filesToJsonPathToLocations = KeyPathPositions.CreateMappingFromPathsToLocations(fileText, fileInfo);
            warnings.AddRange(new WarningGenerator(fileInfo, filesToJsonPathToLocations).GetWarningsFromStateMachine(fileText));
        }
        catch (YamlDotNet.Core.YamlException exception)
        {
            warnings.Add(
                new()
                {
                    WarningKind = WarningKind.ErrorWhileProcessing,
                    FilePath = fileInfo,
                    Description = "YAML parsing error while processing this file.\n" +
                                  "Potentially contains invalid YAML such as templated values which should be substituted.\n" +
                                  "Substitution can be done via input to this program.\n\n" + exception,
                    Priority = Priority.High,
                    TokenLocationInfo = new TokenLocationInfo
                    {
                        FilePath = fileInfo.FullName,
                        LineNumber = exception.Start.Line,
                        LineEndPosition = exception.Start.Column,
                        JsonPath = "",
                    }
                }
            );
        }
        catch (JsonReaderException exception)
        {
            warnings.Add(
                new()
                {
                    WarningKind = WarningKind.ErrorWhileProcessing,
                    FilePath = fileInfo,
                    Description = "JSON parsing error while processing this file.\n" +
                                  "Potentially contains invalid JSON such as templated values which should be substituted.\n" +
                                  "Substitution can be done via input to this program.\n\n" + exception,
                    Priority = Priority.High,
                    TokenLocationInfo = new TokenLocationInfo
                    {
                        FilePath = fileInfo.FullName,
                        LineNumber = exception.LineNumber,
                        LineEndPosition = exception.LinePosition,
                        JsonPath = exception.Path ?? "",
                    }
                }
            );
        }
        catch (Exception exception)
        {
            warnings.Add(
                new()
                {
                    WarningKind = WarningKind.ErrorWhileProcessing,
                    FilePath = fileInfo,
                    Description = $"Error while processing this file.\n\n{exception}",
                    Priority = Priority.High,
                    TokenLocationInfo = new TokenLocationInfo
                    {
                        FilePath = fileInfo.FullName,
                        LineNumber = 0,
                        LineEndPosition = 0,
                        JsonPath = "",
                    }
                }
            );
        }

        Console.WriteLine($"Total of {warnings.Count} warnings before filtering");

        ignoredWarningKinds ??= new List<WarningKind>();
        var warningsWithoutGlobalIgnores = warnings
            .Where(warning => !ignoredWarningKinds.Contains(warning.WarningKind))
            .ToList();

        Console.WriteLine($"Total of {warningsWithoutGlobalIgnores.Count} warnings after global filtering");

        var warningsWithoutLocalIgnores = warningsWithoutGlobalIgnores
            .Where(warning => !warning.IsIgnored)
            .ToList(); // Chill, this doesn't need to be 100% efficient

        Console.WriteLine($"Total of {warningsWithoutLocalIgnores.Count} warnings after local filtering");


        return warningsWithoutLocalIgnores;
    }

    private IEnumerable<StateWarning> GetWarningsFromStateMachine(string fileText)
    {
        if (_path.Extension is ".yml" or ".yaml")
        {
            return GetWarningsFromStateMachineYaml(fileText);
        }

        return GetWarningsFromStateMachineJson(JObject.Parse(fileText));
    }

    private TokenLocationInfo GetTokenLocationInfo(string documentPath)
    {
        if (_rootNode is not null)
        {
            var yamlDocumentPath = documentPath.Replace("[", ".").Replace("]", "").Replace("'", "");
            
            var yamlNodes = _rootNode.Query(yamlDocumentPath);
            var yamlNode = yamlNodes.First();
            return new TokenLocationInfo(yamlNode.Start.Column)
            {
                FilePath = _path.FullName,
                LineNumber = yamlNode.Start.Line,
                LineEndPosition = yamlNode.End.Column,
                JsonPath = documentPath,
            };
        }
        return _jsonPathsToLocationInfo![documentPath];
    }
    
    private IEnumerable<StateWarning> GetWarningsFromStateMachineYaml(string yamlText)
    {
        var yamlStream = new YamlStream();
        yamlStream.Load(new StringReader(yamlText));
        _rootNode = yamlStream.Documents[0].RootNode;
        
        var deserializer = new DeserializerBuilder().Build();
        var yamlObject = deserializer.Deserialize(yamlText);

        var serializer = new SerializerBuilder()
            .JsonCompatible()
            .Build();

        var jsonText = serializer.Serialize(yamlObject);

        return GetWarningsFromStateMachineJson(JObject.Parse(jsonText));
    }

    private OneOf<T, StateWarning> ConvertOrWarning<T>(string name, JObject parent, string? comment = null)
    {
        var jsonItem = parent[name];
        return ConvertOrWarning<T>(name, jsonItem, parent, comment);
    }

    private OneOf<T, StateWarning> ConvertOrWarning<T>(string name, JToken? jsonItem, JObject parent, string? comment = null)
    {
        return jsonItem switch
        {
            null => new StateWarning
            {
                WarningKind = WarningKind.InvalidStepFunction,
                Comment = comment,
                FilePath = _path,
                Description = $"Missing {name}",
                Priority = Priority.High,
                TokenLocationInfo = GetTokenLocationInfo(parent.Path)
            },
            T thingOfExpectedType => thingOfExpectedType,
            _ => new StateWarning
            {
                WarningKind = WarningKind.InvalidStepFunction,
                Comment = comment,
                FilePath = _path,
                Description = $"Expected States to be of type {typeof(T)} but it is of type: {jsonItem.GetType()}",
                Priority = Priority.High,
                TokenLocationInfo = GetTokenLocationInfo(jsonItem.Path)
            }
        };
    }

    // TODO: This is ridiculously verbose. Find a significantly better way of doing this. Probably something smart.
    private IEnumerable<StateWarning> GetWarningsFromStateMachineJson(JObject stateMachineJson, bool hasTimeoutSecondsField = true)
    {
        var stateMachineComment = stateMachineJson["Comment"]?.Value<string>();
        if (stateMachineComment is null)
        {
            yield return new StateWarning
            {
                WarningKind = WarningKind.MissingComment,
                FilePath = _path,
                Description = "Has no Comment",
                Priority = Priority.Low,
                TokenLocationInfo = GetTokenLocationInfo(stateMachineJson.Path)
            };
        }

        if (hasTimeoutSecondsField)
        {
            var stateMachineTimeout = stateMachineJson["TimeoutSeconds"]?.Value<string>();

            if (stateMachineTimeout is null)
            {
                yield return new StateWarning
                {
                    WarningKind = WarningKind.MissingTimeout,
                    Comment = stateMachineComment,
                    FilePath = _path,
                    Description = "Has no Timeout",
                    Priority = Priority.Medium,
                    TokenLocationInfo = GetTokenLocationInfo(stateMachineJson.Path)
                };
            }
        }

        var states = ConvertOrWarning<JObject>("States", stateMachineJson, stateMachineComment);

        if (states.IsT1)
        {
            yield return states.AsT1;
            yield break;
        }

        foreach (var (stateName, stateOrNull) in states.AsT0)
        {
            var state = ConvertOrWarning<JObject>("State", stateOrNull, stateMachineJson);

            if (state.IsT1)
            {
                yield return state.AsT1;
                yield break;
            }

            var stateObject = state.AsT0;

            var stateType = stateObject["Type"]?.Value<string>();
            var resource = stateObject["Resource"]?.Value<string>();
            var stateComment = stateObject["Comment"]?.Value<string>();

            switch (stateType)
            {
                case "Parallel":
                    var branches = ConvertOrWarning<JArray>("Branches", stateObject, stateComment);

                    foreach (var errorHandlingWarning in
                             CheckRetryAndCatch(stateObject, stateComment, stateName, stateType, resource))
                        yield return errorHandlingWarning;

                    if (branches.IsT1)
                    {
                        yield return branches.AsT1;
                        yield break;
                    }

                    foreach (var branch in branches.AsT0)
                    {
                        var branchObject = ConvertOrWarning<JObject>("Branch", branch, stateObject);

                        if (branchObject.IsT1)
                        {
                            yield return branchObject.AsT1;
                            yield break;
                        }

                        if (branchObject.IsT0)
                        {
                            foreach (var branchState in
                                     GetWarningsFromStateMachineJson(branchObject.AsT0, hasTimeoutSecondsField: false))
                                yield return branchState;
                            break;
                        }
                    }

                    break;
                case "Map":
                    var iterator = ConvertOrWarning<JObject>("Iterator", stateObject);
                    var itemProcessor = ConvertOrWarning<JObject>("ItemProcessor", stateObject);

                    JObject map;

                    switch (iterator.Value, itemProcessor.Value)
                    {
                        case (StateWarning iteratorWarning, StateWarning itemProcessorWarning):
                            yield return iteratorWarning;
                            yield return itemProcessorWarning;
                            continue;
                        case (StateWarning, JObject itemProcessorObject):
                            map = itemProcessorObject;
                            break;
                        case (JObject iteratorObject, StateWarning):
                            map = iteratorObject;
                            break;
                        case (JObject, JObject):
                            yield return new StateWarning
                            {
                                WarningKind = WarningKind.InvalidStepFunction,
                                Comment = stateComment,
                                FilePath = _path,
                                Description = "Map has both Iterator and ItemProcessor",
                                Priority = Priority.High,
                                TokenLocationInfo = GetTokenLocationInfo(stateObject.Path)
                            };
                            continue;
                        default:
                            continue;
                    }

                    foreach (var errorHandlingWarning in CheckRetryAndCatch(map, stateComment, stateName, stateType, resource))
                        yield return errorHandlingWarning;


                    foreach (var mapState in GetWarningsFromStateMachineJson(map, hasTimeoutSecondsField: false))
                        yield return mapState;

                    break;
                case "Task":
                    var stateTimeout = stateObject["TimeoutSeconds"]?.Value<string>();
                    if (stateTimeout is null)
                    {
                        yield return new StateWarning
                        {
                            WarningKind = WarningKind.MissingTimeout,
                            Comment = stateComment,
                            StateName = stateName,
                            StateType = stateType,
                            Resource = resource,
                            FilePath = _path,
                            Description = "Has no Timeout",
                            Priority = Priority.Medium,
                            TokenLocationInfo = GetTokenLocationInfo(stateObject.Path)
                        };
                    }

                    foreach (var errorHandlingWarning in CheckRetryAndCatch(stateObject, stateComment, stateName, stateType,
                                 resource))
                        yield return errorHandlingWarning;

                    break;
                case null:
                    yield return new StateWarning
                    {
                        WarningKind = WarningKind.InvalidStepFunction,
                        Comment = stateComment,
                        StateName = stateName,
                        StateType = stateType,
                        Resource = resource,
                        FilePath = _path,
                        Description = "Expected a state Type but it is null or missing.",
                        Priority = Priority.High,
                        TokenLocationInfo = GetTokenLocationInfo(stateObject.Path)
                    };
                    break;
            }
        }
    }

    private IEnumerable<StateWarning> CheckRetryAndCatch(JObject stateMachineItem, string? stateComment, string stateName,
        string stateType,
        string? resource)
    {
        var retries = ConvertOrWarning<JArray>("Retry", stateMachineItem, stateComment);
        var catches = ConvertOrWarning<JArray>("Catch", stateMachineItem, stateComment);

        if (catches.IsT1 && retries.IsT1)
            yield return new StateWarning
            {
                WarningKind = WarningKind.MissingRetryAndCatch,
                Comment = stateComment,
                StateName = stateName,
                StateType = stateType,
                Resource = resource,
                FilePath = _path,
                Description = "No Retry and no Catch",
                Priority = Priority.High,
                TokenLocationInfo = GetTokenLocationInfo(stateMachineItem.Path)
            };
        else if (retries.IsT1)
            yield return new StateWarning
            {
                WarningKind = WarningKind.MissingRetry,
                Comment = stateComment,
                StateName = stateName,
                StateType = stateType,
                Resource = resource,
                FilePath = _path,
                Description = "No Retry",
                Priority = Priority.Medium,
                TokenLocationInfo = GetTokenLocationInfo(stateMachineItem.Path)
            };

        if (retries.IsT0)
        {
            var errorsHandled = retries.AsT0
                // The null suppression below manifests as lacking appropriate error handling
                .SelectMany<JToken, JToken>(retry => retry["ErrorEquals"]!)
                .Select(error => error.Value<string>())
                .Where(error => error is not null);

            var appropriateErrors = StepFunctionErrorEquals.AppropriateErrors(resource);


            var appropriateErrorsNotHandled =
                appropriateErrors
                    .Where(appropriateError =>
                        !errorsHandled.Contains(appropriateError))
                    .ToList();

            if (appropriateErrorsNotHandled.Any() && !errorsHandled.Contains("States.ALL"))
            {
                yield return new StateWarning
                {
                    WarningKind = WarningKind.InsufficientErrorHandling,
                    Comment = stateComment,
                    StateName = stateName,
                    StateType = stateType,
                    Resource = resource,
                    FilePath = _path,
                    Description = "Retries do not cover all recommended errors.\n" +
                                  $"Errors not handled: {JsonConvert.SerializeObject(appropriateErrorsNotHandled)}",
                    Priority = Priority.Medium,
                    TokenLocationInfo = GetTokenLocationInfo(stateMachineItem.Path)
                };
            }
        }
    }
}