\# API Test Framework - QA Automation Project



Автоматизированное тестирование REST API с использованием C#, NUnit и RestSharp.



\## 📋 Описание



Тестовый фреймворк для функционального и нагрузочного тестирования REST API. Разработан в рамках подготовки к вакансии QA Automation Engineer.



\## 🛠 Технологический стек



\- \*\*Язык:\*\* C# (.NET 8.0)

\- \*\*Тестовый фреймворк:\*\* NUnit 3.14

\- \*\*HTTP клиент:\*\* RestSharp 110.2

\- \*\*Assertions:\*\* FluentAssertions 6.12

\- \*\*Логирование:\*\* Serilog (опционально)

\- \*\*Retry политики:\*\* Polly (опционально)

\- \*\*CI/CD:\*\* GitLab CI / Jenkins (готово к интеграции)



\## 🏗 Структура проекта



```

ApiTestFramework/

├── Clients/              # API клиенты (Page Object Pattern)

│   └── HttpBinClient.cs

├── Models/               # Модели данных (Request/Response)

│   └── PostResponse.cs

├── Tests/                # Тестовые сценарии

│   ├── StatusCodeTests.cs

│   ├── PostRequestTests.cs

│   ├── HeadersTests.cs

│   └── DelayTests.cs

├── Configuration/        # Конфигурация и настройки

│   └── TestSettings.cs

├── appsettings.json      # Конфигурационный файл

└── README.md

```



\## 🚀 Быстрый старт



\### Предварительные требования



\- .NET SDK 8.0+

\- Docker (для тестового API)

\- Git



\### 1. Клонирование репозитория



```bash

git clone <repository-url>

cd ApiTestFramework

```



\### 2. Запуск тестового API



\#### Локально (Docker):

```bash

docker run -d -p 8080:80 kennethreitz/httpbin

```



\#### Или через docker-compose:

```bash

docker-compose up -d

```



\### 3. Настройка конфигурации



Отредактируйте `appsettings.json`:



```json

{

&nbsp; "ApiSettings": {

&nbsp;   "BaseUrl": "http://localhost:8080",

&nbsp;   "Timeout": 30,

&nbsp;   "RetryCount": 3

&nbsp; }

}

```



\### 4. Установка зависимостей



```bash

dotnet restore

```



\### 5. Запуск тестов



```bash

\# Все тесты

dotnet test



\# С подробным выводом

dotnet test --logger "console;verbosity=detailed"



\# Только определенная категория

dotnet test --filter "Category=Functional"



\# Конкретный тест

dotnet test --filter "FullyQualifiedName~GetStatus\_200\_ReturnsSuccess"

```



\## 📊 Категории тестов



\- \*\*Functional\*\* - Функциональные тесты (проверка бизнес-логики)

\- \*\*Smoke\*\* - Smoke тесты (быстрая проверка основных функций)

\- \*\*Regression\*\* - Регрессионные тесты

\- \*\*Performance\*\* - Тесты производительности (в разработке)



\## 🧪 Примеры тестов



\### Проверка статус кодов

```csharp

\[Test]

public async Task GetStatus\_200\_ReturnsSuccess()

{

&nbsp;   var response = await \_client.GetStatus(200);

&nbsp;   response.StatusCode.Should().Be(HttpStatusCode.OK);

}

```



\### Параметризованные тесты

```csharp

\[TestCase(200, HttpStatusCode.OK)]

\[TestCase(404, HttpStatusCode.NotFound)]

\[TestCase(500, HttpStatusCode.InternalServerError)]

public async Task GetStatus\_VariousCodes\_ReturnsExpectedStatusCode(

&nbsp;   int requestedCode, HttpStatusCode expectedStatus)

{

&nbsp;   var response = await \_client.GetStatus(requestedCode);

&nbsp;   response.StatusCode.Should().Be(expectedStatus);

}

```



\## 🔧 Конфигурация для разных окружений



\### Локальная разработка

```bash

dotnet test

```



\### Staging окружение

```bash

$env:TEST\_ENV="staging"

dotnet test

```



\### Production (Smoke тесты)

```bash

$env:TEST\_ENV="prod"

dotnet test --filter "Category=Smoke"

```



\## 📈 CI/CD интеграция



\### GitLab CI пример (.gitlab-ci.yml):



```yaml

stages:

&nbsp; - build

&nbsp; - test



build:

&nbsp; stage: build

&nbsp; script:

&nbsp;   - dotnet restore

&nbsp;   - dotnet build



functional\_tests:

&nbsp; stage: test

&nbsp; services:

&nbsp;   - name: kennethreitz/httpbin

&nbsp;     alias: httpbin

&nbsp; script:

&nbsp;   - dotnet test --logger "trx;LogFileName=test\_results.xml"

&nbsp; artifacts:

&nbsp;   reports:

&nbsp;     junit: "\*\*/test\_results.xml"

```



\## 📝 Отчеты



Результаты тестов сохраняются в:

\- `TestResults/` - TRX файлы

\- `logs/` - Логи выполнения (Serilog)

\- `reports/` - HTML отчеты (опционально)



\## 🐛 Troubleshooting



\### Тесты падают с "Connection refused"



Проверьте что API запущен:

```bash

curl http://localhost:8080/status/200

```



\### Timeout ошибки



Увеличьте значение в `appsettings.json`:

```json

"Timeout": 60

```



\### Проблемы с портами



Измените порт в docker-compose.yml или appsettings.json.



\## 📚 Полезные команды



```bash

\# Очистка проекта

dotnet clean



\# Пересборка

dotnet build --no-incremental



\# Запуск с фильтрацией

dotnet test --filter "TestCategory=Smoke"



\# Генерация coverage отчета

dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

```



\## 🎯 TODO / Roadmap



\- \[ ] Добавить Allure отчеты

\- \[ ] Реализовать нагрузочное тестирование (NBomber)

\- \[ ] Добавить contract testing (Pact)

\- \[ ] Интеграция с Kubernetes

\- \[ ] BDD тесты (SpecFlow)



\## 👤 Автор



Разработано в рамках тестового задания для позиции QA Automation Engineer.



\## 📄 Лицензия



MIT License



---



\*\*Дата создания:\*\* 2025  

\*\*Последнее обновление:\*\* 2025-10-05

