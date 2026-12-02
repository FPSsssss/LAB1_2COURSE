# Лабораторная работа: сущность «Бутылка воды»

Готовый проект переработан под предметную область **«Бутылка воды»**.
Старая сущность `Worker` (сотрудник) полностью удалена из кода, классов,
интерфейсов, DTO, событий, SQL-схемы, форм и консольного меню.

## Сущность

Класс `WaterBottle` (проект `ClassLibrary1`, файл `WaterBottle.cs`):

| Поле | Тип | Смысл |
|------|-----|-------|
| `ID` | `int` | идентификатор бутылки |
| `Name` | `string` | название |
| `Brand` | `string` | бренд (производитель) |
| `Volume` | `decimal` | объём, л |
| `Price` | `decimal` | цена, руб. |

Отчёты:

1. **Количество бутылок по брендам** — `GroupByBrand()`.
2. **Средняя цена по брендам** — `AveragePriceByBrand()`.

## Структура папок

Все проекты лежат в одной папке решения `LAB1_2COURSE_WaterBottle`:

```
LAB1_2COURSE_WaterBottle
├── LAB1_2COURSE.sln          — файл решения (открывать в Visual Studio)
├── ClassLibrary1             — доменная модель (WaterBottle, IDomainObject, IRepository)
├── BusinessLogical           — бизнес-логика (IModel, Logic, ReportService, модули Ninject)
├── DataAccessLayer           — доступ к данным (Entity Framework + Dapper)
├── Shared                    — DTO, интерфейс IView, аргументы событий
├── ConsoleApp1               — консольное представление (проект LAB1_2COURSE)
├── WindowsFormsApp1          — WinForms-представление (Form1, Form2, Form3)
├── Presenter                 — Presenter и точка входа (Program)
└── packages                  — NuGet-пакеты (EntityFramework, Dapper, Ninject)
```

Папки `bin`, `obj`, `.vs` создаются автоматически при сборке — их создавать вручную не нужно.
Проект `WinFormsApp1` (пустой шаблон под .NET 8) из исходного архива удалён, так как не входил в решение.

## Как открыть и запустить

1. Открыть `LAB1_2COURSE.sln` в Visual Studio 2022.
2. Проект запуска по умолчанию — `Presenter`.
3. Сборка: **Сборка → Пересобрать решение**.
4. Запуск WinForms: `F5` (или `Ctrl+F5`).
5. Запуск консольного режима:

```
Presenter.exe --console
```

Строка подключения находится в `Presenter/App.config`
(`Data Source=(LocalDB)\MSSQLLocalDB`). Таблица `dbo.WaterBottles`
создаётся автоматически при первом запуске (Dapper `EnsureCreated`).

## Что изменено по сравнению с исходником

- `Worker` → `WaterBottle`; `Department` → `Brand`; `Salary` → `Price`; добавлен `Volume`.
- `WorkerInputEventArgs` → `WaterBottleInputEventArgs`,
  `WorkerIdEventArgs` → `WaterBottleIdEventArgs`.
- `DepartmentCountDto` → `BrandCountDto`,
  `DepartmentAverageSalaryDto` → `BrandAveragePriceDto`.
- `WorkerPresenter` → `WaterBottlePresenter`.
- Методы модели: `AddWaterBottle`, `DeleteWaterBottle`, `UpdateWaterBottle`,
  `GroupByBrand`, `AveragePriceByBrand`.
- События `IView`: `AddWaterBottleRequested`, `UpdateWaterBottleRequested`,
  `DeleteWaterBottleRequested`, `ShowWaterBottlesRequested`,
  `ShowBrandCountsRequested`, `ShowAveragePricesRequested`.
- Таблица БД: `Workers` → `WaterBottles`, `DbSet<Worker> Workers` → `DbSet<WaterBottle> WaterBottles`.
- Обновлены все три WinForms-формы, консольное меню, подписи полей и заголовки отчётов.
- Добавлена проверка объёма и цены (положительное число, поддерживается и `0,5`, и `0.5`).
- Подписка модели на перерисовку вида сделана по лекции:
  `model.DataChanged += view.RedrawForm;`
  (для этого `DataChanged` имеет тип
  `Action<IEnumerable<IEnumerable<object>>>`, а `IView.RedrawForm` принимает
  готовые строки данных).
- Метода `RefreshWaterBottles` в презентере нет: данные для таблицы
  формирует модель и передаёт их через `DataChanged` напрямую в `RedrawForm`.
