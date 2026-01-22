\# integration-quickstart-template



\- API + Worker (Hangfire) + Application + Domain + Infrastructure

\- SQL Server default; docker-compose included

\- Mediator (MIT), EF Core (MIT), Serilog (Apache-2.0), Swashbuckle (MIT), FluentValidation (Apache-2.0), Hangfire (LGPL v3)



This contains:



integration-quickstart-template.sln (Visual Studio solution)

src/Presentation.Api – Minimal API + Swagger + HealthChecks + Serilog, Hangfire Dashboard at /hangfire (API‑key secured)

src/Presentation.Worker – Hangfire server on SQL Server storage (recurring job prewired)

src/Application – Mediator (MIT) request/handler, FluentValidation validators, and validation pipeline behavior

src/Domain – Entities

src/Infrastructure – EF Core SQL Server DbContext + repository + DI

Directory.Packages.props, .editorconfig, docs/licenses.md

docker-compose.yml (SQL Server dev container)

README.md





\# 1) Start dev SQL Server

docker compose up -d sql



\# 2) Open the solution in Visual Studio

\#    integration-quickstart-template.sln



\# 3) Set startup projects:

\#    - Presentation.Api (Swagger at http://localhost:5000/swagger)

\#    - Presentation.Worker (Hangfire server)





EF Core init (manual):



\# (Optional) install EF CLI if you don't have it

dotnet tool install --global dotnet-ef



\# Create migration in Infrastructure, using Presentation.Api as the startup project

dotnet ef migrations add InitialCreate -p src\\Infrastructure -s src\\Presentation.Api



dotnet ef database update -p src/Infrastructure -s src/Presentation.Api



Or run the builds separately



dotnet build src/Presentation.Api -c Debug

dotnet build src/Infrastructure -c Debug

dotnet ef database update -p src/Infrastructure -s src/Presentation.Api --no-bui







EF Core init (automatic):



using Infrastructure.Persistence; // at top of file



// ...



// Ensure database is created \& migrations are applied (safe to keep in dev; OK in prod too)

using (var scope = app.Services.CreateScope())

{

&nbsp;   var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

&nbsp;   await db.Database.MigrateAsync();

}



app.Run();



