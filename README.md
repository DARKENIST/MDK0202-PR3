# Todo.Core

.NET-библиотека для управления списком задач.  
Практическое занятие #3: проектирование и публикация .NET-библиотеки с CI/CD.

## Возможности

- добавление задачи;
- удаление задачи по `Id`;
- поиск задач по подстроке без учёта регистра;
- отметка задачи выполненной/невыполненной;
- переименование задачи;
- unit-тесты xUnit;
- CI: сборка, тесты, упаковка `.nupkg`;
- CD: публикация пакета в GitHub Packages.

## Структура решения

TodoSolution/
├── Todo.Core/
│   ├── Todo.Core.csproj
│   ├── TodoItem.cs
│   └── TodoList.cs
├── Todo.Core.Tests/
│   ├── Todo.Core.Tests.csproj
│   └── TodoListTests.cs
├── .github/workflows/
│   ├── ci.yml
│   └── publish-package.yml
└── README.md