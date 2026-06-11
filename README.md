# OpenProject CLI (`op`)

A C# command-line tool for [OpenProject API v3](https://www.openproject.org/docs/api/).

## Features

- API token authentication (Bearer)
- Connectivity check (`ping`)
- Projects: list, view, create
- Work packages: list, view, create, update
- Users: current user, list
- Work package statuses
- Table output or `--json` for scripting

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download) or newer

## Quick start

### 1. Build

```bash
git clone <repository-url>
cd openproject-cli
dotnet build
```

### 2. Get an API key

1. Open your OpenProject instance (e.g. https://openproject.test.test/)
2. Go to **My account** → **Access tokens**
3. Generate an API token (format `opapi-...`)

### 3. Configure

**Option A — config file (recommended):**

```bash
dotnet run --project src/OpenProject.Cli -- config init \
  --url https://openproject.test.test \
  --api-key opapi-YOUR_KEY
```

The file is saved to `~/.openproject-cli/config.json`.

**Option B — environment variables:**

```bash
export OPENPROJECT_URL=https://openproject.test.test
export OPENPROJECT_API_KEY=opapi-YOUR_KEY
```

**Option C — flags on every invocation:**

```bash
op ping --url https://openproject.test.test --api-key opapi-YOUR_KEY
```

Priority: CLI flags → environment variables → config file.

### 4. Verify connection

```bash
dotnet run --project src/OpenProject.Cli -- ping
```

Expected output:

```
Connected as John Doe (john.doe)
```

## Install as a global tool

```bash
dotnet pack src/OpenProject.Cli -c Release
dotnet tool install --global --add-source ./src/OpenProject.Cli/bin/Release op
```

After installation, the `op` command is available from any directory.

Alternatively, without packing:

```bash
dotnet tool install --global --add-source ./src/OpenProject.Cli/bin/Release OpenProject.Cli
```

For local development:

```bash
dotnet run --project src/OpenProject.Cli -- <command>
```

## Commands

### Configuration

| Command | Description |
|---------|-------------|
| `op config init -k <key> [-u <url>]` | Create or update config |
| `op config show` | Show current settings (API key is masked) |
| `op config path` | Print config file path |

### Connectivity

| Command | Description |
|---------|-------------|
| `op ping` | Verify URL, token, and access permissions |

### Projects

```bash
# List projects
op projects list

# Project details (by ID or identifier)
op projects get 42
op projects get my-project

# Create a project
op projects create --name "New project" --identifier new-project \
  --description "Description in **markdown**"
```

### Work packages

```bash
# All work packages (API pagination applies)
op work-packages list

# Work packages in a specific project
op work-packages list --project my-project

# Filtering (OpenProject filters JSON)
op work-packages list --project 1 \
  --filter '[{"status":{"operator":"o","values":["1","2"]}}]'

# View a work package
op work-packages get 1528

# Create a work package
op work-packages create --project my-project \
  --subject "Implement API" \
  --description "Task details" \
  --type-id 1 --status-id 1 --assignee-id 11

# Update a work package
op work-packages update 1528 --status-id 3 --progress 50 \
  --subject "Updated subject"
```

List statuses for `--status-id`:

```bash
op statuses list
```

### Users

```bash
op users me
op users list
```

### JSON output

Any command supports `--json` for scripting:

```bash
op projects list --json | jq '.[].identifier'
op work-packages get 1528 --json
```

## Architecture

```
openproject-cli/
├── src/
│   ├── OpenProject.Cli/          # Entry point, System.CommandLine
│   └── OpenProject.Cli.Core/     # HTTP client, HAL+JSON models, services
└── tests/
    └── OpenProject.Cli.Tests/
```

Layers:

| Layer | Responsibility |
|-------|----------------|
| `OpenProject.Cli` | CLI commands, argument parsing, DI composition root |
| `OpenProject.Cli.Core` | `OpenProjectClient`, services (`ProjectService`, `WorkPackageService`, …), API models |

Authentication uses the `Authorization: Bearer <api-key>` header.

## Environment variables

| Variable | Description |
|----------|-------------|
| `OPENPROJECT_URL` | Base URL of the OpenProject instance |
| `OPENPROJECT_API_KEY` | API token |

The standard .NET format is also supported: `OpenProject__BaseUrl`, `OpenProject__ApiKey`.

## Development

```bash
# Build
dotnet build

# Tests
dotnet test

# Run locally
dotnet run --project src/OpenProject.Cli -- projects list
```

## Limitations and roadmap

- OpenProject API v3 (HAL+JSON) is supported
- OAuth2 is not implemented yet — API token only
- Type and status are optional when creating a work package; OpenProject uses project defaults if omitted
- Delete commands are on the roadmap

## Links

- [OpenProject API Documentation](https://www.openproject.org/docs/api/)
- [Work package filters](https://www.openproject.org/docs/api/filters/)
- [Megapolis IT instance](https://openproject.test.test/)

## License

MIT
