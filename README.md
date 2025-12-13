# AntiPlagiarismSystem

Домашняя работа №3: **Синхронное межсервисное взаимодействие (Антиплагиат)**

---
## 0. Данные студента

- ФИО: Бабий Глеб Сергеевич
- Группа: БПИ248
- Телеграмм: @Govol

---

## 1. Описание проекта

Система реализована как микросервисное веб-приложение для загрузки контрольных работ студентов, анализа на плагиат и генерации отчетов.  

### Основные цели:
- Хранение файлов студентов.
- Анализ текста на признаки плагиата.
- Формирование отчетов и облака слов.
- Доступ преподавателей к аналитике через централизованный API Gateway.

---

## 2. Архитектура системы

Система состоит из трёх микросервисов:

1. **ApiGateway**
   - Центральный сервис-посредник.
   - Принимает запросы от клиентов и маршрутизирует их к микросервисам FileStoringService и FileAnalysisService.
   - Предоставляет API:
     - `/api/works` — загрузка, скачивание и получение списка работ.
     - `/api/works/{workId}/reports` — получение отчетов по антиплагиату.
     - `/api/works/{workId}/wordcloud` — получение облака слов.

2. **FileStoringService**
   - Сохраняет загруженные файлы студентов.
   - Асинхронно отправляет задачи на анализ в очередь (`AnalysisBackgroundQueue`).
   - Предоставляет API:
     - POST `/api/files` — загрузка файла.
     - GET `/api/files/{id}` — скачивание файла.
     - GET `/api/files` — список всех работ.

3. **FileAnalysisService**
   - Анализирует текст файлов на плагиат.
   - Создает отчеты (`AnalysisReport`) и сохраняет в базе данных.
   - Генерирует облако слов с помощью QuickChart.
   - Предоставляет API:
     - POST `/api/analysis/start` — запуск анализа.
     - GET `/api/analysis/{workId}` — получение отчетов.
     - GET `/api/wordcloud/{workId}` — получение облака слов.

---

## 3. Пользовательские сценарии

### 3.1 Загрузка работы студентом
1. Студент отправляет POST `/api/works` с формой:
   - `StudentName`
   - `AssignmentName`
   - `File`
2. ApiGateway перенаправляет запрос в FileStoringService.
3. FileStoringService:
   - Сохраняет файл.
   - Создает запись в базе.
   - Добавляет работу в очередь на анализ.
4. AnalysisWorker отправляет HTTP-запрос в FileAnalysisService `/api/analysis/start`.
5. FileAnalysisService анализирует файл и создает отчет.

### 3.2 Получение отчетов преподавателем
1. GET `/api/works/{workId}/reports`.
2. ApiGateway перенаправляет запрос в FileAnalysisService.
3. Возвращается список отчетов (`AnalysisReportDto`).

### 3.3 Получение облака слов
1. GET `/api/works/{workId}/wordcloud`.
2. ApiGateway перенаправляет запрос в FileAnalysisService.
3. FileAnalysisService генерирует облако слов через QuickChart и возвращает PNG.

### 3.4 Скачивание файла
1. GET `/api/works/{workId}`.
2. ApiGateway возвращает файл через FileStoringService.

---

## 4. Алгоритм антиплагиата

- Используются **шинглы (shingles)** из 3 слов.
- Текст работы сравнивается с текстами других студентов.
- Вычисляется **Jaccard Similarity**:

similarity = |A ∩ B| / |A ∪ B|


- Если совпадение ≥ 70%, работа помечается как плагиат.

---

## 5. Генерация облака слов

- QuickChart используется для генерации PNG облака слов.
- Формат JSON запроса:

```json
{
  "text": "...",
  "width": 800,
  "height": 600,
  "format": "png",
  "backgroundColor": "white",
  "fontScale": 15
}
```

## 6. Контейнеризация и запуск
Все микросервисы упакованы в Docker-контейнеры.

Для локального запуска используется docker-compose.yml:

bash
Копировать код
docker compose up
Сервисы разворачиваются в одной сети plagiarism-net.

Volumes:

uploads — для хранения файлов студентов.

db-data — для хранения баз данных SQLite.

Порты по умолчанию:

ApiGateway: 5000

FileStoringService: 5008

FileAnalysisService: 5009

## 7. Swagger / Postman
Каждый микросервис имеет документацию Swagger.

ApiGateway агрегирует функционал всех микросервисов:

Загрузка работы (POST /api/works)

Список всех работ (GET /api/works)

Скачать файл (GET /api/works/{id})

Получить отчёт по работе (GET /api/works/{workId}/reports)

Получить облако слов (GET /api/works/{workId}/wordcloud)

## 8. Чистая архитектура
Domain / Entities: модели данных (Work, AnalysisReport).

Application / Services / Interfaces: бизнес-логика (FileService, PlagiarismAnalysisService), контракты и DTO.

Infrastructure: работа с БД, файловыми хранилищами, очередями и HTTP-клиентами.

API / Controllers: обработка HTTP-запросов и маршрутизация.

## 9. Запуск системы
```bash
git clone <репозиторий>
cd AntiPlagiarismSystem
docker compose up
```
ApiGateway: http://localhost:5000/swagger

FileStoringService: http://localhost:5008/swagger

FileAnalysisService: http://localhost:5009/swagger
