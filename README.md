# C# Channels Demo

This is a minimal demo showing how to use **C# Channels** in a .NET app with background processing.

## Features

- Producer writes messages into a bounded channel.
- Background service consumes and processes them asynchronously.
- Demonstrates backpressure when channel is full.

## Run

```bash
dotnet run
```

Then watch the console as messages are enqueued and processed.
