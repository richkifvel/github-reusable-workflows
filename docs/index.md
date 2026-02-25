# About Reusable Workflows

All reusable workflows are located in `.github/workflows`

For authoring guidance, refer to the [Github documentation](https://docs.github.com/en/actions/using-workflows/reusing-workflows).

Reusable workflows have common traits
- One reusable workflow per file
- Each workflow declares `inputs`, `outputs` and `secrets`
- Consuming workflows is done at the Job level, not the Step level

## Example: Creating and consuming a reusable workflow

Create a new `hello-world.yml` file in the `.github/workflows` directory with the following content:

```yaml
on:
  workflow_call:
    inputs:
      greeting:
        required: true
        type: string
jobs:
  hello-world:
    name: Hello world example
    runs-on: ubuntu-latest
    steps:
      - name: Example action
        run: echo Hello ${{ inputs.greeting }}
```

To consume a reusable workflow from another repository in the same organisation:

```yaml
# should output "Hello FundApps"
jobs:
  implement-hello-world:
    name: Hello world from reusable workflow
    uses: fundapps/github-workflows/.github/workflows/hello-world.yml@main
    with:
      greeting: FundApps!
```
