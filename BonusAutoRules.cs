// <copyright file="BonusAutoRules.cs" company="None">
// Copyright (c) None. All rights reserved.
// </copyright>

namespace VendorRegex
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    /// <summary>
    ///     Maps client-log lines to permanent bonus ids.
    ///     <para>
    ///     Two kinds of triggers, like Poe2AutoSplit uses:
    ///     area lines ("Generating level N area ...") to know where the player is, and
    ///     reward lines ("&lt;character&gt; has received ..." / "You have received 2 Weapon Set Passive
    ///     Skill Points.") plus the boss voice lines for the kills that have no reward line.
    ///     </para>
    ///     <para>
    ///     Reward lines that are shared by several bonuses are disambiguated by the current area id.
    ///     </para>
    /// </summary>
    public static class BonusAutoRules
    {
        private static readonly Regex AreaRegex =
            new("Generating level \\d+ area \"(?<id>[^\"]+)\"", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex CharacterRegex =
            new("\\] : (?<name>.+?) has received ", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private sealed record Rule(string Needle, string[] Areas, string BonusId);

        private static readonly string[] NoAreas = Array.Empty<string>();

        private static readonly List<Rule> Rules = new()
        {
            // ---- one-to-one reward lines ----
            new("has received +10% to [Resistances|Cold Resistance]", NoAreas, "a1_beira"),
            new("has received +10% to [Resistances|Fire Resistance]", NoAreas, "a3_blackjaw"),
            new("has received +10% to [Resistances|Lightning Resistance]", NoAreas, "a2_garukhan"),
            new("has received +20 to maximum Life", NoAreas, "a1_candlemass"),
            new("has received 5% increased maximum Life", NoAreas, "i_molten"),
            new("has received 5% increased maximum Mana", NoAreas, "a4_navali"),
            new("has received +40 to [Spirit|Spirit]", NoAreas, "i_lythara"),

            // Spirit +30 is granted by two different bosses: use the area.
            new("has received +30 to [Spirit|Spirit]", new[] { "G1_12" }, "a1_kingmists"),
            new("has received +30 to [Spirit|Spirit]", new[] { "G3_7" }, "a3_ignagduk"),

            // Valley of the Titans altar (+1 charm slot and one of the two charm bonuses).
            new("has received +1 [Charm] Slot", NoAreas, "a2_relics"),
            new("has received 30% increased [Charm] Charges gained", NoAreas, "a2_relics"),
            new("has received 30% increased [Charm] Effect Duration", NoAreas, "a2_relics"),

            // Venom Crypts vial, choose one of three.
            new("has received 25% increased Mana Regeneration Rate", NoAreas, "a3_servi"),
            new("has received 25% increased Stun Threshold", NoAreas, "a3_servi"),
            new("has received 30% increased Elemental Ailment Threshold", NoAreas, "a3_servi"),

            // Whakapanu Island shark fin.
            new("has received 30% increased Global [Armour]", NoAreas, "a4_shark"),
            new("has received 15% of [Armour] also applies", NoAreas, "a4_shark"),

            // Abandoned Prison, Goddess of Justice.
            new("has received 30% increased Life Recovery from [Flask", NoAreas, "a4_goddess"),
            new("has received 30% increased Mana Recovery from [Flask", NoAreas, "a4_goddess"),

            // Halls of the Dead tattoos: +5 to one attribute (three of them).
            new("has received +5 to [Dexterity|Dexterity]", new[] { "G4_4_2" }, "a4_tattoos"),
            new("has received +5 to [Intelligence|Intelligence]", new[] { "G4_4_2" }, "a4_tattoos"),
            new("has received +5 to [Strength|Strength]", new[] { "G4_4_2" }, "a4_tattoos"),

            // Kochai's Pillar in Qimah.
            new("has received +5 to [Dexterity|Dexterity]", new[] { "P2_6" }, "i_kochai"),
            new("has received +5 to [Intelligence|Intelligence]", new[] { "P2_6" }, "i_kochai"),
            new("has received +5 to [Strength|Strength]", new[] { "P2_6" }, "i_kochai"),
            new("has received +5% to all [ElementalDamage|Elemental] [Resistances]", NoAreas, "i_kochai"),
            new("has received 15% increased Global Defences", NoAreas, "i_kochai"),
            new("has received 12% increased Cooldown Recovery Rate", NoAreas, "i_kochai"),
            new("has received 20% increased Presence", NoAreas, "i_kochai"),
            new("has received 3% increased Movement Speed", NoAreas, "i_kochai"),

            // ---- "2 Weapon Set Passive Skill Points" is shared, so every rule needs its area ----
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G1_11" }, "a1_crowbell"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G1_13_1", "G1_town" }, "a1_una"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G2_4_1" }, "a2_kabala"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G2_8", "G2_town" }, "a2_letter"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G3_3" }, "a3_silverfist"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G3_16" }, "a3_heart"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G4_2_2" }, "a4_hartlin"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G4_4_2" }, "a4_yama"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "P1_5" }, "i_oswin"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "P2_1" }, "i_akthi"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "P3_4" }, "i_yeti"),
            new("You have received 2 Weapon Set Passive Skill Points", new[] { "G4_town" }, "i_kingsmarch"),

            // ---- bosses without a reward line: their death voice ----
            new("The King in the Mists:", NoAreas, "a1_kingmists"),
            new("Captain Hartlin: Do not", NoAreas, "a4_hartlin"),
            new("Yama The White:", NoAreas, "a4_yama"),
            new("Oswin, The Dread Warden:", NoAreas, "i_oswin"),
        };

        /// <summary>Parses an area id from a "Generating level ..." line.</summary>
        public static bool TryParseArea(string line, out string areaId)
        {
            areaId = string.Empty;
            if (string.IsNullOrEmpty(line) || !line.Contains("Generating level", StringComparison.Ordinal))
            {
                return false;
            }

            var match = AreaRegex.Match(line);
            if (!match.Success)
            {
                return false;
            }

            areaId = match.Groups["id"].Value;
            return areaId.Length > 0;
        }

        /// <summary>Parses the character name from a reward line.</summary>
        public static bool TryParseCharacter(string line, out string character)
        {
            character = string.Empty;
            if (string.IsNullOrEmpty(line) || !line.Contains(" has received ", StringComparison.Ordinal))
            {
                return false;
            }

            var match = CharacterRegex.Match(line);
            if (!match.Success)
            {
                return false;
            }

            character = match.Groups["name"].Value.Trim();
            return character.Length > 0;
        }

        /// <summary>Returns the bonus id for a log line, or null when nothing matches.</summary>
        public static string? Match(string line, string currentAreaId)
        {
            if (string.IsNullOrEmpty(line))
            {
                return null;
            }

            foreach (var rule in Rules)
            {
                if (!line.Contains(rule.Needle, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (rule.Areas.Length == 0 || MatchesArea(rule.Areas, currentAreaId))
                {
                    return rule.BonusId;
                }
            }

            return null;
        }

        private static bool MatchesArea(string[] areas, string currentAreaId)
        {
            if (string.IsNullOrEmpty(currentAreaId))
            {
                return false;
            }

            foreach (var area in areas)
            {
                if (string.Equals(area, currentAreaId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
