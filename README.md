# PcComponentsApi

REST Web API do zarządzania komputerami i komponentami, wykonane w ASP.NET Core oraz Entity Framework Core Code First.

## Warstwy projektu

- `Controllers` - warstwa API/prezentacji.
- `Services` - logika biznesowa oraz mapowanie encji na DTO.
- `Repositories` - komunikacja z bazą danych przez Entity Framework Core.
- `Data` - `AppDbContext`, konfiguracja tabel, relacji i seed data.
- `Models` - encje bazy danych.
- `DTOs` - obiekty wejściowe i wyjściowe API.

## Endpointy

- `GET /api/pcs`
- `GET /api/pcs/{id}/components`
- `POST /api/pcs`
- `PUT /api/pcs/{id}`
- `DELETE /api/pcs/{id}`

## Uruchomienie

```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Connection string znajduje się w pliku `appsettings.json`.
