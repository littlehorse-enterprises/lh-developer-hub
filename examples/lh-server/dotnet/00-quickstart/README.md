# .NET Quickstart: KYC Workflow

This is the .NET implementation used by the [LittleHorse quickstart](https://littlehorse.io/docs/getting-started/quickstart). Use the .NET 10 SDK or later, LittleHorse Server 1.4.0, and `lhctl`. It registers the same `quickstart` workflow and metadata as the Java, Python, and Go versions.

```bash
cd examples/lh-server/dotnet/00-quickstart
dotnet run -- register
```

Start the workers in the same terminal and leave them running:

```bash
dotnet run -- workers
```

In a second terminal, start a run and send its verification event:

```bash
lhctl run quickstart full-name 'Grace Hopper' email grace@example.com ssn 987654321
lhctl put correlatedEvent grace@example.com identity-verified BOOL true
```

See the [Java walkthrough](../../java/00-quickstart/README.md) for the workflow behavior and inspection commands shared by every language.
