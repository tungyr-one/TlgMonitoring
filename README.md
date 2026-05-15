# TlgMonitoring

Simple .NET 8 Telegram monitoring bot scaffold.

## Architecture

- `TlgMonitoring.Domain` contains chat, keyword, alert, and message models.
- `TlgMonitoring.Application` contains monitoring use cases and interfaces.
- `TlgMonitoring.Infrastructure` contains local persistence and external adapters.
- `TlgMonitoring.Bot` is the worker host for Telegram long polling.

## Storage

The current scaffold uses JSON storage through repository interfaces. SQLite can be added later by implementing the same repository contracts.

## Configuration

```json
{
  "Bot": {
    "Token": "",
    "AlertRecipientChatIds": [],
    "StorageProvider": "Json",
    "DataDirectory": "data"
  }
}
```
