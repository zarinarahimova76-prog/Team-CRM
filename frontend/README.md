# Team CRM — Frontend

React + TypeScript + Vite интерфейс для командного CRM-проекта.

## Что уже работает в демо-режиме

- Dashboard со статистикой и последними студентами.
- Страница студентов: поиск, фильтр по группе, добавление, редактирование и удаление.
- Страница групп: поиск, добавление, редактирование и удаление.
- Просмотр состава группы.
- Страница входа (демо-вход).
- Настройки профиля интерфейса.
- Адаптивная боковая навигация.
- Данные сохраняются в `localStorage`, поэтому после перезапуска браузера демо-изменения остаются.

## Запуск на Mac

Нужен Node.js (LTS).

```bash
cd team-crm-frontend
npm install
npm run dev
```

Открой адрес, который покажет Vite, обычно `http://localhost:5173`.

Проверка production-сборки:

```bash
npm run build
```

## Демо-доступ

Любой непустой email и пароль длиной от 4 символов. Это только демонстрационный вход, не настоящая авторизация.

## Структура

```text
src/
├── app/
│   ├── App.tsx
│   └── ProtectedRoute.tsx
├── components/
│   ├── AppLayout.tsx
│   ├── Modal.tsx
│   ├── PageHeader.tsx
│   └── StatCard.tsx
├── data/
│   └── demoData.ts
├── features/
│   ├── auth/
│   │   └── LoginPage.tsx
│   ├── dashboard/
│   │   └── DashboardPage.tsx
│   ├── groups/
│   │   └── GroupsPage.tsx
│   └── students/
│       └── StudentsPage.tsx
├── lib/
│   ├── storage.ts
│   └── utils.ts
├── types/
│   └── index.ts
├── styles/
│   └── global.css
└── main.tsx
```

## Подключение Backend позже

Сейчас проект использует `src/data/demoData.ts` и `localStorage`. Когда ASP.NET Core API будет готов, нужно:
1. Уточнить реальные маршруты и DTO Backend.
2. Создать API-клиент в `src/lib/api.ts`.
3. Заменить функции чтения/изменения в страницах на запросы к API.
4. Подключить настоящую JWT-аутентификацию и обработку ошибок.

Не считать демо-вход настоящей защитой: он нужен только для разработки интерфейса. Не отправляйте `.env` с секретами в GitHub.
