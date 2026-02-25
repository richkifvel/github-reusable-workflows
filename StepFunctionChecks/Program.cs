using System.Text;
using CommandLine;
using StepFunctionChecks;

return await Parser.Default.ParseArguments<Options>(args)
    .MapResult(options => Run(new ParsedOptions
    {
        PullRequestShaHash = options.PullRequestShaHash,
        StateMachineAslDirectories = options.StateMachineAslDirectories.Select(path => new DirectoryInfo(path)),
        StateMachineAslFiles = options.StateMachineAslFiles.Select(path => new FileInfo(path)),
        StateMachineAslPatterns = options.StateMachineAslPatterns,
        ExcludedPaths = options.ExcludedPaths.Select(Path.GetFullPath),
        TemplateSubstitutions = options.TemplateSubstitutions
            .Select(x => x.Split('=',
                2))
            .Select(substitution => (substitution[0], substitution[1]))
            .ToList(),
        Ignore = options.Ignore.ToList(),
        DryRun = options.DryRun,
    }), _ => Task.FromResult(1));

async Task<int> Run(ParsedOptions options)
{
    var allWarnings = new List<StateWarning>();

    var paths = options.StateMachineAslFiles
        .Concat(new DirectoryInfo(Environment.CurrentDirectory).GetFiles(options.StateMachineAslPatterns.ToArray()))
        .Concat(options.StateMachineAslDirectories
            .SelectMany(directory => directory.GetFiles("*.json", "*.yaml", "*.yml")));

    foreach (var path in paths)
    {
        var firstPathWhichExcludesCurrentPath =
            options.ExcludedPaths.FirstOrDefault(excludedPath => path.FullName.StartsWith(excludedPath));
        // Excluded path handling could be a LINQ .Where() above but I want the logging 
        if (firstPathWhichExcludesCurrentPath is not null)
        {
            Console.WriteLine($"Skipping excluded {path.FullName} as it is excluded by {firstPathWhichExcludesCurrentPath}");
            continue;
        }

        var fileText = ApplySubstitutions(File.ReadAllText(path.FullName), options.TemplateSubstitutions);
        allWarnings.AddRange(WarningGenerator.GenerateWarnings(fileText, path, options.Ignore));
    }

    var githubAnnotations = new GitHubAnnotations(dryRun: options.DryRun);
    await foreach (var checkRunOutput
                   in githubAnnotations.SubmitAnnotationsToPullRequest(
                       options.PullRequestShaHash,
                       allWarnings))
    {
        if (options.DryRun)
        {
            foreach (var message in checkRunOutput.Annotations.Select(x => x.Message))
            {
                //Console.WriteLine(message);
            }
        }
    }

    return 0;
}


string ApplySubstitutions(string text, List<(string Original, string Substituted)> substringSubstitutions)
{
    if (!substringSubstitutions.Any()) return text;

    var stringBuilder = new StringBuilder(text);
    foreach (var substringSubstitution in substringSubstitutions)
        stringBuilder.Replace(substringSubstitution.Original, substringSubstitution.Substituted);

    return stringBuilder.ToString();
}
