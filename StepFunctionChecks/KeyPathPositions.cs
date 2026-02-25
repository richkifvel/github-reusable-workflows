using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using KeyPathsToLocationInfo = System.Collections.Generic.Dictionary<string, StepFunctionChecks.TokenLocationInfo>;

namespace StepFunctionChecks;

internal static class KeyPathPositions
{
    internal static KeyPathsToLocationInfo? CreateMappingFromPathsToLocations(string text, FileInfo filePath)
    {
        return filePath.Extension is ".yml" or ".yaml"
            ? null
            : CreateMappingFromJsonPathsToLocations(text, filePath);
    }

    private static KeyPathsToLocationInfo CreateMappingFromJsonPathsToLocations(
        [StringSyntax(StringSyntaxAttribute.Json)] string jsonText, FileInfo filePath)
    {
        var jsonPathsToLocationInfo = new KeyPathsToLocationInfo();

        var jsonReader = new JsonTextReader(new StringReader(jsonText));
        while (jsonReader.Read())
            switch (jsonReader.TokenType)
            {
                case JsonToken.PropertyName:
                    jsonPathsToLocationInfo.Add(jsonReader.Path, new TokenLocationInfo
                    {
                        FilePath = filePath.FullName,
                        JsonPath = jsonReader.Path,
                        LineNumber = jsonReader.LineNumber,
                        LineEndPosition = jsonReader.LinePosition,
                        Value = (string)jsonReader.Value!
                    });
                    break;
                case JsonToken.StartObject:
                    if (!jsonPathsToLocationInfo.ContainsKey(jsonReader.Path))
                        jsonPathsToLocationInfo.Add(jsonReader.Path,
                            new TokenLocationInfo(jsonReader.LinePosition - 1)
                            {
                                FilePath = filePath.FullName,
                                JsonPath = jsonReader.Path,
                                LineNumber = jsonReader.LineNumber,
                                LineEndPosition = jsonReader.LinePosition
                            });
                    break;
            }

        return jsonPathsToLocationInfo;
    }
}

internal class TokenLocationInfo
{
    private readonly int? _lineStartPositionOverride;

    internal TokenLocationInfo(int? lineStartPositionOverride = null)
    {
        _lineStartPositionOverride = lineStartPositionOverride;
    }

    public required string FilePath { get; init; }
    public required int LineNumber { get; init; }
    public required int LineEndPosition { get; init; }
    public required string JsonPath { get; init; }
    public string? Value { get; init; }
    public int Length => Value?.Length ?? 1;
    public int LineStartPosition => _lineStartPositionOverride ?? LineEndPosition - Length - 2;
}