# ReadMe.com Workflows

There are a few workflows for integrating with the FundApps ReadMe.co project. This resembles our public facing 

## 📚 Docs/Guides Integration

This integration will push docs

### Valid Markdown Files
Each markdown file needs frontmatter to be considered valid to the ReadMe integration. An example of how this looks is below
Each file will need to match a category (the sub-directory does not map to a category). These categories need to be created in the ReadMe UI for the FundApps project. You can find these by querying the ReadMe API (you will need credentials to do so)

```yml
title: How to do something!
excerpt: How to do the thing this page tells you to do!
category: 62056dee230e07007218be06 # this needs to be retrieved from the ReadMe API (and the category must already be created)
slug: how-to-do-something
```


### Workflow
File: `readme-docs.yml`

For publishing (e.g. on merge to main):
```yml
jobs:
  my-docker-build:
    uses: fundapps/github-workflows/.github/workflows/readme-docs.yml@main
    with:
      readme_docs_path: ./docs/ ## if my public-facing docs where in a docs folder in the root of the repo.
```

For validating (e.g. on PR):
```yml
jobs:
  my-docker-build:
    uses: fundapps/github-workflows/.github/workflows/readme-docs.yml@main
    with:
      readme_docs_path: ./docs/ ## if my public-facing docs where in a docs folder in the root of the repo.
      dry_run: true
```

### Required inputs
- readme_docs_path (the path from the root of the repo)

### Optional inputs
- readme_docs_version (version of the docs as displayed in the ReadMe page. Defaults to 1.0)
- dry_run (boolean to indicate whether to do a dry-run of the publish for validation. Defaults to false)


## 📄 OpenApi Integration
This integration will sync your services OpenApi specification to the ReadMe project.

### Workflow
File: `readme-openapi.yml`

For publishing (e.g. on merge to main):
```yml
jobs:
  my-docker-build:
    uses: fundapps/github-workflows/.github/workflows/readme-openapi.yml@main
    with:
      readme_openapi_path: ./openapi/openapi.yml ## Where my openapi spec lives from the root of the repo
      readme_openapi_id: 64refgs524624s22 ## Id provided to me by ReadMe
```

For validating (e.g. on PR):
```yml
jobs:
  my-docker-build:
    uses: fundapps/github-workflows/.github/workflows/readme-openapi.yml@main
    with:
      readme_openapi_path: ./openapi/openapi.yml ## Where my openapi spec lives from the root of the repo
      readme_openapi_id: 64refgs524624s22 ## Id provided to me by ReadMe
      validate_only: true
```

### Required inputs
- readme_openapi_path (the path from the root of the repo)
- readme_openapi_id (Id retrieved from readme, either via CLI or UI, after first upload. There must be an initial upload)

### Optional inputs
- validate_only (boolean to indicate whether to do a dry-run of the publish for validation. Defaults to false).