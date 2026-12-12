# Team CRM — Frontend

React + TypeScript + Vite интерфейс для командного CRM-проекта.

## Страницы

- Dashboard показывает число студентов и групп, предметы, среднюю оценку и последние оценки. В демо-режиме оценки не подменяются выдуманными числами.
- Students: поиск, фильтр, карточка, добавление, изменение и удаление демонстрационных записей.
- Groups: список, поиск, число студентов и локальные демонстрационные CRUD-действия.
- Subjects: список и CRUD через существующий Backend API.
- Daily Grades: недельная таблица понедельник–суббота, оценки 0–5 и сохранение через API. Без Backend ячейки работают как несохраняемый UI-preview.
- Weekly Results: домашняя работа рассчитывается по шести оценкам; посещаемость, экзамен и бонусы пока остаются локальной демонстрацией, потому что соответствующих API нет.
- Login, настройки профиля, глобальный поиск и адаптивная навигация.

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

## Демо-режим и Backend

Если `VITE_API_BASE_URL` пустой, Login остаётся демонстрационным: любой корректный email и пароль длиной от 4 символов. Это не настоящая авторизация.

Для локального Backend скопируйте `.env.example` в `.env`. Значения по умолчанию направляют `/api` через Vite proxy на HTTPS адрес из `backend/CRM.Api/Properties/launchSettings.json`. После настройки вход проверяется через `POST /api/auth/login`; JWT хранится в `sessionStorage` текущей вкладки и не зашит в исходники.

Backend в текущем виде не предоставляет общий каталог групп для Admin, еженедельных результатов, посещаемости, экзаменов или бонусов. Интерфейс явно отмечает такие разделы как демонстрационные/ожидающие API.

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
│   ├── grades/
│   │   ├── DailyGradesPage.tsx
│   │   └── WeeklyResultsPage.tsx
│   ├── groups/
│   │   └── GroupsPage.tsx
│   ├── subjects/
│   │   └── SubjectsPage.tsx
│   └── students/
│       └── StudentsPage.tsx
├── lib/
│   ├── api.ts
│   ├── storage.ts
│   └── utils.ts
├── types/
│   └── index.ts
├── styles/
│   └── global.css
└── main.tsx
```

Демо-изменения студентов и групп сохраняются в `localStorage`. Не используйте этот локальный вход как защиту данных. Не добавляйте пароли, токены или `.env` с секретами в Git.
