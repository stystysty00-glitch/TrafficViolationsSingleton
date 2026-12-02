# Облік порушень правил дорожнього руху — Патерн «Одинак» (Singleton, C# / .NET)

Візуальний багатоформний застосунок **Windows Forms** з окремою DLL-бібліотекою **`TrafficViolationsSingletonLib`**, що демонструє використання патерну проєктування **Singleton (Одинак)** у предметній області **обліку порушень правил дорожнього руху (ПДР)**.

---

## Реалізовані класи-Одинаки у DLL-бібліотеці (`TrafficViolationsSingletonLib.dll`)

Усі три класи патерну винесені в окремий проєкт бібліотеки класів `TrafficViolationsSingletonLib` та реалізують потокобезпечний патерн **Singleton** (`private` конструктор + `public static Instance`):

1. **`DbManager`** (`Singletons/DbManager.cs`) — глобальна точка доступу до локальної бази даних протоколів порушень ПДР (`traffic_violations_db.json`): вибірка, фільтрація, додавання протоколів, позначення оплати штрафів, видалення записів.
2. **`DocumentSaver`** (`Singletons/DocumentSaver.cs`) — глобальна точка доступу до файлового репозиторію документів (`DocumentsRepository/`), куди зберігаються постанови про адміністративні правопорушення, зведені звіти та файли журналу.
3. **`Logger`** (`Singletons/Logger.cs`) — глобальний сервіс логування, який записує всі дії користувача у всіх формах і всі звернення до бази даних у файл `operations_log.txt`.

### Взаємозв'язок між класами
- **`DbManager` → `Logger`:** клас `DbManager` зберігає пряме посилання на `Logger` (`public Logger Logger { get; }`) і автоматично логує кожну операцію з базою даних за його допомогою.
- **`Logger` → `DocumentSaver`:** клас `Logger` зберігає пряме посилання на `DocumentSaver` (`public DocumentSaver DocumentSaver { get; }`) і здійснює запис логів у файл виключно за допомогою `DocumentSaver`.

---

## Багатоформна архітектура клієнтського застосунку (`TrafficViolationsApp`)

Проєкт складається з **трьох форм**, які одночасно працюють із тими самими єдиними екземплярами `DbManager.Instance`, `Logger.Instance` та `DocumentSaver.Instance`:

1. **`MainForm` (Головна форма)** — реєстр протоколів порушень ПДР, пошук і фільтрація за статусом оплати, позначення сплати штрафу, видалення протоколу, збереження постанови у файл та відображення `HashCode` активних екземплярів Одинаків.
2. **`AddViolationForm` (Форма 2)** — реєстрація нового протоколу порушення ПДР за довідником статей КУпАП з автоматичним оновленням головної таблиці через єдиний `DbManager.Instance`.
3. **`AuditAndDocsForm` (Форма 3)** — перегляд файлу логів `operations_log.txt` у реальному часі, перегляд збережених постанов і зведених звітів у репозиторії `DocumentSaver`, а також вбудована перевірка єдиності екземплярів (`ReferenceEquals`) і ланцюжка посилань `DbManager -> Logger -> DocumentSaver`.

---

## Як запустити проєкт

### У Visual Studio
1. Відкрийте рішення `TrafficViolationsSingleton.sln`.
2. Натисніть **F5**, щоб зібрати бібліотеку `TrafficViolationsSingletonLib.dll` і запустити `TrafficViolationsApp`.

### Через термінал (.NET CLI)
```bash
dotnet build TrafficViolationsSingleton.sln
dotnet run --project TrafficViolationsApp/TrafficViolationsApp.csproj
```
