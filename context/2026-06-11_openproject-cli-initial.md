# OpenProject CLI — начальная реализация

**Дата:** 2026-06-11

## Что сделано

Создан C# CLI-проект `openproject-cli` для работы с OpenProject API v3.

### Структура

- `src/OpenProject.Cli` — консольное приложение (`op`), System.CommandLine
- `src/OpenProject.Cli.Core` — HTTP-клиент, HAL+JSON модели, сервисы
- `tests/OpenProject.Cli.Tests` — unit-тесты конфигурации

### Команды

- `config init|show|path`
- `ping`
- `projects list|get|create`
- `work-packages list|get|create|update`
- `users me|list`
- `statuses list`

### Конфигурация

- Файл: `~/.openproject-cli/config.json`
- Env: `OPENPROJECT_URL`, `OPENPROJECT_API_KEY`
- Флаги: `--url`, `--api-key`
- URL по умолчанию: `https://openproject.test.test`

### Аутентификация

Bearer token (`Authorization: Bearer <api-key>`).
