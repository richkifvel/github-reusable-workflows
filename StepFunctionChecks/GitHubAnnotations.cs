using Octokit;
using Octokit.Internal;

namespace StepFunctionChecks;

internal class GitHubAnnotations
{
    private readonly bool _dryRun;
    private const string CheckRunTitle = "Step Function Check Annotations";

    /// Limited is documented here:
    /// <see href="https://docs.github.com/en/rest/checks/runs?apiVersion=2022-11-28#create-a-check-run" />
    private const int GitHubApiAnnotationsCountLimit = 50;

    private readonly GitHubClient _githubClient = null!;
    private readonly long _githubRepositoryId;

    internal GitHubAnnotations(bool dryRun = false)
    {
        _dryRun = dryRun;
        if (!dryRun)
        {
            var token = new InMemoryCredentialStore(new Credentials(Environment.GetEnvironmentVariable("GITHUB_TOKEN")));
            _githubClient = new GitHubClient(new ProductHeaderValue(CheckRunTitle.Replace(" ", "")), token);
            _githubRepositoryId = long.Parse(Environment.GetEnvironmentVariable("GITHUB_REPOSITORY_ID")!);
        }
    }

    private async Task Update(long checkRunCreateResponseId, CheckRunUpdate checkRunUpdate)
    {
        if (_dryRun)
        {
            return;
        }

        await _githubClient.Check.Run.Update(_githubRepositoryId, checkRunCreateResponseId, checkRunUpdate);
    }

    private async Task<CheckRun> Create(NewCheckRun newCheckRun)
    {
        if (_dryRun)
        {
            return new CheckRun();
        }

        return await _githubClient.Check.Run.Create(_githubRepositoryId, newCheckRun);
    }


    /// <returns>Yields the requests which are due to be sent.</returns>
    public async IAsyncEnumerable<NewCheckRunOutput> SubmitAnnotationsToPullRequest(
        string githubPullRequestShaRef,
        IEnumerable<StateWarning> warnings)
    {
        var warningBatches = WarningBatches(warnings);


        var firstBatch = warningBatches.FirstOrDefault(new List<NewCheckRunAnnotation>());
        var checkRunOutput = new NewCheckRunOutput(CheckRunTitle, "")
        {
            Annotations = firstBatch,
        };

        yield return checkRunOutput;

        var checkRun = new NewCheckRun(CheckRunTitle, githubPullRequestShaRef)
        {
            Output = checkRunOutput,
            Status = warningBatches.Count > 1 ? "in_progress" : "completed",
            Conclusion = firstBatch.Count == 0 ? "success" : "failure",
        };

        var checkRunCreateResponse = await Create(checkRun);
        Console.WriteLine(checkRunCreateResponse.HtmlUrl);

        if (!warningBatches.Skip(1).Any())
        {
            yield break;
        }

        foreach (var warningBatch in warningBatches.Skip(1))
        {
            var subsequentCheckRunOutput = new NewCheckRunOutput(CheckRunTitle, "")
            {
                Annotations = warningBatch,
            };

            yield return subsequentCheckRunOutput;

            await Update(checkRunCreateResponse.Id,
                new CheckRunUpdate
                {
                    Output = subsequentCheckRunOutput
                });
        }

        await Update(checkRunCreateResponse.Id,
            new CheckRunUpdate
            {
                Status = "completed",
                Conclusion = "failure",
            });
    }

    private static List<List<NewCheckRunAnnotation>> WarningBatches(IEnumerable<StateWarning> warnings)
    {
        // Batching because The GitHub API only allows a limited number of annotations per request
        var warningBatches = warnings
            .Select((warning, index) => new { warning, index })
            .GroupBy(pair => pair.index / GitHubApiAnnotationsCountLimit)
            .Select(batch => batch
                .Select(pair => pair.warning)
                .Select(warning => warning.ToGitHubAnnotation())
                .ToList())
            .ToList();
        return warningBatches;
    }
}