using CommandLine;
using CommandLine.Text;

namespace StepFunctionChecks;

internal class ParsedOptions
{
    public required string PullRequestShaHash { get; init; }
    public required IEnumerable<DirectoryInfo> StateMachineAslDirectories { get; init; }
    public required IEnumerable<FileInfo> StateMachineAslFiles { get; init; }
    public required IEnumerable<string> StateMachineAslPatterns { get; init; }
    public required IEnumerable<string> ExcludedPaths { get; init; }
    public required List<(string Original, string Substituted)> TemplateSubstitutions { get; init; }
    public required List<WarningKind> Ignore { get; init; }
    public required bool DryRun { get; init; } = false;
}

public class Options
{
    // There is a GITHUB_SHA environment variable which is not the same as the pull request SHA hash.
    // For some reason GitHub does not expose the pull request SHA hash as an environment variable.
    // Using GITHUB_SHA would result in annotations not being visible in the "Files changed" view.
    [Option("pull-request-sha-hash", Required = true,
        HelpText = @"The SHA hash (usually of a pull request) that the GitHub annotations will be applied to. 
From a GitHub action this can be obtained with ${{ github.event.pull_request.head.sha }} for example.")]
    public required string PullRequestShaHash { get; init; }

    [Option("state-machine-asl-directories", Required = false,
        HelpText = @"One or more paths to directories which contain StateMachines in Amazon States Language.
All files matching the *.json, *.yaml or *.yml in that directory (and not subdirectories) will be included.")]
    public IEnumerable<string> StateMachineAslDirectories { get; init; } = Array.Empty<string>();

    [Option("state-machine-asl-files", Required = false,
        HelpText = "One or more paths to files which contain State Machines in Amazon States Language.")]
    public IEnumerable<string> StateMachineAslFiles { get; init; } = Array.Empty<string>();
    
    [Option("state-machine-asl-patterns", Required = false,
        HelpText = @"One or more patterns of paths which match State Machines in Amazon States Language.
E.g path/to/step-functions/some-prefix*.json")]
    public IEnumerable<string> StateMachineAslPatterns { get; init; } = Array.Empty<string>();

    [Option("excluded-paths", Required = false,
        HelpText = "One or more paths prefixes which will be excluded from processing.")]
    public IEnumerable<string> ExcludedPaths { get; init; } = Array.Empty<string>();

    [Option("template-substitutions", Required = false,
        HelpText = @"Replaces substrings in the State Machine JSON with the provided value.
E.g a=b c=d or ""some thing=some other thing"" if you need to replace substrings with spaces.
Warning: Templating values across multiple lines will lead to misalignment of annotations.")]
    public IEnumerable<string> TemplateSubstitutions { get; init; } = Array.Empty<string>();

    [Option("ignore", Required = false,
        HelpText = "List of kinds of warnings that will be ignored.")]
    public IEnumerable<WarningKind> Ignore { get; init; } = Array.Empty<WarningKind>();


    [Option("dry-run", Required = false,
        HelpText = "Run the program without making write calls to places e.g GitHub")]
    public bool DryRun { get; init; } = false;

    [Usage(ApplicationAlias = "dotnet run --project StepFunctionChecks")]
    public static IEnumerable<Example> Examples =>
        new List<Example>
        {
            new("Run within a GitHub Action", new Options
            {
                PullRequestShaHash = "${{ github.event.pull_request.head.sha }}",
                StateMachineAslDirectories = new[] { "path/to/directory/with/state/machine/json/files", "another/path" }
            })
        };
}