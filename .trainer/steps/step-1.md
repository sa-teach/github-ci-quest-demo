# Step 1 – GitHub Flow & First PR

## Зачем это нужно в реальной разработке

В профессиональных командах все изменения проходят через pull‑request. Это обеспечивает код‑ревью, автоматическое тестирование и управление версиями. GitHub Flow – минимальный, но полностью рабочий процесс, который позволяет быстро доставлять функциональность без разрыва непрерывной интеграции.

## Что нужно сделать

1. **Создай новую ветку** `feat/student-card`.
2. **Добавь файл** `students/<github_username>.md` в корень проекта с двумя строками:
   ```text
   Name: <Your full name>
   Date: <Date when you started this step>
   ```
3. **Открой pull‑request** из `feat/student-card` в `main` и в теле PR укажи `Refs #1` (Issue #1 остаётся открытым).

## Git‑подсказки
```bash
git checkout -b feat/student-card
# edit file
git add students/<github_username>.md
git commit -m "Add student card"
git push --set-upstream origin feat/student-card
gh pr create --title "feat: add student card" --body "Refs #1"
```

## Проверки бота
- Название ветки начинается с `feat/`.
- Файл `students/<github_username>.md` существует.
- Тело PR содержит `Refs #1`.

Если проверка не пройдёт, бот добавит комментарий с подробным объяснением.