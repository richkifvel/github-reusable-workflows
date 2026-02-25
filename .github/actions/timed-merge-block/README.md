# Timed Merge Block Action

A GitHub Action that blocks PR merges during specified time windows.

## Features

- **Flexible Time Windows**: Support for both allowed and blocked merge windows
- **Day-of-Week Support**: Specify different rules for different days (e.g., `Mon-Fri`, `Sat-Sun`)
- **Timezone Support**: Works with any timezone (UTC, America/New_York, Europe/London, etc.)
- **Overnight Ranges**: Handles time ranges that span midnight (e.g., `17:00-09:00`)
- **Multiple Windows**: Support for comma-separated multiple time windows
- **Exit Codes**: Exits with 0 if merge is allowed, 1 if blocked

## Usage

### Basic Usage

```yaml
name: Block Merge During Off Hours
on:
  pull_request:
    types: [opened, synchronize, reopened]

jobs:
  check-merge-window:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: ./.github/actions/timed-merge-block
        with:
          blocked_merge_windows: 'Mon-Fri 17:00-09:00, Sat-Sun 00:00-23:59'
          timezone: 'UTC'
```

### Using Allowed Windows Instead

```yaml
- uses: ./.github/actions/timed-merge-block
  with:
    allowed_merge_windows: 'Mon-Fri 09:00-17:00'
    timezone: 'America/New_York'
```

## Inputs

| Input | Required | Default | Description |
|-------|----------|---------|-------------|
| `allowed_merge_windows` | No | `''` | Comma-separated list of allowed merge windows. Cannot be used with `blocked_merge_windows`. |
| `blocked_merge_windows` | No | `''` | Comma-separated list of blocked merge windows. Cannot be used with `allowed_merge_windows`. |
| `timezone` | No | `'UTC'` | Timezone to use for time calculations |

**Note**: You must specify either `allowed_merge_windows` OR `blocked_merge_windows`, but not both.

## Outputs

| Output | Description |
|--------|-------------|
| `merge_allowed` | Whether the PR can be merged (`true`/`false`) |
| `current_time` | Current time in the specified timezone |

## Time Window Format

### Time Only
- `09:00-17:00` - Between 9 AM and 5 PM every day
- `17:00-09:00` - Between 5 PM and 9 AM every day (overnight)

### Day and Time
- `Mon-Fri 09:00-17:00` - Business hours on weekdays
- `Sat-Sun 00:00-23:59` - All day on weekends
- `Fri 17:00-Mon 09:00` - Weekend and overnight (Friday 5PM to Monday 9AM)

### Multiple Windows
- `Mon-Fri 00:00-09:00, Mon-Fri 17:00-23:59, Sat-Sun 00:00-23:59` - Outside business hours

## Examples

### Block Merges Outside Business Hours
```yaml
with:
  blocked_merge_windows: 'Mon-Fri 17:00-09:00, Sat-Sun 00:00-23:59'
  timezone: 'America/New_York'
```

### Only Allow Merges During Specific Hours
```yaml
with:
  allowed_merge_windows: 'Mon-Fri 10:00-16:00'
  timezone: 'Europe/London'
```

### Multiple Allowed Windows
```yaml
with:
  allowed_merge_windows: 'Mon-Fri 09:00-12:00, Mon-Fri 14:00-17:00, Sat 10:00-14:00'
  timezone: 'UTC'
```

### Block Only Overnight Hours
```yaml
with:
  blocked_merge_windows: '22:00-06:00'
  timezone: 'UTC'
```

## Supported Timezones

Any timezone supported by Python's `zoneinfo` or `pytz` libraries:

- `UTC`
- `America/New_York`
- `America/Los_Angeles`
- `Europe/London`
- `Europe/Paris`
- `Asia/Tokyo`
- `Australia/Sydney`
- And many more...

## Day Abbreviations

Supported day formats (case-insensitive):
- Full names: `Monday`, `Tuesday`, `Wednesday`, `Thursday`, `Friday`, `Saturday`, `Sunday`
- Short names: `Mon`, `Tue`, `Wed`, `Thu`, `Fri`, `Sat`, `Sun`

## Exit Codes

- **0**: Merge is allowed (success)
- **1**: Merge is blocked (failure)

The action will fail the workflow step if the PR cannot be merged, which can be used to block merging via branch protection rules or other mechanisms.
