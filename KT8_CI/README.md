# КТ-8. Непрерывное интеграционное тестирование

Для проекта настроен простой конвейер GitHub Actions. При каждом `push` и создании pull request он получает код, устанавливает .NET 8, восстанавливает проект, собирает его и запускает интеграционный тест оформления заказа из eShopOnWeb.

Файл конвейера: `.github/workflows/ci.yml`.

<img width="397" height="219" alt="image" src="https://github.com/user-attachments/assets/14e4bc6b-6483-46fe-a11a-e10b47f57646" />

