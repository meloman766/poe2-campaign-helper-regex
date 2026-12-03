# DATA_NOTES — сверка гайда с данными игры

Источник шагов: `Varashta_Pack/WALKTHROUGH.md`. Награды, уровни и пути мобов сверены с
`poe2wiki.net`, `poe2db.tw` и датамайном `MonsterCategories.tsv` из GameHelper (патч 4.5.4.3 / 0.5.4b).

Итог: из 52 шагов подтверждено почти всё, но в гайде есть **6 фактических ошибок** и несколько пробелов.
Плагин использует исправленные данные; ниже — что именно изменилось и почему.

## Ошибки гайда, исправленные в RouteData.cs

| Шаг | В гайде | На самом деле |
|---|---|---|
| 11 Ogham Village | The Executioner → *Uncut Skill Gem 13* | **Level 5 Uncut Skill Gem** (квест *The Trail of Corruption*). Уровень гема 13 — это зона 53, из зоны 13 он физически не падает |
| 39 Aggorat | Skeletal Cleric на *Uncut 13 из акта 1* | Uncut 13 даёт **акт 4** (квест *Dark Mists*, Journey's End). План «взять 13 в акте 1» построен на ошибке выше |
| 9 Freythorn | The King in the Mists → *только Uncut Spirit Gem 4* | Плюс **+30 Spirit** (Gembloom Skull) |
| 46 Solitary Confinement | The Prisoner → *30% Life Flask Recovery* | Убийство награды не даёт; выбор флакона — это **Goddess of Justice** в Abandoned Prison |
| 44 Journey's End | Captain Hartlin → +2 Weapon Set Points | Верно **для 0.4+** (*Dark Mists*, Mist-shrouded Tome). В **0.3** очки давал **The Blind Beast** (Bile-soaked Tome, Isle of Kin) — добавлен опциональной задачей на шаге 42 |
| 52 Heart of the Tribe | «Кампания закрыта → карты T1–T5 (53–60)» | После акта 4 идут **Interludes 54–64**, эндгейм только с **65+**. Штрафы резистов: 54–59 −40%, 60–64 −50%, 65+ −60% |

## Уточнения, не меняющие маршрут

- **Valley of the Titans (19)** — реликвии: Kabala Clan Relic + Sun Clan Relic; выбор на алтаре: 30% Charm Charges **или** 15% Mana Recovery from Flasks (гайд знал только первый).
- **Servi (28)** — выбор один из трёх: 25% Stun Threshold / 30% Elemental Ailment Threshold / 25% Mana Regeneration. В плагине остаётся 30% ailment threshold как рекомендация.
- **Xyclucian (30)** — «the Chimera», не «the Chimeral». Награда: Inscribed Ultimatum + Level 9 Uncut Skill Gem.
- **Zicoatl (33)** — Large Soul Core + Level 10 Uncut Skill Gem.
- **Trial 2 (31)** — боссы Hadi of the Flaming River + Rafiq of the Frozen Spring; очки суммарные (4 всего).
- **Rattlecage (17)** — босс этажа 1 Sekhemas.
- **Kingsmarch (41)** — Reforging Bench требует *Treasures of Utzaal* (акт 3), Salvage Bench — *Finding the Forge* (акт 1). Это опциональные квесты, без них верстаки недоступны.
- **Lachlann (7)** — награда Level 3 Uncut Skill Gem; про «uncut 7» в гайде источник не найден, поэтому в задаче стоит «сверь тултип».
- **Уровни подзон акта 2** — Valley 21–26, Grotto 22–27, Lost City 22–26, Buried Shrines 23–27; они растут по мере убийства боссов других веток, поэтому узкие диапазоны гайда (21–23 / 22–24) вводят в заблуждение.
- **Barya of Kelari / Barya of Ruzhan** — это пассивки ассенданси (Disciple of Varashta), а не награды триала. Награда триала — сами очки.

## Не подтверждено (оставлено как есть, помечено)

- Появление Contagion у вендора на 6-м уровне.
- Golden Tomb с высоким Uncut Spirit Gem в Lost City.
- Уровни сокетов джинна 40 / 65 / 90.
- Точный путь `Metadata/Monsters/Act2/ForsakenSon` для Azarian — в датамайне есть второй кандидат (`Metadata/Monsters/ForsakenSon/FrozenOneBoss`); если не совпадёт, сработает fuzzy-режим.

## Пути мобов, добавленные для автодетекта

```
Count Geonor      Metadata/Monsters/Baron/BaronBossHumanForm
                  Metadata/Monsters/Baron/BaronBossCorruptedWolfForm
The Devourer      Metadata/Monsters/MudBurrower/DevourerDuo/DevourerBossDuoHead
The Rust King     Metadata/Monsters/RustKing/TheRustKingBoss
The Crowbell      Metadata/Monsters/CrowBell/CrowBellBoss
The Executioner   Metadata/Monsters/GuillotineExecutioner/GuillotineExecutioner
Rathbreaker       Metadata/Monsters/HyenaMonster/RathbreakerBoss
Balbala           Metadata/Monsters/Balbala/Balbala
Ignagduk          Metadata/Monsters/IgnagdukBogWitch/IgnagdukBogWitch
Blackjaw          Metadata/Monsters/BlackJawSuperunique/BlackJaw
Queen of Filth    Metadata/Monsters/QueenOfFilth/QueenofFilfthBoss   (sic)
Doryani           Metadata/Monsters/DoryaniMechSuit/DoryaniMech
                  Metadata/Monsters/Doryani/DoryaniInThePast/DoryaniPast
The Prisoner      Metadata/Monsters/PrisonerBoss/PrisonerBoss
Yama the White    Metadata/Monsters/YamaBoss/YamaBoss
Great White One   Metadata/Monsters/GreatWhiteOne/GreatWhiteOne
Viper Napuatzi    Metadata/Monsters/VaalMonsters/ViperNapuatzi/ViperNapuatzi
Azarian           Metadata/Monsters/Act2/ForsakenSon
```

Для остальных боссов путей нет — они закрываются fuzzy-режимом (уникальный моб в зоне шага).

## Что реально есть в клиентском логе

Проверено на живом `Client.txt` (1.5 ГБ, Steam-версия):

| Что | Есть? | Как выглядит |
|---|---|---|
| Реплики боссов и NPC | **да** | `[INFO Client 11868] Count Geonor: The time is nigh! Our triumph is at hand!` |
| Фазовые имена боссов | **да** | `Geonor, the Putrid Wolf: I smell your blood...` |
| Смерть игрока | **да** | `]: <имя чара> has been slain.` |
| Смерть мобов/боссов | **нет** | таких строк в логе не бывает |
| Вход в зону | **нет** | `You have entered ...` в PoE2 не пишется |
| Имя зоны | частично | `[LOADING SCREEN] (Shoreline Hideout) Duration = ...` |

Отсюда схема плагина: **лог = «босс здесь»**, **память = «босс умер»**. Имена для сверки берутся не из
хардкода, а из имени босса в шаге маршрута (`SpeakerMatches`), поэтому новые боссы подхватываются
без таблиц.

Подтверждённые имена из реального лога, которые матчатся на шаги:

```
Beira of the Rotten Pack   -> шаг 2
The Bloated Miller         -> шаг 1
The Rust King              -> шаг 5
Lachlann the Lost          -> шаг 7
The King in the Mists      -> шаг 9
Count Geonor               -> шаг 13
Geonor, the Putrid Wolf    -> шаг 13
Balbala / Balbala, the Advisor -> шаг 16
Jamanra, the Abomination   -> шаг 25
Viper Napuatzi             -> шаг 38
```

Ложные срабатывания, которые ловятся проверками: `Gozen, Rebellious Rustlord` не матчится на
The Rust King, `Gulzal, the Living Furnace` — на Candlemass (сверка идёт по первому смысловому
слову имени, а не по любому общему слову).

## Полный проход по логу (1.46 ГБ, 6 057 981 строк)

Скан целиком, все сессии: **702 говорящих, 238 зон**.

Итог по боссам маршрута: **23 из 39 говорят в логе**, у остальных 16 реплик нет вообще.

| Говорят (23) | Молчат (16) |
|---|---|
| The Bloated Miller, Beira, The Rust King, Lachlann, The King in the Mists, The Executioner, Count Geonor, Balbala, Kabala, Azarian, Jamanra, Ignagduk, BlackJaw, Queen of Filth, Ketzuli, Viper Napuatzi, Doryani, Krutog, Captain Hartlin, The Prisoner, Yama, Benedictus, Tavakai | The Devourer, The Brambleghast, The Rotten Druid, The Crowbell, Candlemass, Rathbreaker, Zalmarath, Tor Gul, Rootdredge, Mighty Silverfist, Xyclucian, Zicoatl, The Blind Beast, Scourge of the Skies, Great White One, Torvian |

Для молчащих работает память: путь (`Metadata/Monsters/...`) там, где он известен, иначе fuzzy по уникальному мобу.

Что ещё даёт лог (проверено на этом же файле):

| Сигнал | Строка | Как используется |
|---|---|---|
| Зона + уровень зоны | `[DEBUG Client N] Generating level 15 area "G1_15" with seed 42` | запасной резолв зоны, если память ещё не готова; пишется в лог плагина |
| Уровень персонажа | `[INFO Client] : Имя (Ranger) is now level 12` | диагностика (напоминание вендора работает по `Player.Level`) |
| Смерть игрока | `[INFO Client] : Имя has been slain.` | диагностика |
| Чат/пати/гильдия/виспер | `#Global:`, `$Player:`, `&Guild:`, `@To X:` | отфильтровано, иначе 702 «говорящих» вместо ~200 |

Мусорные «говорящие», которые использует сам клиент в формате `Имя: значение` — `Tile hash`,
`Doodad hash`, `Enumerated adapter`, `Enumerated device for adapter`, `Successfully allocated passive
skill id`, `Precalc*` — тоже отфильтрованы.

Наблюдение, которое осталось неподтверждённым: в Mud Burrow единственный говорящий монстр —
`Riona, Winter's Cackle` (реплика «Invader!»). Это может быть как переименованный Devourer, так и
отдельный уникат зоны; в маршрут не вписан, босс ловится fuzzy-режимом.

## Преген зоны (третий канал детекта)

`Core.CurrentAreaLoadedFiles.PathNames` — список файлов, загруженных для текущей зоны (наполняется
`LoadedFiles` по событию `PreloadsUpdated`, там же, где его читает `PreloadAlert`). В нём есть
`Metadata/Monsters/...`, то есть босса видно **до спавна** и **даже если он молчит**.

Как ищется:

1. точное совпадение с путём из маршрута;
2. по слову из имени босса в имени файла (`Candlemass` → `Metadata/Monsters/Candlemass/CandlemassBoss`).

Найденный путь сохраняется в `config/learned_paths.json` и используется дальше как обычный путь
сущности — сканы зоны после этого не нужны вообще.

Ограничения, которые видны сразу:

- Queen of Filth в датамайне написана как `QueenofFilfthBoss` (опечатка самой игры) — по слову не
  находится, спасает явный путь в маршруте.
- Tor Gul: слова имени короче 4 символов (`tor`, `gul`), в пути их нет — остаётся fuzzy.
- Наличие `Metadata/Monsters/` в прелоадах зависит от сборки игры. Проверяется одной строкой в логе:
  `preloads: N files, M monster paths`. Если M = 0 — в лог уйдёт `preload sample: ...`, и тогда
  механизм выключается сам, а боссы ловятся логом и памятью.

## Как обновлять после патча

1. Перегенерировать `GameHelper/GameHelper/Data/WorldAreaNames.tsv` и `MonsterCategories.tsv` (см. комментарии в шапке файлов).
2. Сверить шаги в `RouteData.Build()` с новым гайдом.
3. Обновить этот файл — он единственный источник «почему в плагине не как в гайде».
