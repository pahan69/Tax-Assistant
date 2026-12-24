# Налог-Помощник

  АРМ налогового консультанта — настольное приложение (WPF, .NET 10, архитектура MVVM)
  для учёта налогоплательщиков и налоговых расчётов на основе базы MS Access.

  ## Возможности
  - **Учёт налогоплательщиков** — список из базы, поиск по ИНН, фильтр по типу (физ-/юрлицо)
  - **Калькулятор НДФЛ** — ставка 13% / 15% (свыше 5 млн ₽), с выбором налогоплательщика
  - **Контроль задолженностей** — расчёт пеней за просрочку
  - **Декларатор** — расчёт налоговой базы (доход − вычеты)
  - **Отчёты** — сводка по налогоплательщику: начисления, суммы, просрочка

  ## Требования
  - Windows 10 / 11
  - .NET 10 SDK — https://dotnet.microsoft.com/download
  - **Microsoft Access Database Engine 2016 Redistributable (x64)** — драйвер для `.accdb`
    https://www.microsoft.com/en-us/download/details.aspx?id=54920 → `AccessDatabaseEngine_X64.exe`
  - Visual Studio 2022/2026 (или `dotnet` CLI)
  - Файл базы `Database2-Финалочка.accdb`

  ## Настройка
  1. Склонировать репозиторий.
  2. Положить файл базы `Database2-Финалочка.accdb` на свой компьютер.
  3. Открыть `TaxAssistant/appsettings.json` и указать путь к базе **на своей машине**:
     ```json
     {
       "DatabasePath": "C:\\путь\\к\\Database2-Финалочка.accdb"
     }
     (двойные обратные слэши \\ обязательны)

  Запуск

  - Visual Studio: открыть TaxAssistant.sln → нажать F5.
  - Командная строка: dotnet run --project TaxAssistant

  Тесты

  - Visual Studio: Test → Run All Tests
  - Командная строка: dotnet test

  Архитектура (MVVM, 4 слоя)

  - Models — сущности (Taxpayer, Charge, TaxDebt, Declaration…)
  - Data — TaxDbContext (EF Core + EntityFrameworkCore.Jet), подход Database First
  - Services — бизнес-логика за интерфейсами (расчёты, доступ к данным)
  - ViewModels + Views — экраны WPF (CommunityToolkit.Mvvm)

  Авторы
  Швец А.Е., Осинцев А.И. — группа 2407В2.
