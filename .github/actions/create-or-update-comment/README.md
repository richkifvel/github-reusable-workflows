# Create or Update Comment Action

A GitHub action that intelligently creates new comments or updates existing ones on pull requests and issues. This action prevents comment spam by finding and updating existing comments instead of always creating new ones.

Use this instead of the `find-comment` + (`create-comment` or `update-comment`) actions to simplify your workflows and avoid duplicate comments.

## What it does

This action:
- Searches for existing comments containing a specific string
- Updates the existing comment if found, or creates a new one if not found
- Prevents duplicate comments from accumulating on pull requests
- Supports custom comment authors (defaults to `github-actions[bot]`)
- Works with both pull requests and issues

## Inputs

| Input | Description | Required | Default |
|-------|-------------|----------|---------|
| `find` | A string to search for in existing comments to identify which comment to update | Yes | - |
| `issue-number` | The number of the pull request | Yes | - |
| `body` | The content of the comment to create or update | Yes | - |
| `comment-author` | The author of the comment to search for | No | `github-actions[bot]` |


## Permissions Required

This action requires the following permissions in your workflow:

```yaml
permissions:
  pull-requests: write
```


## Usage Examples

### Basic Comment Update

```yaml
- name: Create or update PR comment
  uses: ./.github/actions/create-or-update-comment
  with:
    find: '<!-- test-results -->'
    issue-number: ${{ github.event.number }}
    body: |
      <!-- test-results -->
      ## Test Results
      ✅ All tests passed!
      - Unit tests: 150/150
      - Integration tests: 45/45
```

### Build Status Comment

```yaml
- name: Update build status
  uses: ./.github/actions/create-or-update-comment
  with:
    find: 'Build Status'
    issue-number: ${{ github.event.pull_request.number }}
    body: |
      ## Build Status
      
      📊 **Build #${{ github.run_number }}**: ${{ job.status }}
      
      - **Commit**: ${{ github.sha }}
      - **Branch**: ${{ github.ref_name }}
      - **Duration**: ${{ steps.build.outputs.duration }}
      
      [View full build log](${{ github.server_url }}/${{ github.repository }}/actions/runs/${{ github.run_id }})
```

### Custom Comment Author

```yaml
- name: Bot comment with custom author
  uses: ./.github/actions/create-or-update-comment
  with:
    find: '[DEPLOYMENT]'
    issue-number: ${{ github.event.pull_request.number }}
    comment-author: 'deployment-bot[bot]'
    body: |
      [DEPLOYMENT] 🚀
      
      This PR has been deployed to staging environment:
      - **URL**: https://staging-${{ github.event.number }}.example.com
      - **Status**: Ready for testing
```

### Complete Workflow Example

```yaml
name: Test and Comment

on:
  pull_request:
    types: [opened, synchronize]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      
      - name: Run tests
        id: test
        run: |
          # Run your tests here
          npm test
          echo "test_status=passed" >> $GITHUB_OUTPUT
          echo "test_count=95" >> $GITHUB_OUTPUT
      
      - name: Update test results comment
        uses: ./.github/actions/create-or-update-comment
        with:
          find: '<!-- automated-test-results -->'
          issue-number: ${{ github.event.number }}
          body: |
            <!-- automated-test-results -->
            ## 🧪 Automated Test Results
            
            **Status**: ${{ steps.test.outputs.test_status == 'passed' && '✅ PASSED' || '❌ FAILED' }}
            **Tests Run**: ${{ steps.test.outputs.test_count }}
            **Commit**: ${{ github.event.pull_request.head.sha }}
            
            <details>
            <summary>View Details</summary>
            
            Last updated: ${{ github.event.pull_request.updated_at }}
            Workflow: [${{ github.workflow }}](${{ github.server_url }}/${{ github.repository }}/actions/runs/${{ github.run_id }})
            </details>
```

## Best Practices

### Use Unique Identifiers

Include unique HTML comments or strings in your comment body that won't appear in regular comments:

```yaml
body: |
  <!-- unique-identifier-12345 -->
  Your comment content here...
```

### Keep Find Strings Simple

Use simple, unique strings for the `find` parameter:

```yaml
find: 'Test Results'  # Good
find: 'The test results for this PR are:'  # Too specific, might not match
```

### Handle Different Scenarios

Consider using conditional logic for different outcomes:

```yaml
- name: Comment on test results
  uses: ./.github/actions/create-or-update-comment
  with:
    find: 'Test Status'
    issue-number: ${{ github.event.number }}
    body: |
      ## Test Status
      ${{ steps.test.conclusion == 'success' && '✅ All tests passed!' || '❌ Some tests failed!' }}
```