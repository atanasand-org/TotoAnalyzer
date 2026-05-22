# TotoAnalyzer

Конзолно приложение на C# (.NET 8), което анализира статистиката на Български спортен тотализатор 6/49.

## Функционалности

- Изтегляне на данни от интернет чрез HttpClient
- Разпознаване на TXT файлове
- Разпознаване на DOCX файлове
- Анализ с LINQ
- Топ най-чести числа
- Горещи двойки
- Разпределение по десетици
- ASCII Bar Chart
- Heat Map визуализация
- Филтриране по период
- Интерактивно конзолно меню

## Технологии

- C#
- .NET 8
- LINQ
- HttpClient
- Console Visualization

## Структура

- DataLoader.cs
- Statistics.cs
- Visualizer.cs
- DrawResult.cs
- Program.cs

## Стартиране

```bash
dotnet run
```

## Данни

Данните се зареждат от:

https://info.toto.bg/statistika/6x49

## Меню
## Screenshots

### Main Menu

![Menu](screenshots/menu.png)

### Top Numbers

![Top Numbers](screenshots/topnumbers.png)

### Hot Pairs

![Hot Pairs](screenshots/hotpairs.png)

### Distribution

![Distribution](screenshots/distribution.png)

### Heat Map

![Heat Map](screenshots/heatmap.png)

## Автор

Atanas Andreev 24250121004