# ComputerClubManager

Консольное приложение на C# для администратора компьютерного клуба. Все данные хранятся в памяти до выхода из программы.

## Запуск

В корневой папке репозитория выполните команду с установленным .NET SDK 9 или 10.

```sh
dotnet run --project ComputerClubManager -p:EnableProjectDataOnBuild=false
```

## Демонстрация

Одна реальная секунда соответствует одной игровой минуте.

| Компьютеры | Тариф | Рублей в игровую минуту |
|---|---|---:|
| 01–05 | Standard | 2 |
| 06–08 | VIP | 3 |
| 09–10 | Bootcamp | 4 |

1. Через пункт 1 зарегистрируйте клиента. У первого клиента ID 1.
2. Через пункт 3 внесите 100 рублей на его счёт. Можно вводить копейки через запятую или точку.
3. Через пункт 5 выберите клиента 1 и компьютер 10. Баланса хватит на 25 секунд.
4. Пункт 6 покажет активные сессии. Можно пополнять баланс во время игры и запускать сессии других клиентов.
5. Через пункт 7 введите номер компьютера для досрочного завершения. Остаток сохраняется у клиента. При нулевом балансе место освобождается автоматически.
6. Проверьте остаток через пункт 2, компьютеры через пункт 4 и выручку через пункт 8. В выручку входят только фактические списания.
7. Завершите все сессии и выберите 0 для выхода.

## Диаграмма классов после рефакторинга

![UML-диаграмма восьми классов ComputerClubManager](docs/ComputerClubManager.png)

[Открыть в полном размере](docs/ComputerClubManager.png) · [Исходник для draw.io](docs/ComputerClubManager.drawio)

## Диаграмма классов до рефакторинга

```mermaid
classDiagram
    Program ..> ComputerClub : создаёт
    ComputerClub "1" --> "0..*" Client : clients
    ComputerClub "1" --> "10" Computer : computers
    ComputerClub "1" --> "0..*" Session : sessions
    Session "0..*" --> "1" Client
    Session "0..*" --> "1" Computer
    class ComputerClub {
        -decimal revenue
        +RunMenu()
        +RegisterClient()
        +ShowClients()
        +AddBalance()
        +ShowComputers()
        +StartSession()
        +ShowSessions()
        +ShowRevenue()
        -ReadInput() string
        -UpdateSessions()
        -StopSession()
        -EndSession(Session session)
    }
    class Client {
        +int Id
        +string Name
        +decimal Balance
    }
    class Computer {
        +int Id
        +string Tariff
        +decimal PricePerMinute
        +bool IsBusy
    }
    class Session {
        +Client Client
        +Computer Computer
        +DateTime StartTime
        +DateTime? EndTime
        +bool IsActive
        +Stopwatch Timer
        +decimal Paid
    }
```
