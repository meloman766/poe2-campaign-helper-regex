# CampaignHelperRegex — PoE2

Один плагин для GameHelper: **бонусы актов 1–4** (что взято, что нет) и **кнопка regex** для поиска у вендора.

> Только акты 1–4. Интерлюдии и эндгейм не отслеживаются.

## Установка

Скопировать папку `CampaignHelperRegex` в:

```
<GameHelper>\Plugins\
```

Чтобы получилось `<GameHelper>\Plugins\CampaignHelperRegex\CampaignHelperRegex.dll`.
Всё. Настройки создадутся сами в `config\settings.json` внутри этой папки.

Удаление — удалить папку.

## Что в окне

```
Бонусы - Акт 2      3/4   всего 7/20          [regex]
─────────────────────────────────────────────────────
[x] +2 WSP
[ ] +1 слот чарма
...
```

- Галочки ставятся **сами** из `Client.txt` игры; вручную можно ставить и снимать, авто никогда ничего не снимает.
- В строке только бонус. Локация и босс — в тултипе при наведении, либо включаются галочками «локация» / «босс» / «в строке: бонус» в настройках плагина.
- Акт определяется по текущей зоне и переключается сам.
- «сброс акта» очищает отметки текущего акта.

## Кнопка regex

Кнопка в правом верхнем углу окна собирает строку поиска из настроек плагина (классы, редкости, модификаторы, spirit, резисты, скорость бега, уровни), затем сама жмёт Ctrl+F и печатает её в поле поиска вендора или стеша.

Генератор — порт вендорской страницы [poe2.re](https://github.com/veiset/poe2.re).

## Авто-отметка

Источник — лог игры `logs/Client.txt` (рядом с исполняемым файлом игры):

- `Generating level N area "G1_11"` — текущая зона;
- `<персонаж> has received +10% to [Resistances|Cold Resistance]` — выдача награды;
- голоса боссов и NPC для боссов без строки награды.

Подход взят из [Tazdraperm/Poe2AutoSplit](https://github.com/Tazdraperm/Poe2AutoSplit).

## Сборка (для разработки)

```
dotnet build Plugins\CampaignHelperRegex\CampaignHelperRegex.csproj -c Release
dotnet run --project Plugins\CampaignHelperRegex\tests\RegexChecks.csproj -c Release
```

Готовая папка для раздачи: `powershell -File pack.ps1` → `dist\CampaignHelperRegex\`.
