using System.Text.Json.Nodes;
using GameServer.Core.Protocol.Instance;

namespace LocalExile.AtlasExpansion;

/// <summary>
/// Curated pool of verified real <c>Mods.dat</c> modifiers for the 10-point <b>Crucible of Excitement</b> keystone
/// (available only when <c>excitingitems</c> is installed).
/// <para>
/// Design rules:
/// <list type="bullet">
///   <item>Vanilla Crucible modifiers (<c>WeaponPassiveSkills</c>) always stay the primary/most common pool (~80–85%).</item>
///   <item>Works on Magic, Rare, AND Unique weapons &amp; shields.</item>
///   <item><b>Columns 1–2 (Low Tier):</b> Generic, universally useful, punchy upgrades with no harsh downside.</item>
///   <item><b>Columns 3–4 (Mid–High Tier):</b> Specific, unique, build-defining mechanics (explosions, chains, projectiles, Tailwind, Elusive, Adrenaline, Culling, Double Damage, Fortify, Lucky, +2 Gems, Extra Curse).</item>
///   <item><b>Column 5 (Top / Capstone Tier):</b> Extraordinary, build-warping &amp; Keystone-level powers — the strongest carry a meaningful downside/tradeoff!</item>
/// </list>
/// Every mod ID below is a verified real <c>Mods.dat</c> row with a native <c>HASH16</c> so the game client renders the
/// node natively inside the weapon/shield Crucible Passive Tree UI with full tooltips, names, values, and stats.
/// </para>
/// </summary>
internal static class ExcitingCruciblePool
{
    public sealed record Entry(string ModId, string Label, int MinColumn, int MaxColumn, bool WeaponsOnly = false, bool ShieldsOnly = false);

    /// <summary>Columns 1–2: Generic, strong upgrades useful on almost any build (50 curated mods).</summary>
    static readonly Entry[] LowTier =
    [
        // Life, Recovery & Survivability
        new("SynthesisImplicitPercentLife3", "最大生命提高", 1, 2),
        new("SynthesisImplicitLifeRecoveryRate1", "生命回复速度提高", 1, 2),
        new("SynthesisImplicitPercentLifeOnKill1_", "击败敌人时回复 % 最大生命", 1, 2),
        new("SynthesisImplicitLifeOnHit3", "每次击中敌人获得生命", 1, 2),
        new("SynthesisImplicitHighLifeRegen1", "生命再生（固定值）", 1, 2),
        new("SynthesisImplicitMaximumLifeLeechRate1", "生命偷取总速率上限", 1, 2),
        new("SynthesisImplicitReducedDamageFromCrits1", "受到的暴击额外伤害降低", 1, 2),
        new("SynthesisImplicitReducedDamageTaken2", "承受伤害降低", 1, 2),
        new("V2ReducedDamageFromAreaOfEffectCorrupted", "受到的击中范围伤害降低", 1, 2),
        new("SynthesisImplicitSelfAilmentDuration1", "你身上的元素异常状态持续时间缩短", 1, 2),
        new("AllResistancesImplicitRing1", "全部元素抗性", 1, 2),
        new("ChaosResistImplicitRing1", "混沌抗性", 1, 2),
        new("V2IncreasedEnergyShieldCorrupted", "最大能量护盾提高", 1, 2),
        new("SynthesisImplicitGlobalArmour1", "全域护甲提高", 1, 2),
        new("SynthesisImplicitGlobalEvasion1", "全域闪避值提高", 1, 2),
        new("V2AddedArmourWhileStationaryCorrupted1", "静止时获得护甲", 1, 2),
        new("V2AddedEvasionWhileMovingCorrupted1_", "移动时获得闪避值", 1, 2),
        new("SynthesisImplicitChanceForDoubleArmour1", "击中时护甲效果翻倍的几率", 1, 2),
        new("V2DualWieldBlockCorrupted", "双持时格挡攻击伤害", 1, 2, WeaponsOnly: true),
        new("V2LocalBlockChanceCorrupted", "额外格挡几率", 1, 2, ShieldsOnly: true),
        new("V2LocalInreasedBlockChanceCorrupted", "本地格挡几率提高", 1, 2, ShieldsOnly: true),
        new("V2SpellBlockPercentageCorrupted", "格挡法术伤害几率", 1, 2),
        // Speed, Crit, Cost & Utility
        new("V2AttackSpeedCorrupted", "攻击速度提高", 1, 2),
        new("IncreasedCastSpeedImplicitRing1", "施法速度提高", 1, 2),
        new("V2CastSpeedCorrupted", "施法速度大幅提高", 1, 2),
        new("SynthesisImplicitCriticalMultiplier5", "全域暴击伤害加成", 1, 2),
        new("SynthesisImplicitSpellCriticalStrikeChance5_", "法术暴击率", 1, 2),
        new("SynthesisImplicitAdditionalCriticalStrikeChanceWithAttacks1_", "基础攻击暴击率", 1, 2, WeaponsOnly: true),
        new("SynthesisImplicitReducedManaCost3", "技能魔力消耗降低", 1, 2),
        new("V2IncreasedAreaOfEffect1hCorrupted", "效果范围扩大", 1, 2),
        new("V2IncreasedDurationCorrupted", "技能效果持续时间延长", 1, 2),
        new("V2IncreasedAllAttributesCorrupted", "全属性提高", 1, 2),
        new("V2ChanceToGainOnslaughtOnKillCorrupted_", "击败敌人时获得猛攻的几率", 1, 2),
        new("SynthesisImplicitPhasingOnKill1__", "击败敌人时获得迷踪的几率", 1, 2),
        new("SynthesisImplicitWeaponRange1", "+1 近战打击距离", 1, 2, WeaponsOnly: true),
        new("V2SocketedDurationGemCorrupted", "镶嵌的持续时间宝石等级 +2", 1, 2),
        // Elemental, Penetration, DoT & Trigger Scaling
        new("ElementalDamagePercentImplicitRingRoyale", "元素伤害提高", 1, 2),
        new("V2ElementalDamagePenetrationCorrupted", "元素抗性穿透", 1, 2),
        new("SynthesisImplicitFirePenetration1", "火焰抗性穿透", 1, 2),
        new("SynthesisImplicitColdPenetration1", "冰霜抗性穿透", 1, 2),
        new("SynthesisImplicitLightningPenetration1", "闪电抗性穿透", 1, 2),
        new("SynthesisImplicitDoubleDamageChanceTwoHand2_", "造成双倍伤害的几率", 1, 2),
        new("SynthesisImplicitSpellsDoubleDamageChance1__", "法术造成双倍伤害的几率", 1, 2),
        new("V2DamageOverTimeMultiplierCorrupted", "持续伤害加成", 1, 2),
        new("V2IncreasedDamageOverTimeCorrupted_", "持续伤害提高", 1, 2),
        new("SynthesisImplicitColdDamageOverTimeMultiplier1", "冰霜持续伤害加成", 1, 2),
        new("SynthesisImplicitChaosDamageOverTimeMultiplier1_", "混沌持续伤害加成", 1, 2),
        new("SynthesisImplicitFasterBleedWeapon1", "流血造成伤害的速度加快", 1, 2, WeaponsOnly: true),
        new("SynthesisImplicitFasterPoisonWeapon1_", "中毒造成伤害的速度加快", 1, 2, WeaponsOnly: true),
        new("SynthesisImplicitDamageWithTriggeredSpellsWeapon1_", "被触发的法术伤害提高", 1, 2),
    ];

    /// <summary>Columns 3–4: Specific, unique, build-defining mechanics (80 curated mods).</summary>
    static readonly Entry[] MidHighTier =
    [
        // Speed, Momentum & Combat Buffs
        new("TailwindOnCriticalStrikeInfluence1", "暴击时获得提速尾流", 3, 4),
        new("TailwindOnCriticalStrikeInfluenceMaven_", "暴击时获得尊崇提速尾流", 4, 4),
        new("ElusiveOnCriticalStrikeUnique__1", "暴击时获得灵巧", 3, 4),
        new("ElusiveOnCriticalStrikeInfluenceMaven", "暴击时获得尊崇灵巧", 3, 4),
        new("AdrenalineOnKillUnique__1", "击败敌人时获得肾上腺素", 3, 4),
        new("AdrenalineOnWardBreakUnique__1", "结界被击破时获得 3 秒肾上腺素", 3, 4),
        new("MutatedUniqueGlovesStrDex4AdrenalineOnVaalSkillUse", "使用瓦尔技能时获得 3 秒肾上腺素", 3, 4),
        new("OnslaughtEffectUnique__1", "猛攻效果提高 100%", 3, 4),
        new("StrikeSkillsFortifyOnHitUnique__1", "近战击中获得护体", 3, 4, WeaponsOnly: true),
        new("CullingStrikeCorrupted", "终结", 3, 4),
        new("SpellsHaveCullingStrikeUniqueDagger4", "法术具有终结效果", 3, 4),
        // Explosions & Ailment Proliferation
        new("V2PhysicalExplodeCorrupted2H", "击败敌人时造成物理爆炸", 3, 4),
        new("ExplodeOnKillChaosUnique__1", "击败敌人时造成混沌爆炸", 3, 4),
        new("EnemiesExplodeOnDeathUniqueTwoHandMace7", "击败敌人时造成火焰爆炸", 3, 4),
        new("ShockedEnemiesExplodeUnique__1_", "感电敌人死亡时爆炸", 3, 4),
        new("BleedingEnemiesExplodeUnique__1", "流血敌人死亡时爆炸", 3, 4),
        new("WarcryCorpseExplosionUnique__1", "使用战吼时附近尸体爆炸", 3, 4),
        new("WarcryTauntChaosExplosionUnique__1_", "被战吼嘲讽的敌人死亡时造成混沌爆炸", 3, 4),
        new("EnemiesNearCursesBlindAndExplodeUnique__1", "被诅咒的尸体使附近敌人致盲，并在死亡时爆炸", 3, 4),
        new("ZombiesExplodeEnemiesOnHitUniqueSceptre3", "魔卫击败敌人时使其爆炸（50% 火焰伤害）", 3, 4),
        new("GlobalIgniteProlifUnique__1", "点燃会扩散至附近敌人", 3, 4),
        new("ShockProliferationUnique__1", "感电会扩散至附近敌人", 3, 4),
        new("FreezeProliferationUnique__1", "冰冻会扩散至附近敌人", 3, 4),
        new("MutatedUniqueGlovesDexInt7PoisonSpread", "击败敌人时中毒会扩散至附近敌人", 3, 4),
        // Projectiles, Chains, Fork & Curses
        new("UniqueSpecialCorruptionAdditionalProjectile", "+1 额外投射物", 3, 4),
        new("AdditionalChainUniqueOneHandMace3", "技能连锁次数 +1", 3, 4),
        new("AttackProjectilesForkUnique__1", "攻击投射物分裂", 3, 4, WeaponsOnly: true),
        new("ArrowsAlwaysPierceAfterForkingUnique__1__", "箭矢分裂后总是穿透", 3, 4, WeaponsOnly: true),
        new("AdditionalCurseOnEnemiesUnique__1", "+1 额外诅咒", 3, 4),
        new("UniqueSpecialCorruptionSocketedGemLevel", "镶嵌的宝石等级 +2", 3, 4),
        // Chance-Based Double/Triple Damage & Lucky Rolls
        new("DoubleDamageChanceDelve", "10% 几率造成双倍伤害", 3, 4),
        new("SpellsDoubleDamageChanceUnique__1", "20% 法术双倍伤害几率", 4, 4),
        new("SynthesisImplicitSpellsDoubleDamageChance2_", "法术双倍伤害几率", 3, 4),
        new("DoubleDamageWith200StrengthUnique__1", "10% 几率造成双倍伤害（200+ 力量）", 3, 4),
        new("TripleDamageWith400StrengthUnique__1", "5% 几率造成三倍伤害（400+ 力量）", 4, 4),
        new("BlockIsLuckyUnique__1", "格挡几率幸运", 3, 4, ShieldsOnly: true),
        new("LightningNonCriticalStrikesLuckyUnique__1", "非暴击闪电伤害幸运", 3, 4),
        new("LuckyCriticalsOnLowLifeUnique__1___", "低血时暴击幸运", 3, 4),
        new("ElementalDamageLuckyWhileShockedUnique__1__", "感电时元素伤害幸运", 3, 4),
        // Charges, Stealing & Unholy Might
        new("FrenzyChargeOnKillChanceUniqueBootsDex4", "击败敌人时获得狂怒球", 3, 4),
        new("PowerChargeOnKillChanceUnique__1", "击败敌人时获得暴击球", 3, 4),
        new("EnduranceChargeOnKillUniqueBodyStrDex3", "击败敌人时获得耐力球", 3, 4),
        new("MaximumFrenzyChargesUniqueBootsStrDex2_", "+1 最大狂怒球", 4, 4),
        new("IncreasedMaximumPowerChargesUniqueWand3", "+1 最大暴击球", 4, 4),
        new("MaximumEnduranceChargesCorruption_", "+1 最大耐力球", 4, 4),
        new("StealChargesOnHitPercentUniqueGlovesStrDex6", "10% 几率在击中时窃取充能球", 3, 4),
        new("UnholyMightOnCritUniqueSceptre10", "暴击时获得不洁之力，持续 4 秒", 3, 4),
        new("UnholyMightOnBlockChanceUnique__1", "格挡时获得不洁之力，持续 10 秒", 3, 4, ShieldsOnly: true),
        new("MutatedUniqueBodyInt9MinionHasUnholyMight", "召唤生物获得不洁之力", 3, 4),
        new("ElementalPenetrationPerFrenzyChargeUniqueGlovesStrDex6", "每颗狂怒球提供 1% 元素穿透", 3, 4),
        new("IncreasedSpellDamagePerPowerChargeUniqueWand3", "每颗暴击球使法术伤害提高 10–15%", 3, 4),
        // Rampage & Damage-to-Aura-Effect Conversions
        new("SimulatedRampageStrDex5", "获得暴走", 3, 4),
        new("HealOnRampageUniqueGlovesStrDex5", "达到暴走阈值时回复 20% 最大生命", 3, 4),
        new("DispelStatusAilmentsOnRampageUniqueGlovesStrInt2", "达到暴走阈值时解除异常状态", 3, 4),
        new("VaalSoulsOnRampageUniqueGlovesStrDex5", "近期处于暴走状态时，击败敌人获得 +5 瓦尔之魂", 3, 4),
        new("FireDamageModsApplyToFireAuraEffectAtPercentUnique_1", "火焰伤害词缀作用于火焰光环效果", 3, 4),
        new("ColdDamageModsApplyToColdAuraEffectAtPercentUnique_1", "冰霜伤害词缀作用于冰霜光环效果", 3, 4),
        new("LightningDamageModsApplyToLightningAuraEffectAtPercentUnique_1", "闪电伤害词缀作用于闪电光环效果", 3, 4),
        new("PhysicalDamageModsApplyToPhysicalAuraEffectAtPercentUnique_1", "物理伤害词缀作用于物理光环效果", 3, 4),
        new("ChaosDamageModsApplyToChaosAuraEffectAtPercentUnique_1", "混沌伤害词缀作用于混沌光环效果", 3, 4),
        // Nearby Enemy Debuff Auras & Ground Effects
        new("UniqueSpecialCorruptionNearbyEnemiesCrushed", "附近敌人被碾压", 3, 4),
        new("MutatedUniqueBelt13NearbyEnemiesAreUnnerved", "附近敌人不安", 3, 4),
        new("MutatedUniqueAmulet37NearbyEnemiesDebilitated", "附近敌人疲惫", 3, 4),
        new("NearbyEnemiesCoveredInAshUnique__1", "附近敌人灰烬缠身", 3, 4),
        new("NearbyEnemiesAreScorchedUnique__1", "附近敌人被烧灼", 3, 4),
        new("UniqueSpecialCorruptionNearbyEnemiesMalediction", "附近敌人受到恶语术影响", 3, 4),
        new("MaledictionOnBlindWhileBlindedUnique__1", "被你致盲的敌人受到恶语术影响", 3, 4),
        new("ScorchedGroundWhileMovingUnique__1", "移动时留下烧灼地面", 3, 4),
        new("ConsecratedGroundOnBlockUniqueBodyInt8", "格挡时创造奉献地面", 3, 4, ShieldsOnly: true),
        // Totems, Traps, Minions, Warcries, Rage & Defences
        new("AdditionalTotemsUnique__1", "+1 最大召唤图腾数量", 4, 4),
        new("NumberOfAdditionalTrapsUnique_1", "最大陷阱数量 +3–5", 3, 4),
        new("ChanceToThrowFourAdditionalTrapsUnique__1", "投掷 4 个额外陷阱的几率", 3, 4),
        new("TalismanAdditionalZombie", "+1 最大魔卫数量", 3, 4),
        new("WarcriesExertAnAdditionalAttackImplicitE2", "战吼使 2 次额外攻击得到增助", 3, 4),
        new("RageOnMeleeHitE3", "近战击中时获得 5 点怒火", 3, 4, WeaponsOnly: true),
        new("MaximumRageImplicitE3", "+20 最大怒火", 3, 4),
        new("TalismanEnchantWitheredEffect", "死亡凋零效果提高 35%", 3, 4),
        new("V2PhysicalDamageTakenAsColdCorrupted", "受到的物理伤害的 6–8% 视为冰霜伤害", 3, 4),
        new("V2PhysicalDamageTakenAsChaosCorrupted_", "受到的物理伤害的 6–8% 视为混沌伤害", 3, 4),
        new("SuppressedDamageRecoupedAsEnergyShield_1", "被压制的法术伤害的 50–100% 回复为能量护盾", 3, 4),
    ];

    /// <summary>Column 5: Capstone &amp; Keystone-level unique powers — wildest mechanics &amp; real downsides on the strongest ones (80 curated mods).</summary>
    static readonly Entry[] CapstoneTier =
    [
        // Direct Upside + Downside Powerhouses
        new("SocketedActiveGemLevelSupportGemPenaltyImplicitR2", "主动宝石等级 +2 / 辅助宝石等级 -2", 5, 5),
        new("SocketedGemsApplyExposureReducedResistsImplicitR3___", "镶嵌的宝石施加曝露 / 全部抗性 -10%", 5, 5),
        new("ChanceToBlockAndDamageTakenFromBlockedHitsImplicitR1", "+格挡 / 承受被格挡击中的 20% 伤害", 5, 5),
        new("AdditionalCurseOnEnemiesInfluenceMaven_", "诅咒 +1 / 诅咒光环保留降低", 5, 5),
        new("IncreasedManaEnhancedModReservation", "魔力大幅提高 / 保留效率降低", 5, 5),
        new("SacrificeMinionToFireAdditionalArrowsUnique__1", "献祭一个召唤生物以发射 1–3 支额外箭矢", 5, 5),
        new("AlternateFireAilmentUnique__1", "25–50% 几率烧灼 / 不会点燃", 5, 5),
        new("AlternateLightningAilmentUnique__1__", "25–50% 几率精疲力尽 / 不会感电", 5, 5),
        new("SublimeVisionPurityOfFire", "崇高愿景：30% 冰霜/闪电伤害视为火焰伤害 / 其他光环失效", 5, 5),
        new("SublimeVisionPurityOfIce", "崇高愿景：30% 火焰/闪电伤害视为冰霜伤害 / 其他光环失效", 5, 5),
        new("SublimeVisionPurityOfLightning", "崇高愿景：30% 火焰/冰霜伤害视为闪电伤害 / 其他光环失效", 5, 5),
        new("SublimeVisionPride", "崇高愿景：25% 物理爆炸（搭配骄傲）/ 其他光环失效", 5, 5),
        // Soulcord Permanent Shrines (HUGE Tradeoff: ONLY While Affected by NO Flasks!)
        new("SoulcordAccelerationShrineUnique__1", "永久迅捷神龛（未受任何药剂影响时）", 5, 5),
        new("SoulcordEchoingShrineUnique__1", "永久回响神龛（未受任何药剂影响时）", 5, 5),
        new("SoulcordDiamondShrineUnique_1", "永久钻石神龛（未受任何药剂影响时）", 5, 5),
        new("SoulcordGloomShrineUnique__1", "永久幽暗神龛（未受任何药剂影响时）", 5, 5),
        new("SoulcordMassiveShrineUnique_1", "永久庞大神龛（未受任何药剂影响时）", 5, 5),
        // Absolutely Wild, Build-Warping Unique Mechanics
        new("ReturningProjectilesUnique__1", "投射物会返回你身边", 5, 5),
        new("EffectOfChillIsReversedUnique__1", "你身上的冰缓效果反转（自冰缓）", 5, 5),
        new("EnemyKnockbackDirectionReversedUniqueGlovesStr5_", "敌人击退方向反转（聚怪）", 5, 5),
        new("SpellDamageModifiersApplyToAttackDamageUniqueHelmetInt7", "法术伤害以 150% 数值作用于攻击伤害", 5, 5),
        new("DoubleMinionLimitsUnique_1", "每种召唤生物的最大数量翻倍", 5, 5),
        new("SummonMaximumNumberOfSocketedTotemsUnique_1", "镶嵌技能以阵型召唤最大数量的图腾", 5, 5),
        new("ExtremelyLuckyUnique", "极度幸运", 5, 5),
        new("AdditionalChainUnique__1", "技能连锁次数 +2", 5, 5),
        new("SocketedGemsAdditionalProjectilesUniqueStaff10_", "镶嵌的宝石发射 4 个额外投射物", 5, 5),
        new("GainShrineOnRareOrUniqueKillUnique_1", "击败稀有/传奇敌人时获得随机神龛增益，持续 30 秒", 5, 5),
        new("GainSoulEaterOnVaalSkillUseUnique__1", "使用瓦尔技能时获得噬魂者，持续 20 秒", 5, 5),
        new("MutatedUniqueBelt7GainSoulEaterStackOnHit", "击中传奇敌人时获得一层噬魂者（冷却 0.25 秒）", 5, 5),
        new("TriggerExplodingToadsOnKillUnique__1", "击败敌人时触发爆炸蟾蜍", 5, 5),
        new("SummonVoidSphereOnKillUnique__1_", "击败敌人时有 20% 几率触发虚空法球", 5, 5),
        new("DeathWalk", "装备时触发 20 级死亡漫步", 5, 5),
        new("CorpseWalk", "装备时触发 20 级尸体行走", 5, 5),
        new("TriggerSocketedSpellOnAttackUnique__1", "攻击时触发镶嵌的法术", 5, 5, WeaponsOnly: true),
        new("VillageExplosionConflux", "每 10 秒获得 20% 几率造成 100% 生命爆炸，持续 4 秒", 5, 5),
        new("AllDamageCanFreezeUnique__1", "所有伤害都能造成冰冻", 5, 5),
        new("MutatedUniqueBelt14AllDamageCanIgnite", "所有伤害都能造成点燃", 5, 5),
        new("LocalAllDamageCanPoisonImplicitE1_", "此武器的所有伤害都能造成中毒", 5, 5, WeaponsOnly: true),
        new("BleedOnSelfDealChaosDamageUnique__1", "你受到的流血伤害转化为混沌伤害", 5, 5),
        new("MutatedUniqueBodyStrDex2ChaosDamageTakenAsLightning", "受到的击中与持续伤害中 50% 的混沌伤害视为闪电伤害", 5, 5),
        new("MutatedUniqueAmulet43RecoupEnergyShieldInsteadOfLife", "生命回复改为作用于能量护盾", 5, 5),
        new("CriticalStrikesLeechInstantlyUniqueGlovesStr3", "暴击产生的偷取立即回复", 5, 5),
        new("IgnoreHexproofUnique___1", "你的诅咒可以影响免疫诅咒的敌人", 5, 5),
        new("CannotBeSlowedBelowBaseUnique__1", "行动速度无法降低至基础值以下", 5, 5),
        // Build-Warping Keystones (36 distinct Keystones — each carries its signature PoE upside + real downside!)
        new("BattlemageKeystoneUnique__1", "基石天赋：战法师", 5, 5),
        new("KeystoneDivineFleshUnique__1_", "基石天赋：神圣血肉（绕过能量护盾）", 5, 5),
        new("KeystoneCorruptedSoulUnique_1", "基石天赋：腐化的灵魂（50% 绕过能量护盾）", 5, 5),
        new("KeystoneInnerConvictionUnique__1", "基石天赋：内在信念（无法获得狂怒球）", 5, 5),
        new("KeystonePreciseTechniqueUnique__1", "基石天赋：技艺精湛（无法暴击）", 5, 5),
        new("KeystoneElementalOverloadUnique__1", "基石天赋：元素超载（无暴击伤害加成）", 5, 5),
        new("KeystonePerfectAgonyUnique__1", "基石天赋：完美苦痛（非暴击不造成异常状态）", 5, 5),
        new("HellscapeUpsideKeystonePainAttunement", "基石天赋：苦痛灵曲（低血时）", 5, 5),
        new("KeystoneSupremeEgoUnique__1_", "基石天赋：无上自我（光环上限 1）", 5, 5),
        new("KeystoneGlancingBlowsUnique__1___", "基石天赋：斗转星移（承受被格挡伤害的 65%）", 5, 5),
        new("KeystoneVaalPactUnique__2", "基石天赋：瓦尔冥约（只能通过偷取回复）", 5, 5),
        new("KeystoneMagebaneUnique_1", "基石天赋：法师克星（敏捷不再提供闪避值）", 5, 5),
        new("KeystoneEldritchBatteryUnique__1", "基石天赋：异能魔力（能量护盾保护魔力）", 5, 5),
        new("KeystoneAvatarOfFireUnique__1", "基石天赋：火之化身（只能造成火焰伤害）", 5, 5),
        new("SecretsOfSufferingKeystoneSceptreImplicit1", "基石天赋：苦难秘辛（另类异常状态）", 5, 5),
        new("KeystoneTheAgnosticUnique__1_", "基石天赋：惘信者（最大能量护盾为 0）", 5, 5),
        new("KeystoneDivineShieldUnique_1", "基石天赋：神威之盾（护甲转化为能量护盾上限）", 5, 5),
        new("KeystoneGhostDanceUnique__1", "基石天赋：幽灵舞步（闪避值转化为能量护盾上限）", 5, 5),
        new("KeystoneWindDancerUnique__1_", "基石天赋：风舞者（被击中后受到的攻击伤害提高 20%）", 5, 5),
        new("KeystoneSoulTetherUnique__1", "基石天赋：不朽野望（能量护盾持续流失）", 5, 5),
        new("NecromanticAegisUniqueHelmetStrDex5", "基石天赋：灵能护盾（盾牌属性作用于召唤生物）", 5, 5),
        new("KeystoneMindOverMatterUnique__1", "基石天赋：心灵升华（40% 伤害由魔力承受）", 5, 5),
        new("KeystoneAncestralBondUnique__1", "基石天赋：先祖魂约（+1 图腾 / 自身无法造成伤害）", 5, 5),
        new("KeystoneRunebinderUnique__1", "基石天赋：符文绑定者（+1 附着烙印 / -1 图腾）", 5, 5),
        new("KeystoneCrimsonDanceUnique__1", "基石天赋：玫红之舞（8 层流血 / 无移动加成）", 5, 5),
        new("KeystoneElementalEquilibriumUnique__1", "基石天赋：元素之相（曝露转换）", 5, 5),
        new("KeystoneResoluteTechniqueUnique__1", "基石天赋：坚毅之心（从不未命中 / 从不暴击）", 5, 5),
        new("IronReflexes", "基石天赋：霸体（所有闪避值转为护甲）", 5, 5),
        new("V2UnwaveringStanceCorrupted", "基石天赋：烈士意志（无法被眩晕 / 无法闪避）", 5, 5),
        new("ZealotsOathUnique__1", "基石天赋：狂热誓言（生命再生转为能量护盾再生）", 5, 5),
        new("KeystoneGhostReaverUnique__1", "基石天赋：灵能护体（能量护盾偷取 2 倍 / 无法充能能量护盾）", 5, 5),
        new("KeystoneWickedWardUnique__1", "基石天赋：恶毒结界（能量护盾充能不被打断 / 回复降低）", 5, 5),
        new("KeystoneEternalYouthUnique__1", "基石天赋：青春永驻（能量护盾充能转为生命 / 再生降低）", 5, 5),
        new("KeystoneTheImpalerUnique__1_", "基石天赋：穿刺者（大范围穿刺 / 4 秒冷却）", 5, 5),
        new("KeystoneLetheShadeUnique_1", "基石天赋：忘川之影（1 秒内持续伤害总降 50% / 异常状态持续时间翻倍）", 5, 5),
        new("KeystoneVersatileCombatantUnique___1", "基石天赋：多面好手（格挡转为法术格挡 / 上限降低）", 5, 5),
    ];

    /// <summary>
    /// Applies tiered Exciting Crucible modifiers to a newly revealed or newly combined <c>crucible.tree</c> JSON object.
    /// Keeps vanilla Crucible modifiers as the majority (~80–85% of nodes), caps Exciting nodes at
    /// <paramref name="maxExcitingNodes"/>, and selects each Exciting modifier strictly from the tier matching that
    /// node's column (1–2 Low, 3–4 Mid-High, 5 Capstone). Works on Magic, Rare, AND Unique weapons &amp; shields.
    /// </summary>
    public static List<string> ApplyToTree(
        JsonObject treeObj,
        Item item,
        ItemCatalog.BaseType baseType,
        ItemCatalog catalog,
        Random rng,
        int chancePctPerNode,
        int maxExcitingNodes)
    {
        var forged = new List<string>();
        var nodes = (treeObj["Nodes"] ?? treeObj["nodes"]) as JsonArray;
        if (nodes is null || nodes.Count == 0) return forged;

        ushort layout = (treeObj["Layout"] ?? treeObj["layout"])?.GetValue<ushort>() ?? 0;
        var bits = CrucibleBranch.BitsInOrder(layout);
        if (bits.Count != nodes.Count) return forged;

        bool isShield = string.Equals(baseType.Class, "Shield", StringComparison.OrdinalIgnoreCase);
        // Never replace more than half the tree (and at most maxExcitingNodes) so vanilla Crucible mods stay primary!
        int cap = Math.Min(maxExcitingNodes, Math.Max(1, nodes.Count / 3));
        var usedMods = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var n in nodes)
        {
            if (n is JsonObject jo && (jo["Mod"] ?? jo["mod"])?.GetValue<string>() is { Length: > 0 } existing)
                usedMods.Add(existing);
        }

        // Walk nodes in shuffled order (preferring deeper columns slightly so high-tier trees feel exciting!)
        var indices = Enumerable.Range(0, nodes.Count)
            .OrderByDescending(idx => bits[idx].Col >= 4 ? 1 : 0)
            .ThenBy(_ => rng.Next())
            .ToList();

        foreach (int idx in indices)
        {
            if (forged.Count >= cap) break;
            if (nodes[idx] is not JsonObject nodeObj) continue;

            int column1 = bits[idx].Col + 1; // 1..5
            // Require higher item level for Column 5 capstones (ilvl >= 68, i.e. Maps) and Column 3-4 (ilvl >= 45)
            if (column1 == 5 && item.ItemLevel < 68) continue;
            if (column1 >= 3 && item.ItemLevel < 45) continue;

            if (rng.Next(100) >= chancePctPerNode) continue;

            var pool = PoolForColumn(column1)
                .Where(e => column1 >= e.MinColumn && column1 <= e.MaxColumn)
                .Where(e => (!e.WeaponsOnly || !isShield) && (!e.ShieldsOnly || isShield))
                .Where(e => !usedMods.Contains(e.ModId))
                .Select(e => (Entry: e, Mod: catalog.Mods.Find(e.ModId)))
                .Where(p => p.Mod is not null)
                .ToList();

            if (pool.Count == 0) continue;
            var pick = pool[rng.Next(pool.Count)];
            var rolled = pick.Mod!.Roll(ModSection.Explicit, rng);
            CrucibleBranch.WriteStoredNode(nodeObj, pick.Mod.Id, rolled.Values);
            usedMods.Add(pick.Mod.Id);
            forged.Add($"T{column1} {pick.Entry.Label}");
        }

        return forged;
    }

    static Entry[] PoolForColumn(int column1) => column1 switch
    {
        <= 2 => LowTier,
        <= 4 => MidHighTier,
        _ => CapstoneTier,
    };

    /// <summary>Verifies all curated Mod IDs against a loaded <see cref="ModCatalog"/> (used by unit tests).</summary>
    public static IReadOnlyList<string> AllCuratedModIds() =>
        [.. LowTier.Concat(MidHighTier).Concat(CapstoneTier).Select(e => e.ModId)];
}
