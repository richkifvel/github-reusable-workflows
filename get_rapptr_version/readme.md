# get_rapptr_version

A script that will query Datadog logs for a Rapptr version. It will return the lowest highest version in production.

The steps are:
1. Get, from the previous 3 days, the top 5 most common rapptr versions for each tenant
2. From the above, get the highest rapptr version for each tenant
3. From the above, get the lowest rapptr version

This was designed to run in a GitHub Actions action, consumed by other repositories.

## Action usage from workflow in GHA

Ensure the caller workflow (repository) has access to the 3 required secrets: `DATADOG_API_KEY`, `DATADOG_APP_KEY` and `CROSS_REPO_TOKEN`.

```
jobs:
  ...
  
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

## Test
*using a Linux terminal.

1. Navigate to `get_rapptr_version`
2. Run `pip install -r requirements.txt`
3. Navigate to root
4. Run `python -m unittest discover -v -s ./get_rapptr_version -p '*_test.py'`

## Run
*using a Linux terminal.

1. Navigate to `get_rapptr_version`
2. Run `pip install -r requirements.txt`
3. Run `DD_SITE="datadoghq.com" DD_API_KEY="<DD_API_KEY>" DD_APP_KEY="<DD_APP_KEY>" python main.py`

## Output

As this runs as a workflow in github actions, the output needs to be saved as a key=value pair to the file stored in the GITHUB_OUTPUT environment variable.

### GitHub Actions output variable name
```
rapptr_version=1.1.1235
```

### Script prints during execution
```
Response from Datadog:
{
  'data': {
    'buckets': [
      {
        'by': {
          '@tenant': 'tenant1', 
          '@version': '1.1.1234.0'
        },
        'computes': {
          'c0': 1848.0
        }
      },
      {
        'by': {
          '@tenant': 'tenant1',
          '@version': '1.1.1235.0'
        }, 
        'computes': {
          'c0': 1848.0
        }
      }
    ]
  }
}

Processed versions by tenant:
tenant: ariel
highest: 1.1.54048
versions:
 - 1.1.53998
 - 1.1.54048
 - 1.1.54011
tenant: bmo
highest: 1.1.54048
versions:
 - 1.1.54048
 - 1.1.53998
 - 1.1.54011

Lowest highest production version of Rapptr detected: 1.1.54048
```
