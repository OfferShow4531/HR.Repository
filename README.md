# HR Leave Management (Clean Architecture)

Система управления отпусками сотрудников: типы отпусков, выделение дней сотрудникам,
подача и согласование заявок. Проект построен по принципам **Clean Architecture** и
состоит из ASP.NET Core Web API (бэкенд) и Blazor WebAssembly (фронтенд на MudBlazor).

---

## Технологии

**Backend**
- .NET 8, ASP.NET Core Web API
- Entity Framework Core (две БД: прикладная и Identity)
- MediatR — паттерн CQRS (команды/запросы и их обработчики)
- AutoMapper — маппинг доменных сущностей в DTO
- FluentValidation — валидация команд
- ASP.NET Core Identity + JWT — аутентификация и роли
- Serilog — логирование

**Frontend (Blazor WebAssembly)**
- MudBlazor `7.15.0` — UI-компоненты (Material Design)
- Blazored.Toast — всплывающие уведомления
- Blazored.LocalStorage — хранение JWT-токена в браузере
- NSwag — автогенерируемый типобезопасный HTTP-клиент к API

---

## Архитектура

Зависимости направлены внутрь, к доменному ядру:

```
            ┌─────────────────────────────┐
            │          BlazorUI           │  ← пользовательский интерфейс (WASM)
            └──────────────┬──────────────┘
                           │ HTTP (NSwag-клиент)
            ┌──────────────▼──────────────┐
            │             Api             │  ← контроллеры, middleware, точка входа
            └──────────────┬──────────────┘
                           │
            ┌──────────────▼──────────────┐
            │         Application         │  ← CQRS (MediatR), DTO, валидаторы, контракты
            └───┬───────────┬─────────┬───┘
                │           │         │
     ┌──────────▼───┐ ┌─────▼─────┐ ┌─▼───────────┐
     │ Persistence  │ │ Identity  │ │Infrastructure│  ← реализации контрактов
     └──────┬───────┘ └─────┬─────┘ └──────────────┘
            │               │
            └───────┬───────┘
            ┌───────▼───────┐
            │     Domain    │  ← сущности, базовые абстракции (ядро, без зависимостей)
            └───────────────┘
```

Ключевая идея: **Application** описывает *контракты* (интерфейсы репозиториев, сервисов),
а конкретные реализации живут в **Persistence**, **Identity**, **Infrastructure** и
подключаются через DI. Домен ни от чего не зависит.

---

## Структура решения

| Проект | Назначение |
|---|---|
| **HR.LeaveManagement.Domain** | Доменные сущности (`LeaveRequest`, `LeaveType`, `LeaveAllocation`) и базовый `BaseEntity`. Ядро без внешних зависимостей. |
| **HR.LeaveManagement.Application** | Слой приложения: фичи по CQRS (`Features/*/Commands`, `Features/*/Queries` с обработчиками MediatR), DTO, FluentValidation-валидаторы, AutoMapper-профили (`MappingProfiles`), контракты (`Contracts`), исключения (`Exceptions`). |
| **HR.LeaveManagement.Persistence** | EF Core для прикладной БД: `HrDatabaseContext`, репозитории (`Repositories`), конфигурации сущностей, миграции. |
| **HR.LeaveManagement.Identity** | ASP.NET Core Identity: `ApplicationUser`, `AuthService` (выдача JWT), `UserService`, `HRLeaveManagementIdentityDbContext`, миграции Identity. |
| **HR.LeaveManagement.Infrastructure** | Кросс-срезовая инфраструктура (например, отправка email) — реализации контрактов из Application. |
| **HR.LeaveManagement.Api** | Web API: контроллеры (`LeaveTypes`, `LeaveAllocations`, `LeaveRequest`, `Auth`), `ExceptionMiddleware`, конфигурация Swagger/JWT, `Program.cs`. |
| **HR.LeaveManagement.BlazorUI** | Фронтенд на Blazor WASM: страницы (`Pages`), сервисы-обёртки над API (`Services`), сгенерированный NSwag-клиент (`Services/Base/ServiceClient.cs`), провайдер состояния аутентификации (`Providers`), модели (`Models`), лейаут и меню (`Layout`). |
| **HR.LeaveManagement.Application.UntTests** | Модульные тесты слоя Application. |
| **HR.LeaveManagement.Persistence.IntegrationTests** | Интеграционные тесты слоя Persistence. |

---

## Как это работает

1. **Аутентификация.** Пользователь входит через `Auth`-эндпоинт API → `AuthService` выдаёт
   **JWT**. Токен сохраняется в `localStorage` (Blazored.LocalStorage). `DelegatingHandler`
   (`AuthHeaderHandler`) автоматически подставляет его в заголовок `Authorization` каждого
   запроса к API.
2. **Роли.** Две роли — `Administrator` и `Employee`. Админ управляет типами отпусков,
   выделяет дни и согласует заявки; сотрудник подаёт и отменяет свои заявки. Разграничение —
   через `[Authorize(Roles=...)]` на API и `AuthorizeView` в UI.
3. **Поток данных.** UI вызывает сервис → сгенерированный NSwag-клиент шлёт HTTP-запрос →
   контроллер API отправляет команду/запрос через **MediatR** → обработчик обращается к
   репозиторию (EF Core) → результат маппится в DTO (AutoMapper) и возвращается в UI.
4. **Бизнес-правила.** Заявку на отпуск можно подать только при наличии выделенных дней
   (`LeaveAllocation`) по выбранному типу отпуска у данного сотрудника.

### Базы данных
Используются **две** независимые БД со своими контекстами и строками подключения:
- прикладная (`HrDatabaseContext`) — типы отпусков, аллокации, заявки;
- Identity (`HRLeaveManagementIdentityDbContext`) — пользователи и роли.

---

## Запуск проекта

### Требования
- .NET 8 SDK
- SQL Server (или LocalDB)

### Настройка
1. Пропишите строки подключения в `HR.LeaveManagement.Api/appsettings.json`
   (прикладная БД и Identity БД), а также секрет для JWT (`JwtSettings`).
2. Примените миграции для обеих БД (из папки решения):
   ```bash
   dotnet ef database update --project HR.LeaveManagement.Persistence --startup-project HR.LeaveManagement.Api
   dotnet ef database update --project HR.LeaveManagement.Identity   --startup-project HR.LeaveManagement.Api
   ```

### Запуск
Нужно запустить **два** проекта одновременно: API и BlazorUI.
```bash
# Терминал 1 — API (по умолчанию https://localhost:7022)
dotnet run --project HR.LeaveManagement.Api

# Терминал 2 — фронтенд (по умолчанию https://localhost:7149)
dotnet run --project HR.LeaveManagement.BlazorUI
```
> Базовый адрес API задаётся в `HR.LeaveManagement.BlazorUI/Program.cs`
> (`AddHttpClient<IClient, Client>(... BaseAddress = https://localhost:7022)`).
> Если порт API другой — поправьте здесь.

### Тесты
```bash
dotnet test
```

---

## Полезно знать

- **Регенерация API-клиента.** При изменении контроллеров/DTO на стороне API нужно заново
  сгенерировать NSwag-клиент (`Services/Base/ServiceClient.cs`) из обновлённого `swagger.json`
  — запуском `.nswag`-конфига в `HR.LeaveManagement.BlazorUI/Services/Base/`.
- **Статика UI-пакетов** подключается в `wwwroot/index.html` по пути `_content/<PackageId>/...`
  (например, `_content/MudBlazor/MudBlazor.min.css`).
- **Логи** Serilog пишутся в `./logs/` (эта папка в `.gitignore`).
