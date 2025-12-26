# Система челночной сортировки (Cocktail Shaker Sort)

Клиент-серверное приложение для реализации алгоритма челночной сортировки (Cocktail Shaker Sort) по Дональду Кнуту.

---

## Описание

Система предназначена для сортировки неотсортированных массивов чисел методом челночной сортировки. Консольное приложение реализовано с использованием клиент-серверной архитектуры, где клиентская часть выполняет сбор данных от пользователя и отправляет запрос на сервер для сортировки, а серверная часть выполняет челночную сортировку и возвращает результат клиенту.

---

## Архитектура

- **Client (CLI)**: консольное приложение, общается с API по HTTP, хранит локальные зашифрованные логи
- **Server (API)**: Minimal API (.NET 8), челночная сортировка, логирование в SQLite, авторизация (cookie)
- **DB**: SQLite (`./data/users.db`) с таблицами `users`, `logs`

---

## Структура проекта

```
CocktailSortSystem/
├── Server/           # API
│   ├── Modules/      # Sorting, Logging, Database
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Server.csproj
│   └── Dockerfile
│
├── Client/           # CLI
│   ├── Program.cs
│   ├── Modules/      # Validation, Encryption, HttpClient with retries
│   ├── Client.csproj
│   └── Dockerfile
│
├── docker-compose.yml
├── CocktailSortSystem.sln
└── README.md
```

---

## Возможности

- Сортировка челночным методом с метаданными: количество проходов (прямых и обратных), время выполнения, время завершения
- Логи: входные/выходные массивы, уровни логов, фильтры
- Авторизация: регистрация/вход (cookie)
- Контейнеризация: Docker, Docker Compose
- Swagger UI для API
- CLI для работы с API

---

## Быстрый старт

### Docker Compose
```bash
docker compose up --build
```

После запуска:
- API сервер: `http://localhost:5247`
- Swagger UI: `http://localhost:5247/swagger`
- CLI внутри контейнера: `docker attach cocktail-sort-client` (интерактивная консоль)

### Локально

Сервер:
```bash
cd Server
dotnet restore
dotnet run
```

CLI:
```bash
cd Client
dotnet restore
dotnet run
```

---

## Использование (CLI)

1. Запустите клиент (локально или через `docker attach cocktail-sort-client`)
2. Войдите или зарегистрируйтесь
3. Сортировка: введите массив вручную или укажите файл, выберите направление
4. Логи: смотрите локальные сохранённые или серверные (нужна авторизация)
5. Настройки вывода: включить/выключить поля результата (исходный/отсортированный массив, количество проходов, время, дата завершения)

---

## API (Swagger)

Открыть `http://localhost:5247/swagger` и использовать интерактивную документацию:
- `POST /api/signup` — регистрация
- `POST /api/login` — вход (устанавливает cookie)
- `POST /api/sort` — сортировка (cookie обязательна)
- `GET /api/logs` — логи (cookie обязательна)

---

## Модульная система (Server)

- **CocktailShakerSortModule** — челночная сортировка (Cocktail Shaker Sort)
- **LogManager** — логирование в SQLite, хранение входных/выходных массивов
- **DBManager** — работа с SQLite, пользователи и логи

---

## Алгоритм челночной сортировки

Челночная сортировка (Cocktail Shaker Sort) - это двунаправленная версия пузырьковой сортировки:

1. Алгоритм проходит слева направо, сравнивая соседние элементы и меняя их местами, если они не в правильном порядке (прямой проход)
2. После каждого полного прохода сужает границы, так как крайние элементы уже на своих местах
3. Затем проходит справа налево (обратный проход)
4. Процесс повторяется, пока массив не будет отсортирован полностью

Алгоритм подсчитывает количество выполненных проходов (включая прямые и обратные).

---

## Конфигурация

### Сервер
- `PORT` — порт (по умолчанию 5247)
- `ASPNETCORE_URLS` — `http://0.0.0.0:5247`
- `Database:Path` — путь к БД (`./data/users.db` по умолчанию)

### Клиент (CLI)
- `SERVER_URL` — URL API (по умолчанию `http://localhost:5247`, в Docker — `http://server:5247`)

---

## База данных (SQLite)

- `users`: Id, Login (UNIQUE), Password (SHA256+Base64), CreatedAt
- `logs`: Id, Timestamp (UTC), Level, Message, UserId, InputArray (CSV), OutputArray (CSV), CreatedAt

---

## Docker

- `docker-compose.yml` поднимает `server` и `client`
- Volume `server-data` для хранения SQLite
- Сеть `sorting-network`
- Для работы с CLI в контейнере: `docker attach cocktail-sort-client`

---

## Технологии

- .NET 8, ASP.NET Core (Minimal API)
- SQLite
- Docker, Docker Compose
- Swagger / OpenAPI

---

## Лицензия

См. LICENSE в корне репозитория.

