# Setup hmnd

This action sets up the `hmnd` cli for usage in a github workflow.
Note: The CLI itself is to be used in each action in it's own way; it is an antipattern to have an action simply call a CLI.

Workflow file: `setup-hmnd/action.yml`

## Consuming this action:

```yml
jobs:
  hmnd-test:
    runs-on: ubuntu-latest
    permissions:
      id-token: write
      contents: read
    steps:
      - uses: fundapps/github-workflows/.github/actions/setup-hmnd@main
        with:
          aws_role_session_name: HmndTest
          gemfury_ro_token: ${{ secrets.GEMFURY_RO_TOKEN }}
      - name: quick test
        run: hmnd --help
```

The following example is a more realistic usage:

```yml
jobs:
  deploy:
    runs-on: ubuntu-latest
    permissions:
      id-token: write
      contents: read
    steps:
      - uses: fundapps/github-workflows/.github/actions/setup-hmnd@main
        with:
          aws_role_session_name: MySpecialApplicationDeploy
          gemfury_ro_token: ${{ secrets.GEMFURY_RO_TOKEN }}
      - name: Deploy Application
        env:
          APPLICATION: RapptrEngine
          VERSION: { steps.outputs.version }
          TENANT: smoke-test
        run: |
          echo "Current deployment details:"
          hmnd status get-deployed-versions -a $APPLICATION -t $TENANT -of json
          CURRENT_DEPLOYED_VERSION=$(hmnd status get-deployed-versions -a $APPLICATION -t $TENANT -of json | jq -r '.[0].tagName')
          if [ "$CURRENT_DEPLOYED_VERSION" != "$VERSION" ]; then
              hmnd deploy tenant -a $APPLICATION -t $TENANT -v $VERSION
          fi
          DEPLOYED_VERSION=$(hmnd status get-deployed-versions -a $APPLICATION -t $TENANT -of json | jq -r '.[0].tagName')
          if [ "$DEPLOYED_VERSION" != "$VERSION" ]; then
              echo "Expected to have deployed '$VERSION' but actually have '$DEPLOYED_VERSION', the deploy may have failed."
              exit 1
          fi
```

### Required inputs

- aws_role_session_name: A unique non-specific identifier for the session name when assuming the role
- gemfury_ro_token: The Gemfury token for adding the FundApps feed so the CLI can be found & installed. Access to this secret must be granted (though should be globally available)

### Outputs:

There are no outputs for this action - it is simply used to set up the CLI (for composability)
