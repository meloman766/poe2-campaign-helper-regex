// Offline checks for the vendor regex builder (port of poe2.re's generator).
namespace RouteCheck
{
    using System;
    using CampaignRoute;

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
            Console.WriteLine($"  {label,-32} -> {actual}");
            Check(actual == expected, $"{label}: expected '{expected}', got '{actual}'");
        }

        private static int Main()
        {
            Console.WriteLine("vendor regex builder (poe2.re order: am|ri|be|wa|sc|qui|gl|boo|bod|he|fo|sh|bu):");

            Expect(
                string.Empty,
                new VendorSettings { ClassSceptres = false, ClassHelmets = false, ClassBoots = false, ClassAmulets = false, Spirit = false },
                "empty");

            Expect("\"spiri|s: (am|sc|boo|he)\"", new VendorSettings(), "defaults (OR)");

            Expect("\"spiri\" \"s: (am|sc|boo|he)\"", new VendorSettings { OrMode = false }, "defaults (AND)");

            Expect(
                "\"([321]0)% i.+mov|s: (am|sc|boo|he)\"",
                new VendorSettings { Move30 = true, Move20 = true, Move10 = true, Spirit = false },
                "ms 30/20/10");

            Expect(
                "\"\\d+% i.+mov|s: (am|sc|boo|he)\"",
                new VendorSettings { Move30 = true, Move25 = true, Move20 = true, Move15 = true, Move10 = true, Spirit = false },
                "ms all tiers");

            Expect(
                "\"30% i.+mov|s: (am|sc|boo|he)\"",
                new VendorSettings { Move30 = true, Spirit = false },
                "ms 30 only");

            Expect(
                "\"resi|s: (am|sc|boo|he)\"",
                new VendorSettings { ResFire = true, ResCold = true, ResLightning = true, ResChaos = true, Spirit = false },
                "all res");

            Expect(
                "\"(fi|co).+res|s: (am|sc|boo|he)\"",
                new VendorSettings { ResFire = true, ResCold = true, Spirit = false },
                "fire+cold res");

            Expect(
                "\"y: (r|m)|s: (am|sc|boo|he)\"",
                new VendorSettings { Rare = true, Magic = true, Spirit = false },
                "rare+magic");

            Expect(
                "\"s: (am|sc|boo|he)\"",
                new VendorSettings { Rare = true, Magic = true, Normal = true, Spirit = false },
                "all rarities dropped");

            Expect(
                "\"^\\+.*ion skills$|spiri|s: sc\"",
                new VendorSettings { SkillLevelMinion = true, ClassHelmets = false, ClassBoots = false, ClassAmulets = false },
                "minion skills + spirit");

            Expect(
                "\"m level: (1\\d|20)\\b|s: (am|sc|boo|he)\"",
                new VendorSettings { ItemLevelMin = 10, ItemLevelMax = 20, Spirit = false },
                "ilvl 10-20");

            Expect(
                "\"m level: (15)\\b|s: (am|sc|boo|he)\"",
                new VendorSettings { ItemLevelMin = 15, ItemLevelMax = 15, Spirit = false },
                "ilvl 15");

            Expect(
                "\"s: level ([1-9]|1\\d|[2-4]\\d|50)\\b|s: (am|sc|boo|he)\"",
                new VendorSettings { CharacterLevelMin = 1, CharacterLevelMax = 50, Spirit = false },
                "clvl 1-50");

            Expect(
                "\"spiri|s: (am|sc|boo|he)\" foo",
                new VendorSettings { CustomText = "foo" },
                "custom text");

            var complex = new VendorSettings
            {
                Rare = true,
                Quality = true,
                ResFire = true,
                ResCold = true,
                Move30 = true,
                Move20 = true,
                SkillLevelMinion = true,
                SkillLevelSpell = true,
                Spirit = true,
                MaxLife = true,
                ClassSceptres = true,
                ClassAmulets = true,
                ItemLevelMin = 60,
                ItemLevelMax = 80,
            };

            var built = RegexBuilder.Build(complex);
            Console.WriteLine($"  complex                          -> {built}");

            try
            {
                _ = new System.Text.RegularExpressions.Regex(built.Trim('"'));
                Console.WriteLine("  complex regex compiles: yes");
            }
            catch (Exception ex)
            {
                Check(false, $"complex regex does not compile: {ex.Message}");
            }

            // A single tens group must not degenerate into "[7-7]".
            var tens = RegexBuilder.Build(new VendorSettings
            {
                ItemLevelMin = 60, ItemLevelMax = 80, Spirit = false,
                ClassSceptres = false, ClassHelmets = false, ClassBoots = false, ClassAmulets = false,
            });
            Console.WriteLine($"  ilvl 60-80                       -> {tens}");
            Check(!tens.Contains("[7-7]", StringComparison.Ordinal), "ilvl 60-80 contains a degenerate [7-7] group");

            Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : $"{failures} CHECK(S) FAILED");
            return failures == 0 ? 0 : 1;
        }
    }
}
