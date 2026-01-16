# Restaurant CRM - Core Service

Mikroserwis CRUD dla systemu Restaurant CRM.

## Funkcjonalności

- Pełny CRUD na rezerwacjach
- Autoryzacja JWT
- Logowanie operacji do Logs Service

## Technologie

- ASP.NET Core 8.0
- Entity Framework Core 8.0
- MySQL 8.0

## Uruchomienie

Patrz główny README w katalogu `restaurant-crm-gateway`.

## API Endpoints

| Metoda | Endpoint | Opis |
|--------|----------|------|
| GET | `/api/reservations` | Lista rezerwacji |
| GET | `/api/reservations/{id}` | Szczegóły rezerwacji |
| POST | `/api/reservations` | Nowa rezerwacja |
| PUT | `/api/reservations/{id}` | Aktualizacja |
| DELETE | `/api/reservations/{id}` | Usunięcie |
