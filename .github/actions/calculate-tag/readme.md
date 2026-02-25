# Calculating New Tags

A shared action for claiming new tags for releases.

automatically figures out the next tag based on history. 


The tags will form a pattern like:

```
<application_name>-v<semver_version>-<postfix>
```

Where:
- `<application_name>` is the name of the application provided as an input.
- `<semver_version>` is the semantic version of the application, this is calculated based on the last tag.
- `<postfix>` is going to be the branch name + commit hash on non-master branches and nothing on master

## Inputs
| Input             | Description                                      | Default  |
|-------------------|--------------------------------------------------|----------|
| `application_name`| The name of the application.                     |          |
| `default_branch`  | The default branch name                          | `master` |

## Outputs

| Output          | Description                                      |
|-----------------|--------------------------------------------------|
| `new_tag`       | The new tag generated for the release.           |
| `semver_version`| The semantic version of the new tag generated.   |

## Usage

Add the following to your jobs:

```yaml
  version:
    runs-on: ubuntu-latest
    name: Bump version
    permissions:
      contents: write
    outputs:
      new_tag: ${{ steps.tag.outputs.new_tag }}
      semver_version: ${{ steps.tag.outputs.semver_version }}
    steps:
      - uses: fundapps/github-workflows/.github/actions/calculate-tag
        id: tag
        with:
          application_name: "tenanted-db-task-runner"
      - run: |
          echo "New tag is ${{ steps.tag.outputs.new_tag }}"
          echo "Semver version is ${{ steps.tag.outputs.semver_version }}"
```

For a beta branch will print something like:

```bash
New tag is tenanted-db-task-runner-v0.1.0-featstandardizetagfortenantedd.47920.96215918638
Semver version is 0.1.0-featstandardizetagfortenantedd.47920.96215918638
```

This will allow you to access these outputs in dependent jobs or steps like so:

```yaml
some_job:
    needs:
        - version
    steps:
        - run: |
            echo "New tag: ${{ needs.version.outputs.new_tag }}"
            echo "New tag: ${{ needs.version.outputs.semver_version }}"
```

You can also use this inline in the same job like so:

```yaml
    my_inline_job:
        steps:
            - uses: fundapps/github-workflows/.github/actions/calculate-tag
              id: tag
              with:
                application_name: "tenanted-db-task-runner"
            - run: |
                echo "New tag is ${{ steps.tag.outputs.new_tag }}"
                echo "Semver version is ${{ steps.tag.outputs.semver_version }}"
```
