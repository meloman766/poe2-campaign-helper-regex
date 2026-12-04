// <copyright file="VendorRegexCore.cs" company="None">
// Copyright (c) None. All rights reserved.
// </copyright>

namespace VendorRegex
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.IO;
    using System.Numerics;
    using GameHelper;
    using GameHelper.Plugin;
    using GameHelper.RemoteEnums;
    using ImGuiNET;
    using Newtonsoft.Json;

    /// <summary>
    ///     One button. Click it and the vendor search string built from the plugin settings is typed
    ///     into the game's search field (Ctrl+F focuses it). Everything else — classes, mods, movement
    ///     speed tiers, resistances, level ranges, AND/OR — lives in the plugin settings.
    /// </summary>
    public sealed class VendorRegexCore : PCore<VendorRegexSettings>
    {
        private static readonly Vector4 Green = new(0.55f, 0.95f, 0.55f, 1f);
        private static readonly Vector4 Yellow = new(1f, 0.82f, 0.29f, 1f);
        private static readonly Vector4 Red = new(1f, 0.42f, 0.38f, 1f);

        private const string PluginVersion = "2.5.0";

        private DiagnosticLog? log;

        private double pasteAt;
        private int pasteStage;
        private string pasteText = string.Empty;
        private string lastRegex = string.Empty;
        private List<string> dropped = new();
        private int frameCounter;
        private int lastAct = 1;
        private double bonusSaveAt;

        private string SettingsPath => Path.Join(this.DllDirectory, "config", "settings.json");

        /// <inheritdoc/>
        public override string GetDescription() => "Кнопка вендорского regex: моды и ползунки в настройках.";

        /// <inheritdoc/>
        public override void OnEnable(bool isGameOpened)
        {
            try
            {
                if (File.Exists(this.SettingsPath))
                {
                    var loaded = JsonConvert.DeserializeObject<VendorRegexSettings>(File.ReadAllText(this.SettingsPath));
                    if (loaded != null)
                    {
                        this.Settings = loaded;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VendorRegex] settings load failed: {ex.Message}");
                this.Settings = new VendorRegexSettings();
            }

            this.Settings.Vendor ??= new VendorSettings();
            this.log = new DiagnosticLog(this.DllDirectory) { Enabled = true };
            var built = RegexBuilder.BuildDetailed(this.Settings.Vendor);
            this.lastRegex = built.Regex;
            this.dropped = built.Dropped;
            this.log.Info($"enable v{PluginVersion}: regex='{this.lastRegex}' ({this.lastRegex.Length}/{RegexBuilder.LimitFor(this.Settings.Vendor ?? new VendorSettings())} chars, dropped={this.dropped.Count})");
        }

        /// <inheritdoc/>
        public override void OnDisable() => this.SaveSettings();

        /// <inheritdoc/>
        public override void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(this.SettingsPath) ?? string.Empty);
                File.WriteAllText(this.SettingsPath, JsonConvert.SerializeObject(this.Settings, Formatting.Indented));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VendorRegex] settings save failed: {ex.Message}");
            }
        }

        /// <inheritdoc/>
        public override void DrawUI()
        {
            if (Core.States.GameCurrentState is not (GameStateTypes.InGameState or GameStateTypes.EscapeState))
            {
                return;
            }

            this.TickPendingPaste();
            this.PlaceButtonOnce();
            this.DrawButton();
            this.DrawBonuses();
        }

        /// <inheritdoc/>
        public override void DrawSettings()
        {
            var v = this.Settings.Vendor ??= new VendorSettings();

            ImGui.TextDisabled("Строка поиска собирается из галочек ниже.");
            ImGui.Text($"Результат ({this.lastRegex.Length}/{RegexBuilder.LimitFor(this.Settings.Vendor ?? new VendorSettings())} симв.): ");
            ImGui.SameLine();
            ImGui.PushStyleColor(ImGuiCol.Text, this.lastRegex.Length == 0 ? Red : Green);
            ImGui.TextWrapped(this.lastRegex.Length == 0 ? "(пусто)" : this.lastRegex);
            ImGui.PopStyleColor();
            ImGui.SameLine();
            if (ImGui.SmallButton("Обновить##refresh"))
            {
                var refreshed = RegexBuilder.BuildDetailed(v);
                this.lastRegex = refreshed.Regex;
                this.dropped = refreshed.Dropped;
            }

            if (this.dropped.Count > 0)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, Red);
                ImGui.TextWrapped($"не влезло в {RegexBuilder.LimitFor(this.Settings.Vendor ?? new VendorSettings())}: {string.Join(", ", this.dropped)}");
                ImGui.PopStyleColor();
            }

            ImGui.Checkbox("Показывать кнопку в игре", ref this.Settings.ShowButton);
            ImGui.SameLine();
            ImGui.Checkbox("Показывать бонусы акта", ref this.Settings.ShowBonuses);
            ImGui.SameLine();
            ImGui.Checkbox("Вставлять автоматически (Ctrl+F)", ref this.Settings.AutoPaste);
            ImGui.SameLine();
            ImGui.Checkbox("OR вместо AND", ref v.OrMode);
            ImGui.SameLine();
            ImGui.SetNextItemWidth(120f);
            ImGui.DragInt("Лимит символов", ref v.MaxLength, 5f, RegexBuilder.LegacyMaxLength, RegexBuilder.DefaultMaxLength);

            ImGui.Separator();
            if (ImGui.CollapsingHeader("Качество редкость сокеты"))
            {
                ImGui.Checkbox("Rare", ref v.Rare);
                ImGui.SameLine();
                ImGui.Checkbox("Magic", ref v.Magic);
                ImGui.SameLine();
                ImGui.Checkbox("Normal", ref v.Normal);
                ImGui.Checkbox("Quality (y: +)", ref v.Quality);
                ImGui.SameLine();
                ImGui.Checkbox("Sockets (ts: S)", ref v.Sockets);
            }

            if (ImGui.CollapsingHeader("Классы предметов"))
            {
                ImGui.Checkbox("Sceptres", ref v.ClassSceptres);
                ImGui.SameLine();
                ImGui.Checkbox("Foci", ref v.ClassFoci);
                ImGui.SameLine();
                ImGui.Checkbox("Helmets", ref v.ClassHelmets);
                ImGui.SameLine();
                ImGui.Checkbox("Body", ref v.ClassBodyArmours);
                ImGui.Checkbox("Gloves", ref v.ClassGloves);
                ImGui.SameLine();
                ImGui.Checkbox("Boots", ref v.ClassBoots);
                ImGui.SameLine();
                ImGui.Checkbox("Shields", ref v.ClassShields);
                ImGui.SameLine();
                ImGui.Checkbox("Bucklers", ref v.ClassBucklers);
                ImGui.Checkbox("Amulets", ref v.ClassAmulets);
                ImGui.SameLine();
                ImGui.Checkbox("Rings", ref v.ClassRings);
                ImGui.SameLine();
                ImGui.Checkbox("Belts", ref v.ClassBelts);
                ImGui.SameLine();
                ImGui.Checkbox("Quivers", ref v.ClassQuivers);
                ImGui.Checkbox("Wands", ref v.ClassWands);
                ImGui.SameLine();
                ImGui.Checkbox("Daggers", ref v.ClassDaggers);
                ImGui.SameLine();
                ImGui.Checkbox("1H Maces", ref v.ClassOneHandMaces);
                ImGui.SameLine();
                ImGui.Checkbox("2H Maces", ref v.ClassTwoHandMaces);
                ImGui.Checkbox("Bows", ref v.ClassBows);
                ImGui.SameLine();
                ImGui.Checkbox("Staves", ref v.ClassStaves);
                ImGui.SameLine();
                ImGui.Checkbox("Quarterstaves", ref v.ClassQuarterstaves);
                ImGui.SameLine();
                ImGui.Checkbox("Spears", ref v.ClassSpears);
                ImGui.Checkbox("Crossbows", ref v.ClassCrossbows);
                ImGui.SameLine();
                ImGui.Checkbox("Talismans", ref v.ClassTalismans);
            }

            if (ImGui.CollapsingHeader("Моды"))
            {
                ImGui.Checkbox("+ ко всем скиллам", ref v.SkillLevel);
                ImGui.Checkbox("+ minion skills", ref v.SkillLevelMinion);
                ImGui.SameLine();
                ImGui.Checkbox("+ spell skills", ref v.SkillLevelSpell);
                ImGui.Checkbox("+ melee skills", ref v.SkillLevelMelee);
                ImGui.SameLine();
                ImGui.Checkbox("+ projectile skills", ref v.SkillLevelProjectile);
                ImGui.Checkbox("+ fire spell", ref v.SkillLevelFire);
                ImGui.SameLine();
                ImGui.Checkbox("+ cold spell", ref v.SkillLevelCold);
                ImGui.SameLine();
                ImGui.Checkbox("+ lightning spell", ref v.SkillLevelLightning);
                ImGui.SameLine();
                ImGui.Checkbox("+ physical spell", ref v.SkillLevelPhysical);

                ImGui.Separator();
                ImGui.Checkbox("Spirit (любой, spiri)", ref v.SpiritAny);
                ImGui.SameLine();
                ImGui.DragInt("Spirit min (0 = выкл)", ref v.SpiritMin, 10f, 0, 500);
                ImGui.Checkbox("Item rarity", ref v.Rarity);
                ImGui.SameLine();
                ImGui.Checkbox("Max life", ref v.MaxLife);
                ImGui.SameLine();
                ImGui.Checkbox("Max mana", ref v.MaxMana);
                ImGui.Checkbox("Attack speed", ref v.AttackSpeed);
                ImGui.SameLine();
                ImGui.Checkbox("Cast speed", ref v.CastSpeed);

                ImGui.Separator();
                ImGui.Checkbox("Physical damage", ref v.PhysicalDamage);
                ImGui.SameLine();
                ImGui.Checkbox("Spell damage", ref v.SpellDamage);
                ImGui.Checkbox("Elemental damage (any)", ref v.ElementalDamage);
                ImGui.SameLine();
                ImGui.Checkbox("Fire dmg", ref v.FireDamage);
                ImGui.SameLine();
                ImGui.Checkbox("Cold dmg", ref v.ColdDamage);
                ImGui.SameLine();
                ImGui.Checkbox("Lightning dmg", ref v.LightningDamage);
                ImGui.SameLine();
                ImGui.Checkbox("Chaos dmg", ref v.ChaosDamage);

                ImGui.Separator();
                ImGui.Checkbox("Сила", ref v.Strength);
                ImGui.SameLine();
                ImGui.Checkbox("Ловкость", ref v.Dexterity);
                ImGui.SameLine();
                ImGui.Checkbox("Интеллект", ref v.Intelligence);
            }

            if (ImGui.CollapsingHeader("Резисты и скорость бега"))
            {
                ImGui.Checkbox("Fire res", ref v.ResFire);
                ImGui.SameLine();
                ImGui.Checkbox("Cold res", ref v.ResCold);
                ImGui.SameLine();
                ImGui.Checkbox("Lightning res", ref v.ResLightning);
                ImGui.SameLine();
                ImGui.Checkbox("Chaos res", ref v.ResChaos);

                ImGui.Separator();
                ImGui.Checkbox("MS 30", ref v.Move30);
                ImGui.SameLine();
                ImGui.Checkbox("MS 25", ref v.Move25);
                ImGui.SameLine();
                ImGui.Checkbox("MS 20", ref v.Move20);
                ImGui.SameLine();
                ImGui.Checkbox("MS 15", ref v.Move15);
                ImGui.SameLine();
                ImGui.Checkbox("MS 10", ref v.Move10);
            }

            if (ImGui.CollapsingHeader("Уровни"))
            {
                ImGui.DragInt("Item level min", ref v.ItemLevelMin, 1f, 0, 99);
                ImGui.SameLine();
                ImGui.DragInt("max", ref v.ItemLevelMax, 1f, 0, 99);
                ImGui.DragInt("Required level min", ref v.CharacterLevelMin, 1f, 0, 99);
                ImGui.SameLine();
                ImGui.DragInt("max##clvl", ref v.CharacterLevelMax, 1f, 0, 99);
            }

            if (ImGui.CollapsingHeader("Прочее"))
            {
                ImGui.InputText("Свой текст", ref v.CustomText, 120);
                ImGui.SliderFloat("Масштаб кнопки", ref this.Settings.ButtonScale, 0.8f, 2f, "%.2f");
                if (ImGui.Button("Открыть лог"))
                {
                    try
                    {
                        var file = this.log?.CurrentFile;
                        if (!string.IsNullOrEmpty(file) && File.Exists(file))
                        {
                            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{file}\"") { UseShellExecute = true });
                        }
                    }
                    catch
                    {
                        // ignore
                    }
                }
            }

            if (ImGui.Button("Собрать regex"))
            {
                var rebuilt = RegexBuilder.BuildDetailed(v);
                this.lastRegex = rebuilt.Regex;
                this.dropped = rebuilt.Dropped;
                this.SaveSettings();
            }
        }

        private void DrawButton()
        {
            if (!this.Settings.ShowButton)
            {
                return;
            }

            ImGui.SetNextWindowPos(this.Settings.ButtonPosition, ImGuiCond.Always);
            ImGui.SetNextWindowBgAlpha(this.Settings.ButtonAlpha);
            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(6f, 4f));

            var flags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.AlwaysAutoResize |
                        ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoFocusOnAppearing;

            if (!ImGui.Begin("###vendorregex_button", flags))
            {
                ImGui.End();
                ImGui.PopStyleVar();
                return;
            }

            var scale = Math.Clamp(this.Settings.ButtonScale, 0.8f, 2f);
            ImGui.SetWindowFontScale(scale);

            this.frameCounter++;
            if (this.frameCounter % 300 == 1)
            {
                var pos = ImGui.GetWindowPos();
                var size = ImGui.GetWindowSize();
                var display = ImGui.GetIO().DisplaySize;
                this.log?.Info($"button draw: pos=({pos.X:F0},{pos.Y:F0}) size=({size.X:F0}x{size.Y:F0}) " +
                               $"display=({display.X:F0}x{display.Y:F0}) show={this.Settings.ShowButton}");
            }

            // Drag grip: a few dots on the left. It is an InvisibleButton, so it can be grabbed
            // without looking like a second button.
            var gripHeight = ImGui.GetFrameHeight();
            var gripSize = new Vector2(14f * scale, gripHeight);
            ImGui.InvisibleButton("##drag", gripSize);
            var gripMin = ImGui.GetItemRectMin();
            var gripMax = ImGui.GetItemRectMax();
            var gripCenterX = (gripMin.X + gripMax.X) * 0.5f;
            var drawList = ImGui.GetWindowDrawList();
            var gripColor = ImGui.GetColorU32(new Vector4(0.75f, 0.75f, 0.80f, 0.9f));
            for (var dot = 0; dot < 3; dot++)
            {
                var dotY = gripMin.Y + (gripHeight * (dot + 1) / 4f);
                drawList.AddCircleFilled(new Vector2(gripCenterX, dotY), 1.6f * scale, gripColor);
            }

            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("потяни, чтобы перетащить");
            }

            if (ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left))
            {
                this.Settings.ButtonPosition += ImGui.GetIO().MouseDelta;
            }

            ImGui.SameLine();

            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.16f, 0.20f, 0.30f, 1f));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.24f, 0.30f, 0.44f, 1f));
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.30f, 0.38f, 0.55f, 1f));
            ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.95f, 0.92f, 0.75f, 1f));

            if (ImGui.Button("  regex  "))
            {
                var built = RegexBuilder.BuildDetailed(this.Settings.Vendor ?? new VendorSettings());
                var regex = built.Regex;
                this.lastRegex = regex;
                this.dropped = built.Dropped;
                ImGui.SetClipboardText(regex);
                this.pasteText = regex;
                this.pasteStage = 1;
                this.pasteAt = Now() + 0.10d;
                this.log?.Info($"button: regex='{regex}' ({regex.Length} chars)");
            }

            ImGui.PopStyleColor(4);

            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip(this.lastRegex.Length > 0 ? this.lastRegex : "пусто: проверь настройки");
            }

            // Background drag too, as long as no item is being clicked.
            if (ImGui.IsWindowHovered() && !ImGui.IsAnyItemHovered() &&
                ImGui.IsMouseDragging(ImGuiMouseButton.Left) && !ImGui.IsAnyItemActive())
            {
                this.Settings.ButtonPosition += ImGui.GetIO().MouseDelta;
            }

            ImGui.SetWindowFontScale(1f);
            ImGui.End();
            ImGui.PopStyleVar();
        }

        private void TickPendingPaste()
        {
            if (this.pasteAt <= 0d || string.IsNullOrEmpty(this.pasteText))
            {
                return;
            }

            var now = Now();
            if (now < this.pasteAt)
            {
                return;
            }

            if (!this.Settings.AutoPaste)
            {
                this.pasteAt = 0d;
                this.pasteText = string.Empty;
                this.log?.Info("auto paste disabled, regex stays in clipboard");
                return;
            }

            if (this.pasteStage == 1)
            {
                var focused = KeyboardInput.FocusWindow(KeyboardInput.MainWindowOf(Core.Process.Pid));
                var searched = KeyboardInput.SendCtrlF();
                this.log?.Info($"ctrl+f: focused={focused} sent={searched} foreground={KeyboardInput.DescribeForeground()}");
                this.pasteStage = 2;
                this.pasteAt = now + 0.30d;
                return;
            }

            var text = this.pasteText;
            var typed = KeyboardInput.TypeText(text);
            this.log?.Info($"paste: typed={typed} chars={text.Length} foreground={KeyboardInput.DescribeForeground()}");
            this.pasteAt = 0d;
            this.pasteText = string.Empty;
            this.pasteStage = 0;
        }

        private void PlaceButtonOnce()
        {
            var display = ImGui.GetIO().DisplaySize;
            if (display.X < 200f || display.Y < 200f)
            {
                return;
            }

            // Placement schema 2: left edge, vertically centred, away from the game's bottom UI.
            if (this.Settings.PlacementVersion >= 2)
            {
                return;
            }

            this.Settings.ButtonPosition = new Vector2(display.X * 0.015f, display.Y * 0.45f);
            this.Settings.PlacementVersion = 2;
            this.Settings.PositionsInitialized = true;
            this.log?.Info($"button placed at ({this.Settings.ButtonPosition.X:F0},{this.Settings.ButtonPosition.Y:F0}) display=({display.X:F0}x{display.Y:F0})");
        }

        /// <summary>
        ///     Act bonus checklist. The act follows the current area automatically; the list shows the
        ///     bonus, its zone and the boss/task that grants it.
        /// </summary>
        private void DrawBonuses()
        {
            if (!this.Settings.ShowBonuses)
            {
                return;
            }

            var act = this.DetectAct();
            var entries = BonusTable.ForAct(act);
            if (entries.Count == 0)
            {
                return;
            }

            var done = this.Settings.DoneBonuses ??= new List<string>();

            if (!this.Settings.BonusPlaced)
            {
                var display = ImGui.GetIO().DisplaySize;
                if (display.X > 200f && display.Y > 200f)
                {
                    this.Settings.BonusPosition = new Vector2(display.X * 0.015f, display.Y * 0.45f + 60f);
                    this.Settings.BonusPlaced = true;
                }
            }

            ImGui.SetNextWindowPos(this.Settings.BonusPosition, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowSizeConstraints(new Vector2(470f, 0f), new Vector2(1100f, 1400f));
            ImGui.SetNextWindowBgAlpha(0.92f);

            var flags = ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse;

            if (!ImGui.Begin($"Бонусы · {BonusTable.ActName(act)}###vendorregex_bonuses", flags))
            {
                ImGui.End();
                return;
            }

            var doneInAct = entries.Count(e => done.Contains(e.Id));
            var totalDone = BonusTable.All.Count(e => done.Contains(e.Id));

            ImGui.TextColored(new Vector4(0.95f, 0.92f, 0.75f, 1f), $"{BonusTable.ActName(act)}: {doneInAct}/{entries.Count}");
            ImGui.SameLine();
            ImGui.TextDisabled($"всего {totalDone}/{BonusTable.All.Count}");

            if (ImGui.SmallButton("сброс акта"))
            {
                done.RemoveAll(id => entries.Any(e => e.Id == id));
                this.Settings.DoneBonuses = done;
                this.bonusSaveAt = Now() + 0.5d;
            }

            ImGui.Separator();

            foreach (var entry in entries)
            {
                var isDone = done.Contains(entry.Id);
                if (ImGui.Checkbox($"##{entry.Id}", ref isDone))
                {
                    if (isDone)
                    {
                        if (!done.Contains(entry.Id))
                        {
                            done.Add(entry.Id);
                        }
                    }
                    else
                    {
                        done.Remove(entry.Id);
                    }

                    this.Settings.DoneBonuses = done;
                    this.bonusSaveAt = Now() + 0.5d;
                    this.log?.Info($"bonus {entry.Id} -> {(isDone ? "done" : "open")}");
                }

                ImGui.SameLine();

                ImGui.PushStyleColor(ImGuiCol.Text, isDone
                    ? new Vector4(0.55f, 0.55f, 0.60f, 1f)
                    : new Vector4(0.92f, 0.92f, 0.92f, 1f));
                ImGui.TextUnformatted(entry.Bonus);
                ImGui.PopStyleColor();

                ImGui.SameLine();
                ImGui.TextDisabled($"— {entry.Zone} · {entry.Source}");
            }

            ImGui.Separator();
            ImGui.TextDisabled("галочки сохраняются; акт берётся из текущей локации");

            ImGui.End();

            if (this.bonusSaveAt > 0d && Now() >= this.bonusSaveAt)
            {
                this.bonusSaveAt = 0d;
                this.SaveSettings();
            }
        }

        /// <summary>Detects the act from the current area, keeping the last known value on failure.</summary>
        private int DetectAct()
        {
            try
            {
                var details = Core.States.InGameStateObject.CurrentWorldInstance.AreaDetails;
                if (details == null)
                {
                    return this.lastAct;
                }

                var id = details.Id ?? string.Empty;
                var act = details.Act;
                int detected = 0;

                if (act is >= 1 and <= 4)
                {
                    detected = act;
                }
                else if (id.StartsWith("G1", StringComparison.Ordinal))
                {
                    detected = 1;
                }
                else if (id.StartsWith("G2", StringComparison.Ordinal))
                {
                    detected = 2;
                }
                else if (id.StartsWith("G3", StringComparison.Ordinal))
                {
                    detected = 3;
                }
                else if (id.StartsWith("G4", StringComparison.Ordinal))
                {
                    detected = 4;
                }
                else if (id.StartsWith("P", StringComparison.Ordinal))
                {
                    detected = BonusTable.InterludeAct;
                }

                if (detected != 0 && detected != this.lastAct)
                {
                    this.lastAct = detected;
                    this.log?.Info($"act -> {BonusTable.ActName(detected)} (area '{id}' name='{details.Name}')");
                }
            }
            catch
            {
                // area info can be mid-transition; keep the previous act
            }

            return this.lastAct;
        }

        private static double Now() => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
    }
}
