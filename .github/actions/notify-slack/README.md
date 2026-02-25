# Notify Slack Action

A GitHub action that sends formatted notifications to Slack channels with customizable messages and status indicators.

## What it does

This action sends structured Slack messages with:
- Customizable title and text content
- Color-coded status indicators (red for errors, green for success)
- Automatic inclusion of GitHub Action build status
- Links to pull requests or commits
- Markdown formatting support for rich text
- No need to figure out the ID of slack groups, just `@` them!

## Prerequisites

⚠️ **Important**: Before using this action, you must invite the "FundApps GitHub Actions" app to the Slack channel where you want to post notifications. Without this invitation, the action will fail to send messages.

## Inputs

| Input | Description | Required | Default |
|-------|-------------|----------|---------|
| `channel` | Slack channel ID to send notification to | Yes | `it-integration-test` |
| `is_error` | Set to `true` for error notifications (red color) | No | `false` |
| `is_success` | Set to `true` for success notifications (green color) | No | `false` |
| `title` | Title of the notification | Yes | `GitHub Action build result` |
| `text` | Additional text content for the notification | No | `""` |
| `SLACK_BOT_TOKEN` | Slack bot token for authentication | Yes | - |

## Usage Examples

### Basic Success Notification

```yaml
- name: Notify Slack of successful deployment
  uses: ./.github/actions/notify-slack
  with:
    channel: 'deployments'
    is_success: 'true'
    title: '🚀 Deployment Successful'
    text: 'Application deployed to production successfully!'
    SLACK_BOT_TOKEN: ${{ secrets.SLACK_BOT_TOKEN }}
```

### Error Notification

```yaml
- name: Notify Slack of build failure
  if: failure()
  uses: ./.github/actions/notify-slack
  with:
    channel: 'alerts'
    is_error: 'true'
    title: '❌ Build Failed'
    text: '@monitoring-support The build process encountered an error. Please check the logs.'
    SLACK_BOT_TOKEN: ${{ secrets.SLACK_BOT_TOKEN }}
```

### Simple Notification

```yaml
- name: Notify team
  uses: ./.github/actions/notify-slack
  with:
    channel: 'general'
    title: '📢 New Release Available'
    text: 'Version 2.1.0 has been released with new features!'
    SLACK_BOT_TOKEN: ${{ secrets.SLACK_BOT_TOKEN }}
```

### Complete Workflow Example

```yaml
name: Deploy and Notify

on:
  push:
    branches: [main]

jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      
      - name: Deploy application
        run: |
          # Your deployment steps here
          echo "Deploying..."
      
      - name: Notify success
        if: success()
        uses: ./.github/actions/notify-slack
        with:
          SLACK_BOT_TOKEN: ${{ secrets.SLACK_BOT_TOKEN }}
          channel: 'deployments'
          is_success: 'true'
          title: '✅ Deployment Completed'
          text: 'Successfully deployed to production environment'
      
      - name: Notify failure
        if: failure()
        uses: ./.github/actions/notify-slack
        with:
          SLACK_BOT_TOKEN: ${{ secrets.SLACK_BOT_TOKEN }}
          channel: 'alerts'
          is_error: 'true'
          title: '🚨 Deployment Failed'
          text: 'Deployment to production failed. Immediate attention required!'
```

## Message Format

The action creates Slack messages with the following structure:
- **Title**: Your custom title or the default "GitHub Action build result"
- **Text**: Optional additional text content
- **Status**: Automatic inclusion of the job status and relevant GitHub links
- **Color coding**: Red for errors, green for success, default gray for neutral messages

