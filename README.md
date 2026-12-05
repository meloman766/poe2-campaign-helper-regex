# CampaignHelperRegex — PoE2

Один плагин для GameHelper: **бонусы актов 1–4** (что взято, что нет) и **кнопка regex** для поиска у вендора.

> Только акты 1–4. Интерлюдии и эндгейм не отслеживаются.

English version below, in a collapsible block (GitHub has no real tabs).

## Что нужно

Плагин не самостоятельный: он работает внутри оверлея [GameHelper](https://github.com/MordWraith/Gamehelper) — там же лежат остальные плагины и список включения.

## Скриншоты

![Окно](docs/screenshots/window.png)

![Настройки](docs/screenshots/settings.png)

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

## Уровень и прищепка

Над счётчиком смертей: `Уровень: 24 (-3)` — уровень персонажа и разница с уровнем локации. Скобка зелёная при -3 и выше, оранжевая при -4, красная при -5 и ниже.

В правом верхнем углу — маленькая прищепка. Она закрепляет окно: остаются активны только прищепка и кнопка `regex`, галочки и перетаскивание отключаются. Открепление — тем же кликом.

## Смерти

Счётчик в шапке окна, справа от «всего N/20». При старте плагин читает хвост `Client.txt` (последние 32 МБ), определяет персонажа по строкам `has been slain` / `has received` и восстанавливает счётчики смертей из истории. Дальше плюсует каждую новую смерть. Разбивка по персонажам хранится в настройках.

Кнопка **«Обновить смерти (/deaths)»** в настройках отправляет `/deaths` в чат и забирает ответ (`You have died N times.`) из лога. Автоматически чат не дёргается.

## Острова (акт 4)

В акте 4 справа от окна появляется вторая панель — список островов в порядке посещения:

```
Kedge Bay
Whakapanu Island
Abandoned Prison
Shrike Island
Eye of Hinekora
Isle of Kin
Arastas
Ngakanu
```

Галочка ставится сама, когда персонаж попадает на остров (по id зоны из `WorldAreaNames.tsv`: `G4_2_1`, `G4_3_1`, `G4_5_1`, `G4_7`, `G4_4_1`, `G4_1_1`, `G4_8a/8b`, `G4_11_1a/1b`). Вручную тоже можно ставить и снимать; авто ничего не снимает. В закреплённом режиме панель блокируется вместе с основным окном.

## Интерлюдии

При входе в интерлюдию (зоны `P*`) панель островов скрывается, а вместо списка бонусов выводится строка `(В 1.0 интерлюдии не будет)`. Заголовок окна меняется на «Бонусы - Интерлюдия».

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

<details>
<summary><b>English version</b></summary>

## Requirements

The plugin is not standalone: it runs inside the [GameHelper](https://github.com/MordWraith/Gamehelper) overlay, alongside the other plugins and the enable list.

## Screenshots

![Window](docs/screenshots/window.png)

![Settings](docs/screenshots/settings.png)

## Installation

Copy the `CampaignHelperRegex` folder into:

```
<GameHelper>\Plugins\
```

So that you end up with `<GameHelper>\Plugins\CampaignHelperRegex\CampaignHelperRegex.dll`.
That is all. Settings are created automatically in `config\settings.json` inside that folder.

To remove — delete the folder.

## What the window shows

```
Bonuses - Act 2      3/4   total 7/20          [regex]
───────────────────────────────────────────────────────
[x] +2 WSP
[ ] +1 charm slot
...
```

- Checkboxes are ticked **automatically** from the game's `Client.txt`; you can also toggle them by hand, and the automatic tracker never unticks anything.
- The row shows only the bonus. The zone and the boss are in a tooltip on hover, or can be enabled with the "zone" / "boss" / "bonus in row" checkboxes in the plugin settings.
- The act follows the current zone and switches by itself.
- "reset act" clears the marks of the current act.

## Level and pin

Above the death counter: `Level: 24 (-3)` — your character level and the difference with the area level. The bracket is green at -3 and above, orange at -4, red at -5 and below.

A small pin in the top right corner locks the window: only the pin and the `regex` button stay usable, checkboxes and dragging are disabled. Click it again to unlock.

## Deaths

The counter sits in the header, right of "total N/20". On start the plugin reads the tail of `Client.txt` (the last 32 MB), finds the character from `has been slain` / `has received` lines and rebuilds the death counters from history, then adds every new death. The per-character breakdown is stored in the settings.

The **"refresh deaths (/deaths)"** button in the settings sends `/deaths` to chat and picks the answer (`You have died N times.`) from the log. The chat is never touched automatically.

## Islands (Act 4)

In Act 4 a second panel appears to the right of the window — the island list in visit order:

```
Kedge Bay
Whakapanu Island
Abandoned Prison
Shrike Island
Eye of Hinekora
Isle of Kin
Arastas
Ngakanu
```

The checkbox is ticked automatically when the character reaches an island (by zone id from `WorldAreaNames.tsv`: `G4_2_1`, `G4_3_1`, `G4_5_1`, `G4_7`, `G4_4_1`, `G4_1_1`, `G4_8a/8b`, `G4_11_1a/1b`). Manual ticking and unticking work too; the automatic tracker never unticks. In pinned mode the panel is locked together with the main window.

## Interludes

When entering an interlude (`P*` zones) the island panel is hidden and the bonus list is replaced with `(no interludes in 1.0)`. The window title becomes "Bonuses - Interlude".

## Regex button

The button in the top right corner builds the search string from the plugin settings (classes, rarities, modifiers, spirit, resistances, movement speed, levels), then presses Ctrl+F itself and types it into the vendor or stash search field.

The generator is a port of the vendor page of [poe2.re](https://github.com/veiset/poe2.re).

## Auto ticking

Source is the game log `logs/Client.txt` (next to the game executable):

- `Generating level N area "G1_11"` — current zone;
- `<character> has received +10% to [Resistances|Cold Resistance]` — a reward was granted;
- boss and NPC voice lines for bosses that have no reward line.

The approach is taken from [Tazdraperm/Poe2AutoSplit](https://github.com/Tazdraperm/Poe2AutoSplit).

## Building (development)

```
dotnet build Plugins\CampaignHelperRegex\CampaignHelperRegex.csproj -c Release
dotnet run --project Plugins\CampaignHelperRegex\tests\RegexChecks.csproj -c Release
```

A ready-to-distribute folder: `powershell -File pack.ps1` → `dist\CampaignHelperRegex\`.

</details>
