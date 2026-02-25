# Build and push docker container to AWS ECR

Workflow file: `docker.yml`

## Consuming this workflow:

```yml
jobs:
  my-docker-build:
    uses: fundapps/github-workflows/.github/workflows/docker.yml@main
    with:
      image_name: my_image
      tag: latest
      context: ./src/my_image/
```

### Required inputs
- image_name
- tag
- context (path to the Dockerfile directory)

### Optional inputs
- aws_account_id
- aws_region
- file - can specify a path to the Dockerfile if required
- platform - target platforms for build

### Outputs:
- digest