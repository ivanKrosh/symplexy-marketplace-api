## Migration CLI Commands
Use the following commands to work with EF migrations.
Executed them from the root directory of this repo.

Create migration:
```
dotnet ef migrations add Init --project ./src/SymplexyMarketplace.Infrastructure --startup-project ./SymplexyMarketplace.Api --output-dir Persistence/Migrations
```

Remove the last migration:
```
dotnet ef migrations remove --project ./SymplexyMarketplace.Infrastructure --startup-project ./SymplexyMarketplace.Api
```

Create/update the database from migrations:
```
dotnet ef database update Init --startup-project ./SymplexyMarketplace.Api
```

Drop the database:
```
dotnet ef database drop --startup-project ./SymplexyMarketplace.Api
```