namespace StepFunctionChecks;

public static class DirectoryExtensions
{
    public static IEnumerable<FileInfo> GetFiles(this DirectoryInfo directory, params string[] patterns)
        => patterns.SelectMany(directory.GetFiles);
}