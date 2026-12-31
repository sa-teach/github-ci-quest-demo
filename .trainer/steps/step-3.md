# Step 3 – Writing Your Own Test

## Зачем это нужно в реальной разработке

Тесты защищают код от регрессий и дают уверенность при дальнейшем развитии. Писать собственные тесты развивает понимание API и способствует более надёжной архитектуре.

## Что нужно сделать

1. **Добавь метод** `GetTaskStatus(string title)` в `src/TaskTracker/TaskService.cs`, возвращающий:
   - `"Completed"` если title содержит слово `done` (без учёта регистра),
   - `"Pending"` иначе.
2. **Добавь два новых xUnit теста** в `tests/TaskTracker.Tests/TaskServiceTests.cs`:
   - Тест, где title содержит `done`.
   - Тест, где title ровно `done`.
3. **Коммит и PR** в `main` с телом `Refs #1`.

## Git‑подсказки
*No git commands – student edits the files directly.*

## Проверки бота
- Название ветки начинается с `feature/`.
- `dotnet test` проходит.
- Тело PR содержит `Refs #1`.

Если проверка не пройдёт, бот выдаст соответствующее предупреждение.