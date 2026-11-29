using RpgGame.Models;

namespace RpgGame.Story
{
    public static class EnemySkills
    {
        // Level 1 - Goblin Camp
        public static EnemySkill QuickStab { get; } =
            new EnemySkill("Quick Stab", DamageType.Physical, 1.3);

        public static EnemySkill PiercingShot { get; } =
            new EnemySkill("Piercing Shot", DamageType.Physical, 1.3, 0.30);

        public static EnemySkill ClubSmash { get; } =
            new EnemySkill("Club Smash", DamageType.Physical, 1.4);

        public static EnemySkill MinorHeal { get; } =
            new EnemySkill("Minor Heal", DamageType.Magical, 0, 0, 15);

        public static EnemySkill ChiefSmash { get; } =
            new EnemySkill("Chief Smash", DamageType.Physical, 1.4);

        // Level 2 - Skeleton Crypt
        public static EnemySkill BoneSlash { get; } =
            new EnemySkill("Bone Slash", DamageType.Physical, 1.3);

        public static EnemySkill PiercingBone { get; } =
            new EnemySkill("Piercing Bone", DamageType.Physical, 1.3, 0.30);

        public static EnemySkill DarkBolt { get; } =
            new EnemySkill("Dark Bolt", DamageType.Magical, 1.3);

        public static EnemySkill SoulDrain { get; } =
            new EnemySkill("Soul Drain", DamageType.Magical, 1.3, 0, 0, 15);

        // Level 3 - Orc Stronghold
        public static EnemySkill HeavyCleave { get; } =
            new EnemySkill("Heavy Cleave", DamageType.Physical, 1.3);

        public static EnemySkill RecklessSwing { get; } =
            new EnemySkill("Reckless Swing", DamageType.Physical, 1.5);

        public static EnemySkill TotemHeal { get; } =
            new EnemySkill("Totem Heal", DamageType.Magical, 0, 0, 25);

        public static EnemySkill CrushingBlow { get; } =
            new EnemySkill("Crushing Blow", DamageType.Physical, 1.4, 0.30);

        // Level 4 - Shadow Forest
        public static EnemySkill Ambush { get; } =
            new EnemySkill("Ambush", DamageType.Physical, 1.4);

        public static EnemySkill FearCurse { get; } =
            new EnemySkill("Fear Curse", DamageType.Magical, 1.2, 0, 0, 0, 10);

        public static EnemySkill EclipseStrike { get; } =
            new EnemySkill("Eclipse Strike", DamageType.Physical, 1.0, 0, 0, 0, 0, true);

        // Level 5 - The Abyss
        public static EnemySkill IronStrike { get; } =
            new EnemySkill("Iron Strike", DamageType.Physical, 1.4);

        public static EnemySkill VoidBlast { get; } =
            new EnemySkill("Void Blast", DamageType.Magical, 1.4);

        public static EnemySkill Cataclysm { get; } =
            new EnemySkill("Cataclysm", DamageType.Magical, 1.5);
    }
}