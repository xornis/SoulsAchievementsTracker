namespace SoulsAchievementsTracker.Constants
{
    public static class DSREventFlags
    {
        // ═══════════════════════════════════════════════════════════════
        // BOSS ACHIEVEMENTS (15)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Сiege (Anor Londo) | Flag for Iron Golem boss defeat</summary>
        public const uint BOSS_IRON_GOLEM = 3050;

        /// <summary>Ornstein and Smough defeat</summary>
        public const uint BOSS_ORNSTEIN_SMOUGH = 3060;

        /// <summary>Seath the Scaleless defeat (both versions - Duke's Archives and Primordial Crystal)</summary>
        public const uint BOSS_SEATH = 3040;

        /// <summary>Gravelord Nito defeat</summary>
        public const uint BOSS_NITO = 3030;

        /// <summary>Bed of Chaos defeat (The Depths -> Lost Izalith)</summary>
        public const uint BOSS_BED_OF_CHAOS = 3020;

        /// <summary>Four Kings defeat (New Londo Ruins)</summary>
        public const uint BOSS_FOUR_KINGS = 3010;

        /// <summary>Gwyn, Lord of Cinder defeat (ending boss)</summary>
        public const uint BOSS_GWYN = 3100;

        // DLC Bosses (Artorias of the Abyss)
        /// <summary>Sanctuary Guardian defeat (DLC - Royal Wood entrance)</summary>
        public const uint BOSS_SANCTUARY_GUARDIAN = 3080;

        /// <summary>Knight Artorias defeat (DLC)</summary>
        public const uint BOSS_ARTORIAS = 3070;

        /// <summary>Manus, Father of the Abyss defeat (DLC final boss)</summary>
        public const uint BOSS_MANUS = 3090;

        /// <summary>Black Dragon Kalameet defeat (DLC)</summary>
        public const uint BOSS_KALAMEET = 3095;

        // Optional Bosses
        /// <summary>Moonlight Butterfly defeat (Darkroot Garden)</summary>
        public const uint BOSS_MOONLIGHT_BUTTERFLY = 3001;

        /// <summary>Crossbreed Priscilla defeat (optional in Painted World)</summary>
        public const uint BOSS_CROSSBREED_PRISCILLA = 3005;

        /// <summary>Dark Sun Gwyndolin defeat (optional, Anor Londo)</summary>
        public const uint BOSS_GWYNDOLIN = 3015;

        /// <summary>Great Grey Wolf Sif defeat (optional, Forest)</summary>
        public const uint BOSS_SIF = 3025;

        // ═══════════════════════════════════════════════════════════════
        // BONFIRE ACHIEVEMENT (1)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Light any bonfire (achievement "Enkindle")</summary>
        public const uint BONFIRE_LIT = 300;

        // ═══════════════════════════════════════════════════════════════
        // COVENANT ACHIEVEMENTS (8)
        // ═══════════════════════════════════════════════════════════════

        public const uint COVENANT_WAY_OF_WHITE = 851;
        public const uint COVENANT_PRINCESS_GUARD = 852;
        public const uint COVENANT_WARRIOR_OF_SUNLIGHT = 853;
        public const uint COVENANT_DARKWRAITH = 854;
        public const uint COVENANT_PATH_OF_DRAGON = 855;
        public const uint COVENANT_GRAVELORD_SERVANT = 856;
        public const uint COVENANT_FOREST_HUNTER = 857;
        public const uint COVENANT_DARKMOON_BLADE = 858;

        // ═══════════════════════════════════════════════════════════════
        // WEAPON/ITEM ACHIEVEMENTS (12+)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Knight's Honor - collect all rare weapons</summary>
        /// Requires inventory check, not a flag
        public const uint WEAPON_KNIGHTS_HONOR = 0; // Special handling needed

        /// <summary>Estus Flask acquired</summary>
        public const uint ITEM_ESTUS_FLASK = 716;

        // Weapon upgrade achievements (usually through inventory)
        public const uint WEAPON_UNIQUE_REQUIREMENT = 0; // Special handling

        // ═══════════════════════════════════════════════════════════════
        // MAGIC/SPELL ACHIEVEMENTS (3)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>All Sorceries acquired</summary>
        public const uint MAGIC_WISDOM_OF_SAGE = 719;

        /// <summary>All Pyromancies acquired</summary>
        public const uint MAGIC_PYROMANCER_BOND = 720;

        /// <summary>All Miracles acquired</summary>
        public const uint MAGIC_PRAYER_OF_MAIDEN = 721;

        // ═══════════════════════════════════════════════════════════════
        // ENDING ACHIEVEMENTS (2)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Link the Fire ending</summary>
        public const uint ENDING_LINK_FIRE = 15;

        /// <summary>Usurp the Throne / Dark Lord ending</summary>
        public const uint ENDING_DARK_LORD = 16;

        // ═══════════════════════════════════════════════════════════════
        // SPECIAL/MISC (4+)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Acquire Large Ember (upgrade to +10)</summary>
        public const uint ITEM_LARGE_EMBER = 717;

        /// <summary>Acquire Giant Ember (lightning upgrade)</summary>
        public const uint ITEM_GIANT_EMBER = 718;

        // ═══════════════════════════════════════════════════════════════
        // NOTES ON SPECIAL ACHIEVEMENTS
        // ═══════════════════════════════════════════════════════════════

        // KNIGHT'S HONOR (24+ unique weapons):
        // Moonlight Greatsword, Greatsword of Artorias, Greataxe of Artorias,
        // Dragonslayer Spear, Smough's Hammer, Dragon Bone Fist, Golem Axe,
        // Quelaag's Furysword, Chaos Blade, Lifehunt Scythe, Priscilla's Dagger,
        // Channeler's Trident, Moonlight Butterfly Horn, Demon's Spear,
        // Demon's Greataxe, Black Knight Sword, Black Knight Greatsword,
        // Black Knight Greataxe, Black Knight Halberd, Drake Sword, Jagged Ghost Blade,
        // Hent's Spear, Stone Greatsword
        // Only through inventory!

        // Spell achievements require checking the inventory and counting all spells
    }

    public enum AchievementCategory
    {
        Boss,
        Bonfire,
        Covenant,
        Weapon,
        Magic,
        Ending,
        Misc
    }

    public static class SteamAchievementsDatabase
    {
        public static readonly AchievementInfo[] AllAchievements = new[]
        {
            // BOSSES (15)
            new AchievementInfo
            {
                SteamId = "ACH_IRON_GOLEM",
                Name = "Iron Golem",
                Description = "Defeat the Iron Golem",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_IRON_GOLEM
            },
            new AchievementInfo
            {
                SteamId = "ACH_ORNSTEIN_SMOUGH",
                Name = "Ornstein and Smough",
                Description = "Defeat Ornstein and Smough",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_ORNSTEIN_SMOUGH
            },
            new AchievementInfo
            {
                SteamId = "ACH_SEATH",
                Name = "Seath the Scaleless",
                Description = "Defeat Seath the Scaleless",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_SEATH
            },
            new AchievementInfo
            {
                SteamId = "ACH_NITO",
                Name = "Gravelord Nito",
                Description = "Defeat Gravelord Nito",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_NITO
            },
            new AchievementInfo
            {
                SteamId = "ACH_BED_OF_CHAOS",
                Name = "Bed of Chaos",
                Description = "Defeat the Bed of Chaos",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_BED_OF_CHAOS
            },
            new AchievementInfo
            {
                SteamId = "ACH_FOUR_KINGS",
                Name = "Four Kings",
                Description = "Defeat the Four Kings",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_FOUR_KINGS
            },
            new AchievementInfo
            {
                SteamId = "ACH_GWYN",
                Name = "Gwyn, Lord of Cinder",
                Description = "Defeat Gwyn, Lord of Cinder",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_GWYN
            },
            new AchievementInfo
            {
                SteamId = "ACH_SANCTUARY_GUARDIAN",
                Name = "Sanctuary Guardian",
                Description = "Defeat the Sanctuary Guardian",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_SANCTUARY_GUARDIAN
            },
            new AchievementInfo
            {
                SteamId = "ACH_ARTORIAS",
                Name = "Knight Artorias",
                Description = "Defeat Knight Artorias",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_ARTORIAS
            },
            new AchievementInfo
            {
                SteamId = "ACH_MANUS",
                Name = "Manus, Father of the Abyss",
                Description = "Defeat Manus",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_MANUS
            },
            new AchievementInfo
            {
                SteamId = "ACH_KALAMEET",
                Name = "Black Dragon Kalameet",
                Description = "Defeat Black Dragon Kalameet",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_KALAMEET
            },
            new AchievementInfo
            {
                SteamId = "ACH_MOONLIGHT_BUTTERFLY",
                Name = "Moonlight Butterfly",
                Description = "Defeat the Moonlight Butterfly",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_MOONLIGHT_BUTTERFLY
            },
            new AchievementInfo
            {
                SteamId = "ACH_PRISCILLA",
                Name = "Crossbreed Priscilla",
                Description = "Defeat Crossbreed Priscilla",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_CROSSBREED_PRISCILLA
            },
            new AchievementInfo
            {
                SteamId = "ACH_GWYNDOLIN",
                Name = "Dark Sun Gwyndolin",
                Description = "Defeat Dark Sun Gwyndolin",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_GWYNDOLIN
            },
            new AchievementInfo
            {
                SteamId = "ACH_SIF",
                Name = "Great Grey Wolf Sif",
                Description = "Defeat Great Grey Wolf Sif",
                Category = AchievementCategory.Boss,
                EventFlag = DSREventFlags.BOSS_SIF
            },

            // BONFIRE (1)
            new AchievementInfo
            {
                SteamId = "ACH_ENKINDLE",
                Name = "Enkindle",
                Description = "Light a bonfire",
                Category = AchievementCategory.Bonfire,
                EventFlag = DSREventFlags.BONFIRE_LIT
            },

            // COVENANTS (8)
            new AchievementInfo
            {
                SteamId = "ACH_WAY_OF_WHITE",
                Name = "Way of White",
                Description = "Join the Way of White covenant",
                Category = AchievementCategory.Covenant,
                EventFlag = DSREventFlags.COVENANT_WAY_OF_WHITE
            },
            new AchievementInfo
            {
                SteamId = "ACH_PRINCESS_GUARD",
                Name = "Princess's Guard",
                Description = "Join Princess's Guard covenant",
                Category = AchievementCategory.Covenant,
                EventFlag = DSREventFlags.COVENANT_PRINCESS_GUARD
            },
            new AchievementInfo
            {
                SteamId = "ACH_WARRIOR_OF_SUNLIGHT",
                Name = "Warrior of Sunlight",
                Description = "Join Warrior of Sunlight covenant",
                Category = AchievementCategory.Covenant,
                EventFlag = DSREventFlags.COVENANT_WARRIOR_OF_SUNLIGHT
            },
            new AchievementInfo
            {
                SteamId = "ACH_DARKWRAITH",
                Name = "Darkwraith",
                Description = "Join Darkwraith covenant",
                Category = AchievementCategory.Covenant,
                EventFlag = DSREventFlags.COVENANT_DARKWRAITH
            },
            new AchievementInfo
            {
                SteamId = "ACH_PATH_OF_DRAGON",
                Name = "Path of the Dragon",
                Description = "Join Path of the Dragon covenant",
                Category = AchievementCategory.Covenant,
                EventFlag = DSREventFlags.COVENANT_PATH_OF_DRAGON
            },
            new AchievementInfo
            {
                SteamId = "ACH_GRAVELORD_SERVANT",
                Name = "Gravelord Servant",
                Description = "Join Gravelord Servant covenant",
                Category = AchievementCategory.Covenant,
                EventFlag = DSREventFlags.COVENANT_GRAVELORD_SERVANT
            },
            new AchievementInfo
            {
                SteamId = "ACH_FOREST_HUNTER",
                Name = "Forest Hunter",
                Description = "Join Forest Hunter covenant",
                Category = AchievementCategory.Covenant,
                EventFlag = DSREventFlags.COVENANT_FOREST_HUNTER
            },
            new AchievementInfo
            {
                SteamId = "ACH_DARKMOON_BLADE",
                Name = "Darkmoon Blade",
                Description = "Join Darkmoon Blade covenant",
                Category = AchievementCategory.Covenant,
                EventFlag = DSREventFlags.COVENANT_DARKMOON_BLADE
            },

            // WEAPONS/ITEMS (4)
            new AchievementInfo
            {
                SteamId = "ACH_KNIGHTS_HONOR",
                Name = "Knight's Honor",
                Description = "Collect all unique weapons",
                Category = AchievementCategory.Weapon,
                EventFlag = 0, // Special: requires inventory check
                RequiresInventoryCheck = true
            },
            new AchievementInfo
            {
                SteamId = "ACH_ESTUS_FLASK",
                Name = "Estus Flask",
                Description = "Obtain the Estus Flask",
                Category = AchievementCategory.Misc,
                EventFlag = DSREventFlags.ITEM_ESTUS_FLASK
            },
            new AchievementInfo
            {
                SteamId = "ACH_UPGRADE_TO_PLUS_TEN",
                Name = "Upgrade to +10",
                Description = "Reinforce a weapon to +10",
                Category = AchievementCategory.Weapon,
                EventFlag = 0,
                RequiresInventoryCheck = true
            },
            new AchievementInfo
            {
                SteamId = "ACH_UPGRADE_TO_LIGHTNING",
                Name = "Lightning Ascension",
                Description = "Ascend a weapon via lightning path",
                Category = AchievementCategory.Weapon,
                EventFlag = 0,
                RequiresInventoryCheck = true
            },

            // MAGIC (3)
            new AchievementInfo
            {
                SteamId = "ACH_WISDOM_OF_SAGE",
                Name = "Wisdom of a Sage",
                Description = "Acquire all sorceries",
                Category = AchievementCategory.Magic,
                EventFlag = DSREventFlags.MAGIC_WISDOM_OF_SAGE,
                RequiresInventoryCheck = true
            },
            new AchievementInfo
            {
                SteamId = "ACH_PYROMANCER_BOND",
                Name = "Bond of a Pyromancer",
                Description = "Acquire all pyromancies",
                Category = AchievementCategory.Magic,
                EventFlag = DSREventFlags.MAGIC_PYROMANCER_BOND,
                RequiresInventoryCheck = true
            },
            new AchievementInfo
            {
                SteamId = "ACH_PRAYER_OF_MAIDEN",
                Name = "Prayer of a Maiden",
                Description = "Acquire all miracles",
                Category = AchievementCategory.Magic,
                EventFlag = DSREventFlags.MAGIC_PRAYER_OF_MAIDEN,
                RequiresInventoryCheck = true
            },

            // ENDINGS (2)
            new AchievementInfo
            {
                SteamId = "ACH_LINK_THE_FIRE",
                Name = "To Link the Fire",
                Description = "Link the Fire (normal ending)",
                Category = AchievementCategory.Ending,
                EventFlag = DSREventFlags.ENDING_LINK_FIRE
            },
            new AchievementInfo
            {
                SteamId = "ACH_DARK_LORD",
                Name = "Dark Lord",
                Description = "Usurp the Throne (Dark Lord ending)",
                Category = AchievementCategory.Ending,
                EventFlag = DSREventFlags.ENDING_DARK_LORD
            }
        };
    }

    public class AchievementInfo
    {
        public string SteamId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public AchievementCategory Category { get; set; }
        public uint EventFlag { get; set; }
        public bool RequiresInventoryCheck { get; set; }
    }
}