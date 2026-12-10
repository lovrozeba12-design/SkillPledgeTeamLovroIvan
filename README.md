# SkillPledge

## How to run

### Windows lab computer

1. Open `SkillPledgeTeamLovroIvan.slnx` in Visual Studio 2026.
2. Ensure the Visual Studio workload **Data storage and processing** is installed; LocalDB requires it.
3. Use the LocalDB connection configured in `SkillPledgeTeamLovroIvan/appsettings.json`.
4. Before the first run, apply the existing migrations from Visual Studio's Package Manager Console with `Update-Database`.
5. Press **F5** to start the app.

### Mac

Run SQL Server in Docker, then store its connection string in .NET user secrets (from the repository root):

```zsh
docker run --platform linux/amd64 --name skillpledge-sql \
  -e ACCEPT_EULA=Y \
  -e MSSQL_SA_PASSWORD='[PASSWORD]' \
  -p 1433:1433 \
  -d mcr.microsoft.com/mssql/server:2022-latest

cd SkillPledgeTeamLovroIvan
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=localhost,1433;Database=SkillPledge;User Id=sa;Password=[PASSWORD];TrustServerCertificate=True;Encrypt=False'
dotnet user-secrets list
dotnet ef database update
dotnet run
```

Replace `[PASSWORD]` in both places with the same strong SQL Server password. Keep the connection string in user secrets; do not put it in a tracked settings file.

### Common problems

| Problem | What to check |
| --- | --- |
| Cannot connect to the database | On Windows, confirm LocalDB and the Visual Studio **Data storage and processing** workload are installed. On Mac, confirm the Docker container is running and that the connection string uses the same password and port. |
| Tables are missing | Apply migrations with `Update-Database` in Visual Studio or `dotnet ef database update` on Mac. The current migration set creates only ASP.NET Identity tables; project, skill, and pledge tables are not present yet. |
| Port already in use | Stop the process/container using port 1433, or map another host port (for example `-p 1434:1433`) and change the connection string to `localhost,1434`. |
