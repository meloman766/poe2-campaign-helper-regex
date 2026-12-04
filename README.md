# VendorRegex — одна кнопка для вендорского regex (PoE2 / GameHelper)

В игре — маленькая кнопка `regex`. Клик: плагин собирает строку поиска по твоим настройкам, посылает **Ctrl+F** (игровой хоткей фокуса поиска) и печатает строку в поле. Всё остальное — в настройках плагина.

Генератор — порт вендорской страницы [poe2.re](https://github.com/veiset/poe2.re) (`src/pages/vendor/VendorResult.ts`).

## Почему токены такие короткие

Игра печатает в тултипе названия свойств, и подстрока перед значением ищется как обычный текст:

| Токен | Что находит |
|---|---|
| `y: r` | `Rarity: Rare` |
| `y: \+` | `Quality: +20%` |
| `s: sc` | `Class: Sceptre` |
| `m level: 83` | `Item Level: 83` |
| `s: level 12` | `Required Level: 12` |
| `ts: S` | `Sockets: S` |

Моды идут короткими обрубками (`spiri`, `d rari`, `\d.+m life`), несколько вариантов — через `|`, при AND-режиме — отдельными кавычками через пробел.

## Бонусы акта

Одно окно: список перманентных бонусов текущего акта и кнопка regex в правом верхнем углу. В строке только чекбокс и бонус; локация и босс/задание показываются в тултипе при наведении. Акт определяется по текущей локации (поле `Act` из игры, иначе по префиксу id зоны: `G1`–`G4`, `P*` — Interlude) и переключается сам при переходе в следующий акт. Прогресс сохраняется в настройках, есть кнопка «сброс акта».

Данные: 27 записей (акты 1–4 и Interlude) с poe2wiki «List of quest rewards», ревизия от 30.05.2026.

### Авто-отметка

Галочки ставятся сами, снять вручную нельзя (только «сброс акта»). Источник — `Client.txt` игры, подход как в [Tazdradup/Poe2AutoSplit](https://github.com/Tazdraperm/Poe2AutoSplit):

- `Generating level N area "G1_11"` — текущая зона (для акта и для различения одинаковых наград);
- `<персонаж> has received +10% to [Resistances|Cold Resistance]` и подобные строки — награда выдана;
- голоса боссов (`The King in the Mists: ...`, `Yama The White: ...`) — для боссов без строки награды;
- `You have received 2 Weapon Set Passive Skill Points.` — общая строка, поэтому сопоставляется по зоне.

Файл лога ищется рядом с исполняемым файлом игры (`logs/Client.txt`), при неудаче — по типовым путям Steam; можно задать путь вручную в настройках.

## Настройки (всё в конфиге, в игре)

- редкость: Rare / Magic / Normal, Quality, Sockets;
- классы: Sceptres, Foci, Helmets, Body, Gloves, Boots, Shields, Bucklers, Amulets, Rings, Belts, Quivers, Wands;
- моды: +all skills, +minion/melee/spell/fire/cold/lightning/physical/projectile skills, Spirit, rarity, max life/mana, attack/cast speed, physical/spell/elemental/fire/cold/lightning/chaos damage, Str/Dex/Int;
- резисты: fire/cold/lightning/chaos (все четыре сворачиваются в `resi`);
- скорость бега: 30/25/20/15/10 (три «нулевых» тира сворачиваются в `[321]0% i.+mov`, все пять — в `\d+% i.+mov`);
- диапазоны уровней предмета и персонажа (`m level:`, `s: level`, с корректной регулярочной записью диапазона);
- OR/AND, свой текст в хвост, показ результата и его длины прямо в настройках.

## Сборка и установка

```
dotnet build Plugins\VendorRegex\VendorRegex.csproj -c Release
dotnet run --project Plugins\VendorRegex\tests\RegexChecks.csproj -c Release   # проверки генератора
```

DLL попадает в `GameHelper\bin\Release\net10.0-windows\win-x64\Plugins\VendorRegex\`.
Для внешнего GameHelper: `install.ps1 -Target "<папка>"`.

## Файлы

```
config/settings.json         настройки (галочки, ползунки, позиция кнопки)
config/logs/vendorregex.log  диагностика: что собралось, ctrl+f, печать
```

## Лимит длины

Поиск в игре принимает **50 символов** на строку. Генератор это знает: термины идут по приоритету (редкость → классы → моды → spirit → MS → резисты → уровни), и всё, что не влезло, отбрасывается, а список отброшенного показывается в настройках красным. Без этого игра режет строку посреди группы `|` и не подсвечивает ничего.

## Ограничения

- Длина строки не ограничивается: в настройках она показывается, чтобы видеть, не разрослось ли.
- Печать идёт в активное поле поиска; Ctrl+F фокусит его в вендоре и в стеше.
- Числовые диапазоны поддерживаются до 99 (как в poe2.re).
