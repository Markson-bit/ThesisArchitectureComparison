# ThesisArchitectureComparison

Projekt badawczy do pracy magisterskiej porównującej architekturę monolityczną i mikrousługową.

## Aktualny model badawczy

### Monolit

`AppMonolithic.Api` korzysta z jednej bazy danych `monolith_db`, która zawiera wszystkie obszary systemu:

- `users`, `user_addresses`,
- `products`, `categories`,
- `orders`, `order_items`,
- `payments`, `payment_methods`,
- dodatkowo `shipments`, `reviews` dla scenariuszy bardziej złożonych.

### Mikroserwisy

Każdy mikroserwis korzysta z własnego źródła danych:

- `Users.Api` → `users_db` (`users`, `user_addresses`),
- `Products.Api` → `products_db` (`products`, `categories`),
- `Orders.Api` → `orders_db` (`orders`, `order_items`),
- `Payments.Api` → `payments_db` (`payments`, `payment_methods`),
- `Reports.Api` nie ma własnej bazy — agreguje dane przez HTTP z pozostałych API.

Takie podejście pozwala symulować niezależne części systemu zamiast jednego silnie relacyjnego schematu współdzielonego przez wszystkie usługi.

## Uruchomienie środowiska

```bash
docker compose up --build
```

Przy zmianach w skryptach SQL najlepiej usunąć wolumeny:

```bash
docker compose down -v
docker compose up --build
```

## Adresy usług

- Monolit: `http://localhost:5000`
- Users API: `http://localhost:5001`
- Products API: `http://localhost:5002`
- Orders API: `http://localhost:5003`
- Payments API: `http://localhost:5004`
- Reports API: `http://localhost:5005`

## Porty baz danych

- Monolit DB: `localhost:5432`, baza `monolith_db`
- Users DB: `localhost:5433`, baza `users_db`
- Products DB: `localhost:5434`, baza `products_db`
- Orders DB: `localhost:5435`, baza `orders_db`
- Payments DB: `localhost:5436`, baza `payments_db`

Dane logowania do każdej bazy:

- użytkownik: `postgres`
- hasło: `postgres`

## Główne endpointy

Monolit:

- `GET http://localhost:5000/api/users?take=5000`
- `GET http://localhost:5000/api/products?take=5000`
- `GET http://localhost:5000/api/orders?take=10000`
- `GET http://localhost:5000/api/payments?take=10000`
- `GET http://localhost:5000/api/dashboard?take=1000`
- `GET http://localhost:5000/api/reports/sales?take=100`

Mikroserwisy:

- `GET http://localhost:5001/api/users?take=5000`
- `GET http://localhost:5002/api/products?take=5000`
- `GET http://localhost:5003/api/orders?take=10000`
- `GET http://localhost:5004/api/payments?take=10000`
- `GET http://localhost:5005/api/reports/dashboard-http?take=1000`
- `GET http://localhost:5005/api/reports/sales-http?take=5000`

## Testy wydajnościowe

Z katalogu `Z_PerformanceTester`:

```bash
dotnet run -- 200 1 performance-c1.csv
dotnet run -- 200 10 performance-c10.csv
dotnet run -- 200 25 performance-c25.csv
```

Argumenty:

- `200` — liczba wszystkich żądań dla każdego scenariusza,
- `10` — liczba równoległych żądań,
- `performance-c10.csv` — plik wynikowy.
