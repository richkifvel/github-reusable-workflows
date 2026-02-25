# Github Action Monitor - Shared Action

This action is for sending errors in a release action, or a key action we care about, to a visible place such that developers can see that the github step of the pipeline failed. This is a preventative measure against the scenario that a merge to the main branch, or a triggering of the release pipeline, fails silently in Github before the application reaches the deploy stage.

## How Does It Work?
- **Slack Configuration**: Configure the Slack variables by matching the given slack channel to webhook. The webhook must be already setup in the 'Github Deploy Failures' Slack App - you can request access to this from admin or I.T. in a pinch. 
- **Message Slack**: Slack is then messaged with all the details in the given channel. A team is tagged to take action.

## Usage Guide

### Inputs
| Field                 | Required    | Description                                                 | Example           |
| `APPLICATION_NAME`    | `true`      | Name of the application/service/repo                        | `Rapptr Engine`   |
| `APPLICATION_VERSION` | `true`      | The Version of the attempted release/action                 | `v1.0.12`         |
| `TEAM_TO_TAG`         | `true`      | Slack Group Id of the team to tag (format: 'S05HH51M1C5')   | `S05HH51M1C5`     |
| `SLACK_CHANNEL`       | `false`     | Channel (in allowlist) to send alert to (see *Note)         | `dev-support`     |
| `CUSTOM_MESSAGE`      | `false`     | Message that gets appended to the monitor message           | `HELLO!`          |

*Note: the slack channels allowed are only `dev-support`, `dev-monitoring` or `dev-deploys`. Any additional channels must have a matching webhook in the Github Deploy Failures Slack App and be added to the action.

### Conditions
The idea with this action is to make it conditional on both a previous failure and being on the production release path of the current pipeline (i.e. on `main` or `master` branch)

- Needs: To prevent skips, you need to make this action include all previous jobs as `needs`
- If: Use the `failure()` utility function alonside a conditional check of the ref (or tag) to only trigger this action on a failure in the release pipeline. See the example below.


### Example Consumption 
```yml
name: Oh my feck dont test me

on:
  workflow_dispatch:
  push:
    branches:
      - main

jobs:
  dont-mess-this-up-or-death:
    runs-on: ubuntu-latest
    steps:
      - name: 'absolute horror show'
        run: |
          exit 666
  oh-my-feck:
    uses: 'fundapps/github-workflows/.github/workflows/github-action-monitor.yml@main'
    if: failure() && github.ref == 'refs/heads/main'
    needs:
      - dont-mess-this-up-or-death
    with:
      APPLICATION_NAME: 'Banntr'
      APPLICATION_VERSION: 'v666.0'
      SLACK_CHANNEL: 'dev-deploys'
      TEAM_TO_TAG: 'S05HH51M1C5'
      CUSTOM_MESSAGE: 'Why do you hurt so bad?'
    secrets: inherit
```

In this example:
- Needs: We include the failing job as a 'need' so the failure is caught
- If: We make the job conditional on both failure and the current ref being the main branch (which would filter out feature branches for beta releases).

### Output
[Github Action Monitor Output](./assets/github-action-monitor-output.png)
