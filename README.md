# FlowForge

Preview purchase approval routing at the financial review threshold.

**Durable approvals, delegation and version safety**

[Product](PRODUCT.md) · [Five milestones](MILESTONES.md) · [Delivery tracker](TRACKER.md)

**Foundation preview** • ASP.NET Core 10 · Angular 21 · SQL Server

The sample uses synthetic data in memory. The [sprint plan](AGENTS.md), [task specifications](BACKLOG.md) and [tracker](TRACKER.md) describe the planned v0.1 release. No production data or external services are required.

## Run locally

Use .NET 10 SDK, Node 24 and npm. In terminal one from the repository root run

```sh
dotnet run --project backend --urls http://localhost:5203
```

In another terminal run

```sh
cd frontend
npm ci
npm start
```

Open http://localhost:4203 and choose **Run sample**. Expect **10000.01 SAR → Finance**. Run `python tests/smoke.py` from the root while the API is running. The frontend proxies /api to the local backend.

## Optional SQL fixture

Create a disposable database named `FlowForgeDemo` and apply [001_demo.sql](database/001_demo.sql) there. Set ConnectionStrings__Demo through your local secret store and use ASPNETCORE_ENVIRONMENT=Development. Restart the API. GET /api/v1/demo/count should return 1 after the first seed. Keep demo settings local. This isolated schema is separate from future EF migrations.

## Contributing

Start at [FF01](BACKLOG.md#ff01). Follow [engineering rules](TEAM.md) and [review checklist](PR.md). Scope changes to one use case and include the task ID and evidence in the pull request.

## Policy regression checks

Run `dotnet run --project PolicyChecks.csproj -c Release` from the repository root. This standalone executable checks the same rules used by the API sample. It exits on the first violation. SQL integration, end-to-end and load tests are separate release requirements. The extended v0.2 plan starts at FF10.
