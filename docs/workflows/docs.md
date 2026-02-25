# Publish docs to Jurassic Park

Workflow file: `docs.yml`

_Note: for terraform docs, we rely on precommit processes to generate these in individual repos. It is not the responsibility of the github workflow to generate docs from .tf examples._

## Consuming this workflow:

```yml
jobs:
  publish-docs:
    uses: fundapps/github-workflows/.github/workflows/docs.yml@main
    with:
      ENTITY_NAME: my-repository-to-publish
```

### Required inputs
- ENTITY_NAME - the name of the repository

### Optional inputs
- ENTITY_NAMESPACE - default "default"
- ENTITY_KIND - default "component"

### Outputs

none