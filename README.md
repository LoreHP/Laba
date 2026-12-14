# Laba
# Магазин обуви (Desktop-приложение на Avalonia UI)

Кроссплатформенное настольное приложение с графическим интерфейсом пользователя (GUI), разработанное в среде **Visual Studio Code** на платформе **.NET 9.0** с использованием фреймворка **Avalonia UI** и **Entity Framework Core** (MySQL).

Проект выполнен в рамках практической работы по теме: *«Установка Visual Studio Code, .NET SDK и Avalonia.app»*.
---

## Функционал приложения
* **Авторизация пользователей:** вход по логину и паролю с проверкой роли в базе данных, а также гостевой вход.
* **Просмотр каталога товаров:** отображение списка обуви с фотографиями, категориями, подкатегориями, производителями, ценами и доступными размерами.
* **Управление товарами (CRUD):** добавление новых позиций, редактирование существующих карточек товаров и удаление записей.

---

## Технологический стек
* **Платформа:** .NET 9.0 SDK
* **UI-фреймворк:** Avalonia UI
* **ORM и работа с БД:** Entity Framework Core (`Pomelo.EntityFrameworkCore.MySql`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design`)
* **СУБД:** MySQL 8.0+
* **Среда разработки:** Visual Studio Code

---

## Структура проекта
```text
├── AllUserControl/     # Пользовательские элементы управления (AuthUC, MainUC и др.)
├── Entities/           # Модели сущностей и контекст базы данных (ShoeStoreContext)
├── Models/             # Вспомогательные классы и подключение к БД (Context)
├── Таблицы/            # Вспомогательные материалы и данные таблиц
├── App.axaml           # Ресурсы и стили приложения
├── MainWindow.axaml    # Главное окно приложения с контейнером навигации
├── Program.cs          # Точка входа в приложение
├── obuv.csproj         # Файл конфигурации проекта и зависимостей NuGet
└── shoe_store.sql      # Дамп базы данных MySQL для развёртывания
```

---

## Инструкция по запуску

### 1. Предварительные требования
Убедитесь, что на компьютере установлены:
* [.NET SDK](https://microsoft.com) (версии 8.0 или 9.0)
* Сервер **MySQL** (версии 8.0 и выше)

### 2. Развёртывание базы данных
1. Создайте пустую базу данных с именем `shoe_store` в MySQL.
2. Импортируйте в неё дамп **`shoe_store.sql`** из корня репозитория:
   * **Через терминал:**
     ```bash
     mysql -u root -p shoe_store < shoe_store.sql
     ```
   * **Через MySQL Workbench:** выберите *Server* → *Data Import* → *Import from Self-Contained File*, укажите `shoe_store.sql`, выберите целевую схему `shoe_store` и нажмите *Start Import*.

### 3. Настройка строки подключения
Откройте файл `Entities/ShoeStoreContext.cs` и при необходимости измените параметры подключения (сервер, порт, логин и пароль) в методе `OnConfiguring`:
```csharp
optionsBuilder.UseMySql(
    "server=localhost;port=3306;database=shoe_store;uid=root;pwd=12345",
    Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.36-mysql")
);
```

### 4. Сборка и запуск приложения
Откройте папку проекта в терминале или Visual Studio Code и выполните:
```bash
dotnet restore
dotnet run
```
