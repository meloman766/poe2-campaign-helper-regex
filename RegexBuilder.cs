// <copyright file="RegexBuilder.cs" company="None">
// Copyright (c) None. All rights reserved.
// </copyright>

namespace VendorRegex
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     Builds the vendor / stash search string from <see cref="VendorSettings"/>.
    ///     <para>
    ///     Port of the vendor generator from https://poe2.re (veiset/poe2.re, src/pages/vendor/VendorResult.ts).
    ///     The trick behind the short tokens is that the game shows property labels as text:
    ///     "Rarity: Rare" contains "y: r", "Class: Sceptre" contains "s: sc",
    ///     "Quality: +20%" contains "y: +", "Required Level: 12" contains "s: level".
    ///     </para>
    /// </summary>
    public static class RegexBuilder
    {
        /// <summary>Builds the search string.</summary>
        public static string Build(VendorSettings settings)
        {
            var terms = new List<string>();
            AddItemProperties(settings, terms);
            AddItemType(settings, terms);
            AddLevelRange(settings.ItemLevelMin, settings.ItemLevelMax, "m level: ", terms);
            AddLevelRange(settings.CharacterLevelMin, settings.CharacterLevelMax, "s: level ", terms);
            AddResistances(settings, terms);
            AddMovement(settings, terms);
            AddMods(settings, terms);
            AddClasses(settings, terms);

            terms.RemoveAll(string.IsNullOrWhiteSpace);

            var body = terms.Count == 0
                ? string.Empty
                : settings.OrMode
                    ? "\"" + string.Join("|", terms) + "\""
                    : string.Concat(terms.ConvertAll(t => "\"" + t + "\" ")).TrimEnd();

            var custom = settings.CustomText?.Trim() ?? string.Empty;
            return string.IsNullOrEmpty(custom) ? body : (body + " " + custom).Trim();
        }

        /// <summary>
        ///     Builds a Spirit threshold. "Spirit: N" is a property present on every sceptre, so the
        ///     bare token "spiri" highlights all of them; a value range keeps only real spirit rolls.
        /// </summary>
        private static string? BuildSpiritMin(int min)
        {
            if (min <= 0)
            {
                return null;
            }

            if (min < 100)
            {
                return "spirit: \\d{3}";
            }

            var hundreds = min / 100;
            var tens = (min % 100) / 10;

            if (hundreds >= 9)
            {
                return "spirit: 9\\d\\d";
            }

            if (tens == 0)
            {
                return hundreds == 1
                    ? "spirit: ([1-9]\\d\\d)"
                    : $"spirit: ([{hundreds}-9]\\d\\d)";
            }

            var firstHundred = hundreds == 1 ? "1" : hundreds.ToString(CultureInfo.InvariantCulture);
            var lower = tens;
            var firstPart = tens >= 9 ? $"{firstHundred}9\\d" : $"{firstHundred}[{lower}-9]\\d";
            var fromNext = hundreds + 1;
            return fromNext <= 9
                ? $"spirit: ({firstPart}|[{fromNext}-9]\\d\\d)"
                : $"spirit: ({firstPart})";
        }

        private static void AddItemProperties(VendorSettings s, List<string> terms)
        {
            if (s.Quality)
            {
                terms.Add("y: \\+");
            }

            if (s.Sockets)
            {
                terms.Add("ts: S");
            }
        }

        private static void AddItemType(VendorSettings s, List<string> terms)
        {
            var types = new List<string>();
            if (s.Rare)
            {
                types.Add("r");
            }

            if (s.Magic)
            {
                types.Add("m");
            }

            if (s.Normal)
            {
                types.Add("n");
            }

            if (types.Count == 0 || types.Count == 3)
            {
                return;
            }

            terms.Add(types.Count > 1 ? $"y: ({string.Join("|", types)})" : $"y: {types[0]}");
        }

        private static void AddResistances(VendorSettings s, List<string> terms)
        {
            var res = new List<string>();
            if (s.ResFire)
            {
                res.Add("fi");
            }

            if (s.ResCold)
            {
                res.Add("co");
            }

            if (s.ResLightning)
            {
                res.Add("li");
            }

            if (s.ResChaos)
            {
                res.Add("ch");
            }

            if (res.Count == 0)
            {
                return;
            }

            if (res.Count == 4)
            {
                terms.Add("resi");
                return;
            }

            terms.Add(res.Count > 1
                ? $"({string.Join("|", res)}).+res"
                : $"{res[0]}.+res");
        }

        private static void AddMovement(VendorSettings s, List<string> terms)
        {
            var zeros = new List<string>();
            var fives = new List<string>();

            if (s.Move30)
            {
                zeros.Add("30");
            }

            if (s.Move20)
            {
                zeros.Add("20");
            }

            if (s.Move10)
            {
                zeros.Add("10");
            }

            if (s.Move25)
            {
                fives.Add("25");
            }

            if (s.Move15)
            {
                fives.Add("15");
            }

            var total = zeros.Count + fives.Count;
            if (total == 0)
            {
                return;
            }

            if (total == 1)
            {
                var single = zeros.Count == 1 ? zeros[0] : fives[0];
                terms.Add($"{single}% i.+mov");
                return;
            }

            if (total == 5)
            {
                terms.Add("\\d+% i.+mov");
                return;
            }

            var zeroPart = zeros.Count > 1
                ? "[" + string.Concat(zeros.ConvertAll(z => z[0].ToString())) + "]0"
                : string.Join("|", zeros);
            var fivePart = fives.Count > 1
                ? "[" + string.Concat(fives.ConvertAll(f => f[0].ToString())) + "]5"
                : string.Join("|", fives);

            var parts = new List<string>();
            if (zeroPart.Length > 0)
            {
                parts.Add(zeroPart);
            }

            if (fivePart.Length > 0)
            {
                parts.Add(fivePart);
            }

            terms.Add($"({string.Join("|", parts)})% i.+mov");
        }

        private static void AddMods(VendorSettings s, List<string> terms)
        {
            var elemental = new List<string>();
            if (s.ColdDamage)
            {
                elemental.Add("co");
            }

            if (s.ChaosDamage)
            {
                elemental.Add("ch");
            }

            if (s.FireDamage)
            {
                elemental.Add("f");
            }

            if (s.LightningDamage)
            {
                elemental.Add("l");
            }

            var elementalPart = s.ElementalDamage ? "[cfl]" : string.Join("|", elemental);
            var elementalString = elementalPart.Contains('|') ? $"({elementalPart})" : elementalPart;

            var attributes = new List<string>();
            if (s.Strength)
            {
                attributes.Add("str");
            }

            if (s.Dexterity)
            {
                attributes.Add("d");
            }

            if (s.Intelligence)
            {
                attributes.Add("int");
            }

            if (s.PhysicalDamage)
            {
                terms.Add("ph.*da");
            }

            if (s.SpellDamage)
            {
                terms.Add("ell.*ge$");
            }

            if (elementalPart.Length > 0)
            {
                terms.Add($"\\d {elementalString}.+da");
            }

            if (s.SkillLevel)
            {
                terms.Add("^\\+.*ills$");
            }

            if (s.SkillLevelMinion)
            {
                terms.Add("^\\+.*ion skills$");
            }

            if (s.SkillLevelMelee)
            {
                terms.Add("^\\+.*ee skills$");
            }

            if (s.SkillLevelSpell)
            {
                terms.Add("^\\+.*all sp.*ls$");
            }

            if (s.SkillLevelFire)
            {
                terms.Add("^\\+.*re sp.*ls$");
            }

            if (s.SkillLevelCold)
            {
                terms.Add("^\\+.*ld sp.*ls$");
            }

            if (s.SkillLevelLightning)
            {
                terms.Add("^\\+.*ng sp.*ls$");
            }

            if (s.SkillLevelPhysical)
            {
                terms.Add("^\\+.*al sp.*ls$");
            }

            if (s.SkillLevelProjectile)
            {
                terms.Add("^\\+.*ile skills$");
            }

            if (BuildSpiritMin(s.SpiritMin) is { } spirit)
            {
                terms.Add(spirit);
            }

            if (s.Rarity)
            {
                terms.Add("d rari");
            }

            if (s.AttackSpeed)
            {
                terms.Add("ck spe");
            }

            if (s.CastSpeed)
            {
                terms.Add("st spe");
            }

            if (s.MaxLife)
            {
                terms.Add("\\d.+m life");
            }

            if (s.MaxMana)
            {
                terms.Add("\\d.+mana");
            }

            if (attributes.Count > 0)
            {
                terms.Add($"o (all a|{string.Join("|", attributes)})");
            }
        }

        private static void AddClasses(VendorSettings s, List<string> terms)
        {
            var classes = new List<string>();
            if (s.ClassAmulets)
            {
                classes.Add("am");
            }

            if (s.ClassRings)
            {
                classes.Add("ri");
            }

            if (s.ClassBelts)
            {
                classes.Add("be");
            }

            if (s.ClassWands)
            {
                classes.Add("wa");
            }

            if (s.ClassSceptres)
            {
                classes.Add("sc");
            }

            if (s.ClassQuivers)
            {
                classes.Add("qui");
            }

            if (s.ClassGloves)
            {
                classes.Add("gl");
            }

            if (s.ClassBoots)
            {
                classes.Add("boo");
            }

            if (s.ClassBodyArmours)
            {
                classes.Add("bod");
            }

            if (s.ClassHelmets)
            {
                classes.Add("he");
            }

            if (s.ClassFoci)
            {
                classes.Add("fo");
            }

            if (s.ClassShields)
            {
                classes.Add("sh");
            }

            if (s.ClassBucklers)
            {
                classes.Add("bu");
            }

            if (classes.Count == 0)
            {
                return;
            }

            terms.Add(classes.Count == 1 ? $"s: {classes[0]}" : $"s: ({string.Join("|", classes)})");
        }

        private static void AddLevelRange(int min, int max, string prefix, List<string> terms)
        {
            var range = BuildLevelRange(min, max, prefix);
            if (range != null)
            {
                terms.Add(range);
            }
        }

        private static string? BuildLevelRange(int min, int max, string prefix)
        {
            if (min == 0 && max == 0)
            {
                return null;
            }

            if (max > 0 && min > max)
            {
                return null;
            }

            var effectiveMax = max == 0 ? 99 : max;

            if (min == 0 && effectiveMax == 99)
            {
                return prefix + "(\\d{1,2})\\b";
            }

            if (min > 0 && min == effectiveMax)
            {
                return prefix + "(" + min.ToString(CultureInfo.InvariantCulture) + ")\\b";
            }

            var patterns = new List<string>();

            if (min <= 9)
            {
                var single = RangePattern(min, Math.Min(9, effectiveMax));
                if (single.Length > 0)
                {
                    patterns.Add(single);
                }
            }

            var tens = Math.Floor(Math.Min(Math.Max(min, 10), effectiveMax) / 10d);
            var maxTens = Math.Floor(effectiveMax / 10d);

            if (tens <= maxTens)
            {
                if (Math.Abs(tens - maxTens) < 0.001d)
                {
                    var minOnes = min > 9 ? min % 10 : 0;
                    var maxOnes = effectiveMax % 10;
                    patterns.Add($"{(int)tens}[{minOnes}-{maxOnes}]");
                }
                else
                {
                    if (min <= (tens * 10) + 9 && min > tens * 10)
                    {
                        patterns.Add($"{(int)tens}[{min % 10}-9]");
                    }
                    else if (min <= tens * 10)
                    {
                        patterns.Add($"{(int)tens}\\d");
                    }

                    if (maxTens > tens + 1)
                    {
                        var midFrom = (int)tens + 1;
                        var midTo = (int)maxTens - 1;
                        patterns.Add(midFrom == midTo ? $"{midFrom}\\d" : $"[{midFrom}-{midTo}]\\d");
                    }

                    if (effectiveMax % 10 > 0)
                    {
                        patterns.Add($"{(int)maxTens}[0-{effectiveMax % 10}]");
                    }
                    else
                    {
                        patterns.Add($"{(int)maxTens}0");
                    }
                }
            }

            return prefix + "(" + string.Join("|", patterns) + ")\\b";
        }

        private static string RangePattern(int start, int end)
        {
            if (start > end)
            {
                return string.Empty;
            }

            if (start == end)
            {
                return start.ToString(CultureInfo.InvariantCulture);
            }

            if (start == 0 && end == 9)
            {
                return "\\d";
            }

            return $"[{start}-{end}]";
        }
    }
}
