# Step 2 – Fixing the Bug

## Зачем это нужно в реальной разработке

Баги в продакшене дорого обходятся – от простого падения до потери пользовательских данных. Писать корректный код и сразу проверять его – один из ключевых навыков QA и разработчиков.

## Что нужно сделать

1. **Создай ветку** `fix/validation-bug`.
2. **Отредактируй** `src/TaskTracker/TaskService.cs` и исправь два намеренных бага:
   - `CalculateDiscount` должен возвращать `price / 10`.
   - `ValidateTaskTitle` должен принимать названия длиной минимум 5 символов (≥ 5).
3. **Коммит и PR** в `main` с телом `Refs #1`.

## Git‑подсказки
```bash
git checkout -b fix/validation-bug
# edit TaskService.cs
git add src/TaskTracker/TaskService.cs
git commit -m "fix: correct discount calculation and title validation"
git push origin fix/validation-bug
gh pr create --body "Refs #1"
```

## Проверки бота
- Название ветки начинается с `fix/`.
- `dotnet test` проходит.
- Тело PR содержит `Refs #1`.

Если проверка не пройдёт, бот сообщит, что тесты не проходят или тело PR некорректно.