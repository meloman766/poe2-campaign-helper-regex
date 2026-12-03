// Offline checks for the vendor regex builder (port of poe2.re's generator).
namespace RegexChecks
{
    using System;
    using VendorRegex;

    internal static class Program
    {
        private static int failures;

        private static void Check(bool condition, string message)
        {
            if (condition)
            {
                return;
            }

            failures++;
            Console.WriteLine($"FAIL  {message}");
        }

        private static void Expect(string expected, VendorSettings settings, string label)
        {
            var actual = RegexBuilder.Build(settings);
            Console.WriteLine($"  {label,-30} -> {actual}");
            Check(actual == expected, $"{label}: expected '{expected}', got '{actual}'");
        }

        private static int Main()
        {
            Console.WriteLine($"vendor regex builder (limit {RegexBuilder.MaxLength} chars):");

            Expect("\"s: (am|sc|boo|he)\"", new VendorSettings(), "classes only");
            Expect("\"s: (am|sc|boo|he)\" x", new VendorSettings { CustomText = "x" }, "custom text");
            Expect("\"s: (am|sc|boo|he)\"", new VendorSettings { OrMode = false }, "AND with one term");

            // Spirit is a property on every sceptre: the old "spiri" token lit up all of them.
            Expect("\"s: (am|sc|boo|he)\"", new VendorSettings { SpiritMin = 0 }, "spirit off");
            Expect("\"s: (am|sc|boo|he)|spirit: ([1-9]\\d\\d)\"", new VendorSettings { SpiritMin = 100 }, "spirit >= 100");
            Expect("\"s: (am|sc|boo|he)|spirit: ([2-9]\\d\\d)\"", new VendorSettings { SpiritMin = 200 }, "spirit >= 200");

            Expect("\"s: (am|sc|boo|he)|([321]0)% i.+mov\"",
                new VendorSettings { Move30 = true, Move20 = true, Move10 = true }, "ms 30/20/10");
            Expect("\"s: (am|sc|boo|he)|\\d+% i.+mov\"",
                new VendorSettings { Move30 = true, Move25 = true, Move20 = true, Move15 = true, Move10 = true },
                "ms all tiers");

            Expect("\"s: (am|sc|boo|he)|resi\"",
                new VendorSettings { ResFire = true, ResCold = true, ResLightning = true, ResChaos = true }, "all res");
            Expect("\"s: (am|sc|boo|he)|(fi|co).+res\"",
                new VendorSettings { ResFire = true, ResCold = true }, "fire+cold res");

            Expect("\"y: (r|m)|s: (am|sc|boo|he)\"", new VendorSettings { Rare = true, Magic = true }, "rare+magic");

            Expect("\"s: (am|sc|boo|he)|^\\+.*ills$\"", new VendorSettings { SkillLevel = true }, "all skills");
            Expect("\"s: (am|sc|boo|he)|^\\+.*al sp.*ls$\"",
                new VendorSettings { SkillLevelPhysical = true }, "physical spell skills");

            Expect("\"s: (am|sc|boo|he)|m level: (1\\d|20)\\b\"",
                new VendorSettings { ItemLevelMin = 10, ItemLevelMax = 20 }, "ilvl 10-20");

            // A long term is dropped rather than pushing the string over the game's limit.
            var clvl = RegexBuilder.BuildDetailed(new VendorSettings { CharacterLevelMin = 1, CharacterLevelMax = 50 });
            Console.WriteLine($"  clvl 1-50                      -> {clvl.Regex} (dropped: {string.Join(", ", clvl.Dropped)})");
            Check(clvl.Length <= RegexBuilder.MaxLength, "clvl build overflows");
            Check(clvl.Dropped.Count == 1, "clvl term should be reported as dropped");

            // Hard cap with everything on.
            var heavy = RegexBuilder.BuildDetailed(new VendorSettings
            {
                Rare = true, Magic = true, Quality = true, Sockets = true,
                ClassSceptres = true, ClassHelmets = true, ClassBoots = true, ClassAmulets = true,
                SkillLevel = true, SkillLevelMinion = true, SkillLevelSpell = true, SkillLevelPhysical = true,
                SpiritMin = 130, MaxLife = true, MaxMana = true, AttackSpeed = true, CastSpeed = true,
                ResFire = true, ResCold = true, Move30 = true, Move20 = true,
                PhysicalDamage = true, SpellDamage = true, Strength = true, Dexterity = true, Intelligence = true,
                ItemLevelMin = 40, ItemLevelMax = 80,
            });
            Console.WriteLine($"  heavy                          -> {heavy.Regex} ({heavy.Length}/{RegexBuilder.MaxLength})");
            Console.WriteLine($"  dropped                        -> {string.Join(", ", heavy.Dropped)}");
            Check(heavy.Length <= RegexBuilder.MaxLength, $"heavy build overflows: {heavy.Length} > {RegexBuilder.MaxLength}");
            Check(heavy.Dropped.Count > 0, "heavy build should report dropped terms");

            // The reported bug: 75 characters, game truncates mid-group, nothing highlights.
            var reported = RegexBuilder.BuildDetailed(new VendorSettings
            {
                ClassSceptres = true, ClassHelmets = true, ClassBoots = true, ClassAmulets = true,
                SkillLevel = true, SkillLevelPhysical = true, SpiritMin = 130,
            });
            Console.WriteLine($"  reported 75-char case          -> {reported.Regex} ({reported.Length}/{RegexBuilder.MaxLength})");
            Console.WriteLine($"  dropped                        -> {string.Join(", ", reported.Dropped)}");
            Check(reported.Length <= RegexBuilder.MaxLength, "reported case overflows the search box");
            Check(reported.Regex.Contains("s: (am|sc|boo|he)", StringComparison.Ordinal), "class filter must survive trimming");
            Check(reported.Dropped.Contains("spirit >= 130"), "spirit term should be the one dropped");

            // poe2.re parity: the bare "spiri" token, 5 chars, no threshold.
            var bare = RegexBuilder.BuildDetailed(new VendorSettings
            {
                ClassSceptres = false, ClassHelmets = false, ClassBoots = false,
                ClassAmulets = true, ClassRings = true, SkillLevelMinion = true, SpiritAny = true,
            });
            Console.WriteLine($"  am+ri+minion+spiri             -> {bare.Regex} ({bare.Length}/{RegexBuilder.MaxLength})");
            Check(bare.Regex.Contains("|spiri\"", StringComparison.Ordinal), "bare spiri token missing");
            Check(bare.Length <= RegexBuilder.MaxLength, "bare spiri build overflows");

            // The threshold wins over the bare token when set.
            var precedence = RegexBuilder.BuildDetailed(new VendorSettings
            {
                ClassSceptres = false, ClassHelmets = false, ClassBoots = false, ClassAmulets = false,
                ClassRings = false, SpiritAny = true, SpiritMin = 200,
            });
            Console.WriteLine($"  spiri vs threshold             -> {precedence.Regex}");
            var precedenceTerms = precedence.Regex.Trim('\"').Split('|');
            Check(Array.IndexOf(precedenceTerms, "spiri") < 0, "threshold must override the bare spiri token");
            // His exact setup: amulets + rings + minion skills + spirit 130. The full spirit term
            // is 30 chars and does not fit, the compact one (19) does.
            var tight = RegexBuilder.BuildDetailed(new VendorSettings
            {
                ClassSceptres = false, ClassHelmets = false, ClassBoots = false,
                ClassAmulets = true, ClassRings = true,
                SkillLevelMinion = true, SpiritMin = 130,
            });
            Console.WriteLine($"  am+ri+minion+spirit130         -> {tight.Regex} ({tight.Length}/{RegexBuilder.MaxLength})");
            Check(tight.Length <= RegexBuilder.MaxLength, "tight build overflows");
            Check(tight.Dropped.Count == 0, $"spirit should fit in compact form, dropped: {string.Join(", ", tight.Dropped)}");
            Check(tight.Regex.Contains("rit: (1[3-9]|[2-9])", StringComparison.Ordinal), "compact spirit form missing");
            // Everything that survives must still compile as a regex.
            foreach (var sample in new[] { heavy.Regex, reported.Regex, clvl.Regex })
            {
                if (sample.Length == 0)
                {
                    continue;
                }

                try
                {
                    _ = new System.Text.RegularExpressions.Regex(sample.Trim('"'));
                }
                catch (Exception ex)
                {
                    Check(false, $"does not compile: {sample} -> {ex.Message}");
                }
            }

            Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : $"{failures} CHECK(S) FAILED");
            return failures == 0 ? 0 : 1;
        }
    }
}
