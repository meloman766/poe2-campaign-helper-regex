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

        private static VendorSettings ClassesOnly() => new()
        {
            ItemLevelMin = 0, ItemLevelMax = 0, CharacterLevelMin = 0, CharacterLevelMax = 0,
        };

        private static int Main()
        {
            Console.WriteLine("vendor regex builder:");

            Expect("\"s: (am|sc|boo|he)\"", ClassesOnly(), "classes only");

            Expect("\"s: (am|sc|boo|he)\" x", new VendorSettings { CustomText = "x" }, "custom text");

            Expect("\"s: (am|sc|boo|he)\"", new VendorSettings { OrMode = false }, "AND with one term");

            // Spirit is a property on every sceptre: the old "spiri" token lit up all of them.
            Expect("\"s: (am|sc|boo|he)\"", new VendorSettings { SpiritMin = 0 }, "spirit off");

            Expect("\"spirit: ([1-9]\\d\\d)|s: (am|sc|boo|he)\"", new VendorSettings { SpiritMin = 100 }, "spirit >= 100");

            Expect("\"spirit: (1[5-9]\\d|[2-9]\\d\\d)|s: (am|sc|boo|he)\"", new VendorSettings { SpiritMin = 150 }, "spirit >= 150");

            Expect("\"spirit: ([2-9]\\d\\d)|s: (am|sc|boo|he)\"", new VendorSettings { SpiritMin = 200 }, "spirit >= 200");

            Expect("\"([321]0)% i.+mov|s: (am|sc|boo|he)\"",
                new VendorSettings { Move30 = true, Move20 = true, Move10 = true }, "ms 30/20/10");

            Expect("\"\\d+% i.+mov|s: (am|sc|boo|he)\"",
                new VendorSettings { Move30 = true, Move25 = true, Move20 = true, Move15 = true, Move10 = true },
                "ms all tiers");

            Expect("\"resi|s: (am|sc|boo|he)\"",
                new VendorSettings { ResFire = true, ResCold = true, ResLightning = true, ResChaos = true }, "all res");

            Expect("\"(fi|co).+res|s: (am|sc|boo|he)\"",
                new VendorSettings { ResFire = true, ResCold = true }, "fire+cold res");

            Expect("\"y: (r|m)|s: (am|sc|boo|he)\"", new VendorSettings { Rare = true, Magic = true }, "rare+magic");

            Expect("\"^\\+.*ills$|s: (am|sc|boo|he)\"", new VendorSettings { SkillLevel = true }, "all skills");

            Expect("\"^\\+.*al sp.*ls$|s: (am|sc|boo|he)\"",
                new VendorSettings { SkillLevelPhysical = true }, "physical spell skills");

            Expect("\"m level: (1\\d|20)\\b|s: (am|sc|boo|he)\"",
                new VendorSettings { ItemLevelMin = 10, ItemLevelMax = 20 }, "ilvl 10-20");

            Expect("\"s: level ([1-9]|1\\d|[2-4]\\d|50)\\b|s: (am|sc|boo|he)\"",
                new VendorSettings { CharacterLevelMin = 1, CharacterLevelMax = 50 }, "clvl 1-50");

            // The exact combination from the report: all skills + physical spell + spirit + classes.
            var reported = RegexBuilder.Build(new VendorSettings
            {
                SkillLevel = true, SkillLevelPhysical = true, SpiritMin = 150,
            });
            Console.WriteLine($"  reported combo                 -> {reported}");
            Check(!reported.Contains("spiri|", StringComparison.Ordinal), "reported combo still uses the bare spiri token");
            Check(reported.Contains("spirit: ", StringComparison.Ordinal), "reported combo has no spirit threshold");

            var complex = new VendorSettings
            {
                Rare = true, Quality = true, ResFire = true, ResCold = true, Move30 = true, Move20 = true,
                SkillLevelMinion = true, SkillLevelSpell = true, SpiritMin = 150, MaxLife = true,
                ItemLevelMin = 60, ItemLevelMax = 80,
            };
            var built = RegexBuilder.Build(complex);
            Console.WriteLine($"  complex                        -> {built}");
            try
            {
                _ = new System.Text.RegularExpressions.Regex(built.Trim('"'));
                Console.WriteLine("  complex compiles: yes");
            }
            catch (Exception ex)
            {
                Check(false, $"complex regex does not compile: {ex.Message}");
            }

            Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : $"{failures} CHECK(S) FAILED");
            return failures == 0 ? 0 : 1;
        }
    }
}
