// <copyright file="BonusTable.cs" company="None">
// Copyright (c) None. All rights reserved.
// </copyright>

namespace VendorRegex
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>One permanent campaign bonus: what it gives, where it is and who drops/gives it.</summary>
    public sealed class BonusEntry
    {
        /// <summary>Gets or sets the stable id used for the saved progress.</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Gets or sets the act number (5 = Interludes).</summary>
        public int Act { get; set; }

        /// <summary>Gets or sets the zone where the bonus is found.</summary>
        public string Zone { get; set; } = string.Empty;

        /// <summary>Gets or sets the boss or the task that grants the bonus.</summary>
        public string Source { get; set; } = string.Empty;

        /// <summary>Gets or sets the bonus itself.</summary>
        public string Bonus { get; set; } = string.Empty;
    }

    /// <summary>
    ///     Permanent campaign bonuses, taken from poe2wiki's "List of quest rewards"
    ///     (revision of 30 May 2026): Acts 1-4 plus the Interludes.
    /// </summary>
    public static class BonusTable
    {
        /// <summary>Act number used for the interlude chain.</summary>
        public const int InterludeAct = 5;

        /// <summary>Gets all bonuses.</summary>
        public static IReadOnlyList<BonusEntry> All { get; } = new List<BonusEntry>
        {
            // ---- Act 1 ----
            new() { Id = "a1_beira", Act = 1, Zone = "Clearfell", Source = "Beira of the Rotten Pack", Bonus = "+10% холод" },
            new() { Id = "a1_crowbell", Act = 1, Zone = "Hunting Grounds", Source = "The Crowbell", Bonus = "+2 WSP" },
            new() { Id = "a1_kingmists", Act = 1, Zone = "Freythorn", Source = "The King in the Mists", Bonus = "+30 Spirit" },
            new() { Id = "a1_una", Act = 1, Zone = "Ogham Farmlands", Source = "Una's Lute → Una", Bonus = "+2 WSP" },
            new() { Id = "a1_candlemass", Act = 1, Zone = "Ogham Manor", Source = "Candlemass, the Living Rite", Bonus = "+20 жизни" },

            // ---- Act 2 ----
            new() { Id = "a2_kabala", Act = 2, Zone = "Keth", Source = "Kabala, Constrictor Queen", Bonus = "+2 WSP" },
            new() { Id = "a2_relics", Act = 2, Zone = "Valley of the Titans", Source = "алтарь реликвий (Kabala + Sun)", Bonus = "+1 слот чарма + выбор" },
            new() { Id = "a2_letter", Act = 2, Zone = "Deshar", Source = "Final Letter → Shambrin", Bonus = "+2 WSP" },
            new() { Id = "a2_garukhan", Act = 2, Zone = "The Spires of Deshar", Source = "Sisters of Garukhan (монумент)", Bonus = "+10% молния" },

            // ---- Act 3 ----
            new() { Id = "a3_silverfist", Act = 3, Zone = "Jungle Ruins", Source = "Mighty Silverfist", Bonus = "+2 WSP" },
            new() { Id = "a3_ignagduk", Act = 3, Zone = "The Azak Bog", Source = "Ignagduk, the Bog Witch", Bonus = "+30 Spirit" },
            new() { Id = "a3_servi", Act = 3, Zone = "The Venom Crypts", Source = "Corpse-snake Venom → Servi", Bonus = "выбор 1 из 3" },
            new() { Id = "a3_blackjaw", Act = 3, Zone = "Jiquani's Machinarium", Source = "Blackjaw, the Remnant", Bonus = "+10% огонь" },
            new() { Id = "a3_heart", Act = 3, Zone = "Aggorat", Source = "Sacrificial Heart (алтарь)", Bonus = "+2 WSP" },

            // ---- Act 4 ----
            new() { Id = "a4_hartlin", Act = 4, Zone = "Journey's End", Source = "Captain Hartlin → Freya", Bonus = "+2 WSP" },
            new() { Id = "a4_shark", Act = 4, Zone = "Whakapanu Island", Source = "Great White One + Shark Fin → Kaimana", Bonus = "защита (выбор)" },
            new() { Id = "a4_navali", Act = 4, Zone = "Eye of Hinekora", Source = "Navali's Rest", Bonus = "+5% маны" },
            new() { Id = "a4_tattoos", Act = 4, Zone = "Halls of the Dead", Source = "Ancestral Tattoos", Bonus = "3 выбора: res/attr" },
            new() { Id = "a4_yama", Act = 4, Zone = "Halls of the Dead", Source = "Yama the White", Bonus = "+2 WSP" },
            new() { Id = "a4_goddess", Act = 4, Zone = "Abandoned Prison", Source = "Goddess of Justice", Bonus = "фласки (выбор)" },

            // ---- Interludes ----
            new() { Id = "i_oswin", Act = InterludeAct, Zone = "Wolvenhold", Source = "Oswin, The Dread Warden", Bonus = "+2 WSP" },
            new() { Id = "i_molten", Act = InterludeAct, Zone = "The Khari Crossing", Source = "Molten Shrine", Bonus = "+5% жизни" },
            new() { Id = "i_akthi", Act = InterludeAct, Zone = "The Khari Crossing", Source = "Akthi + Anundr, the Sandworm", Bonus = "+2 WSP" },
            new() { Id = "i_kochai", Act = InterludeAct, Zone = "Qimah", Source = "Kochai's Pillar", Bonus = "выбор 1 из 7" },
            new() { Id = "i_lythara", Act = InterludeAct, Zone = "Kriar Village", Source = "Lythara, The Wayward Spear", Bonus = "+40 Spirit" },
            new() { Id = "i_yeti", Act = InterludeAct, Zone = "Howling Caves", Source = "The Abominable Yeti", Bonus = "+2 WSP" },
            new() { Id = "i_kingsmarch", Act = InterludeAct, Zone = "Kingsmarch", Source = "все Interludes пройдены", Bonus = "+2 WSP" },
        };

        /// <summary>Gets the entries of one act.</summary>
        public static IReadOnlyList<BonusEntry> ForAct(int act) =>
            All.Where(e => e.Act == act).ToList();

        /// <summary>Gets the act label used in the window.</summary>
        public static string ActName(int act) => act == InterludeAct ? "Interlude" : $"Акт {act}";

        /// <summary>Gets the act numbers that have bonuses, in order.</summary>
        public static IReadOnlyList<int> Acts { get; } = All.Select(e => e.Act).Distinct().OrderBy(a => a).ToList();
    }
}
