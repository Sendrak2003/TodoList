TodoList – Clean Architecture (ASP.NET Core, EF Core, MediatR)

Обзор
Небольшое, но полноценное Todo API, демонстрирующее Чистую архитектуру (Clean Architecture) с CQRS через MediatR, Entity Framework Core, JWT‑аутентификацией и Swagger UI.

Технологии
- .NET 8 (ASP.NET Core Web API)
- EF Core 9 (провайдер SQL Server)
- MediatR (CQRS)
- JWT (Microsoft.AspNetCore.Authentication.JwtBearer)
- BCrypt.Net-Next (хеширование пароля)
- Swagger (Swashbuckle)

Структура решения
- Todo.Api – слой API (контроллеры, Program.cs, DI, Swagger)
- Todo.Application – слой приложения (CQRS команды/запросы, обработчики, интерфейсы)
- Todo.Infrastructure – инфраструктура (EF Core DbContext, миграции, сервисы)
- Todo.Domain – доменные сущности

Требования
- Установлен .NET SDK 8.x
- SQL Server LocalDB (идёт с Visual Studio) или ваш экземпляр SQL Server

Быстрый старт
1) Клонируйте репозиторий и откройте в IDE/терминале.
2) Настройка БД
   - По умолчанию используется SQL Server LocalDB. См. Todo.Api/appsettings.json:
     "ConnectionStrings:DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TodoListDb;Trusted_Connection=true;MultipleActiveResultSets=true"
   - Чтобы использовать другой SQL Server, замените строку подключения.
3) Примените миграции с сидином
   - Из каталога Todo.Infrastructure выполните:
     dotnet ef database update --startup-project ../Todo.Api
   - Создаст БД и применит InitialCreate + SeedData.
4) Запустите API
   - Из каталога Todo.Api:
     dotnet run
   - Swagger: https://localhost:{port}/swagger

Аутентификация
- Регистрация: POST /api/auth/register
  Тело: { "username": "admin", "password": "admin123" }
  В БД также засеян пользователь admin/admin123 (пароль захеширован).
- Вход: POST /api/auth/login → возвращает JWT‑токен
- В Swagger нажмите Authorize и вставьте: Bearer {token}

Эндпоинты Todo
- GET /api/todo – список всех задач (доступен без токена)
- GET /api/todo/search?q=ключ – поиск по названию (без токена)
- POST /api/todo – создать (нужен токен)
  Тело: { "title": "Новая задача" }
- PUT /api/todo/{id} – обновить (нужен токен)
  Тело: { "id": 1, "title": "Обновлено", "isCompleted": true }
- DELETE /api/todo/{id} – удалить (нужен токен)

CQRS (MediatR)
- Запросы (Queries)
  - GetTodosQuery – вернуть все задачи
  - SearchTodosQuery – поиск по ключевому слову
- Команды (Commands)
  - CreateTodoCommand – создать задачу
  - UpdateTodoCommand – обновить название/статус выполнения
  - DeleteTodoCommand – удалить по id

Модель данных (упрощённо)
- User: Id, Username (уникальный), PasswordHash
- TodoItem: Id, Title, IsCompleted, CreatedAtUtc, CompletedAtUtc

Миграции и сидинг
- Миграции лежат в Todo.Infrastructure/Persistence/Migrations
- Применить/обновить:
  dotnet ef database update --startup-project ../Todo.Api
- Создать новую миграцию (пример):
  dotnet ef migrations add <Name> --startup-project ../Todo.Api
- SeedData добавляет:
  - Пользователь: admin/admin123 (пароль захеширован)
  - 5 демонстрационных задач

Настройки
- Для тестов можно включить InMemory БД ("UseInMemoryDatabase": true в appsettings.json), но учтите: миграции EF на InMemory не выполняются.
- Параметры JWT в секции Jwt (Key, Issuer, Audience, ExpiresMinutes) в appsettings.json.

Диагностика неполадок
- Предупреждение о версии EF Tools (tools 9.0.6 vs runtime 9.0.8)
  - Обновите инструменты: dotnet tool update --global dotnet-ef
- Проблемы с подключением к SQL
  - Убедитесь, что установлен LocalDB, либо укажите строку подключения к вашему SQL Server.
- 401 на защищённых эндпоинтах
  - В Swagger нажмите Authorize и вставьте токен в формате: Bearer {token}
- Проблемы с портом/SSL
  - Проверьте applicationUrl (Todo.Api/Properties/launchSettings.json) или вывод консоли и используйте корректный URL.

Сборка и запуск (одной командой)
- Сборка решения (из корня):
  dotnet build
- Применить миграции и запустить API:
  cd Todo.Infrastructure && dotnet ef database update --startup-project ../Todo.Api && cd ../Todo.Api && dotnet run

Лицензия
MIT (или укажите свою).


# TodoList - Clean Architecture (.NET 8)

Запуск:
1. Разархивируй проект и открой `TodoList.sln` в Visual Studio 2022.
2. В `Todo.Api` -> appsettings.json можно переключить `UseInMemoryDatabase` на true для InMemory DB.
3. Для Code-First (SQL Server): убедись, что `UseInMemoryDatabase` = false и строка подключения корректна.
4. Выполни миграции (Package Manager Console):
   - `Add-Migration Initial -Project Todo.Infrastructure -StartupProject Todo.Api -Context ApplicationDbContext`
   - `Update-Database -Project Todo.Infrastructure -StartupProject Todo.Api -Context ApplicationDbContext`
5. Запусти `Todo.Api` (F5) — Swagger будет доступен.

Конечные точки:
- POST /api/auth/register  { username, password }
- POST /api/auth/login     { username, password } -> { token }
- GET  /api/todo           (public)
- POST /api/todo          (требует Bearer token)
