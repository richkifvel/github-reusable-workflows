# Get the latest Rapptr version in production

A script that will query Datadog logs for a Rapptr version. It will return the lowest highest version in production. The steps are:

1. Get, from the previous 3 days, the top 5 most common rapptr versions for each tenant
2. From the above, get the highest rapptr version for each tenant
3. From the above, get the lowest rapptr version

Workflow file: `get-rapptr-version.yml`

## Consuming this action:

```yml
get_rapptr_version:
  runs-on: ubuntu-latest
  steps:
    - name: Call get_rapptr_version script
      id: test_run_script
      uses: fundapps/github-workflows/.github/actions/get-rapptr-version@main
      with:
        dd_site: "datadoghq.com"
        dd_api_key: ${{ secrets.DATADOG_API_KEY }}
        dd_app_key: ${{ secrets.DATADOG_APP_KEY }}
        cross_repo_token: ${{ secrets.CROSS_REPO_TOKEN }}
    - name: Display rapptr version
      run: |
        echo ${{ steps.test_run_script.outputs.rapptr_version }}
```

### Required inputs

- dd_site
- dd_api_key
- dd_app_key
- cross_repo_token

### Outputs:

- rapptr_version
