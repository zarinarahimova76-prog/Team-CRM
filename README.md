# Team CRM

CRM для учебного центра: студенты, группы, предметы и ежедневные оценки. Командный учебный проект.

## Возможности

- Роли: администратор, преподаватель, студент
- Вход по JWT, приглашения для регистрации студентов
- Студенты: список, добавление, изменение, удаление
- Предметы и ежедневные оценки от 0 до 5 с доступом по ролям
- Сводка: число студентов и групп
- Веб-интерфейс с демо-режимом, который работает без backend

## Технологии

**Backend:** .NET, ASP.NET Core Web API, Entity Framework Core, PostgreSQL, ASP.NET Core Identity, JWT

**Frontend:** React, TypeScript, Vite

## Структура

- `backend/CRM.Domain`: сущности и интерфейсы репозиториев
- `backend/CRM.Application`: сервисы и DTO
- `backend/CRM.Infrastructure`: EF Core, миграции, Identity, репозитории
- `backend/CRM.Api`: контроллеры
- `frontend`: веб-интерфейс

## Запуск интерфейса в демо-режиме

Нужен Node.js LTS.

```bash
cd frontend
npm install
npm run dev
```

Откройте http://localhost:5173. Для входа в демо-режиме подойдёт любой email и пароль от 4 символов.

Подробнее об интерфейсе: [frontend/README.md](frontend/README.md).
