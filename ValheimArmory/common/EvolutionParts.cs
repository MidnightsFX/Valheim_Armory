using Jotunn.Utils;
using System.Collections.Generic;
using UnityEngine;
using ValheimArmoryEvolution;
using static ValheimArmoryEvolution.API;

namespace ValheimArmory.common
{
    // The antler (Eikthyr) set as parts for Valheim Armory Evolution's weapon forge, when that is installed. This has to run from
    // Awake: the forge takes no parts once the game's items are loaded.
    // A part's metal sets its numbers and tier, and its antler only adds to the cost. Antler being the secondary cost allows this to be used past the meadows too.
    internal static class EvolutionParts
    {
        private const string Antler = "VA_Antler";
        private static readonly string[] Metals = { "Bronze", "Iron", "Silver", "BlackMetal", "Mistlands", "Flametal", "Embersteel", "Gold" };
        private static readonly Dictionary<string, float> Glows = new Dictionary<string, float> { { "Mistlands", 1.2f }, { "Embersteel", 1.6f } };

        private static AssetBundle bundle;

        internal static void Add()
        {
            if (API.IsAvailable == false) { return; }
            bundle = AssetUtils.LoadAssetBundleFromResources("ValheimArmory.AssetsEmbedded.vaeparts", typeof(ValheimArmory).Assembly);
            API.AddMaterial(ValheimArmory.PluginGUID, new NewMaterial { Name = Antler, Text = "$va_part_antler", Item = "HardAntler", ForgeLevel = 1 });

            AddWeaponPrimaryPart(WeaponType.Sword, "Blade", "$item_sword_antler", 3, 2, "Arming",
                new Dictionary<StyleStat, float> { [StyleStat.Damage] = 0.95f, [StyleStat.Slash] = 0.65f, [StyleStat.Blunt] = 0.35f, [StyleStat.Stamina] = 0.95f, [StyleStat.Knockback] = 1.2f, [StyleStat.Stagger] = 1.1f, [StyleStat.MoveSpeed] = -0.04f, [StyleStat.Weight] = 0.5f, [StyleStat.Cost] = 0.6f });
            AddWeaponSecondarypart(WeaponType.Sword, "Guard", new Dictionary<StyleStat, float> { [StyleStat.Parry] = 1.08f, [StyleStat.ParryStamina] = 2f, [StyleStat.Weight] = 0.1f });
            AddWeaponSecondarypart(WeaponType.Sword, "Pommel", new Dictionary<StyleStat, float> { [StyleStat.Knockback] = 1.08f, [StyleStat.DodgeStamina] = -0.04f, [StyleStat.Weight] = 0.05f });

            AddWeaponPrimaryPart(WeaponType.Greatsword, "Blade", "$item_greatsword_antler", 5, 3, "Greatsword",
                new Dictionary<StyleStat, float> { [StyleStat.Damage] = 1.05f, [StyleStat.Slash] = 0.65f, [StyleStat.Blunt] = 0.35f, [StyleStat.Stamina] = 1.1f, [StyleStat.Knockback] = 1.2f, [StyleStat.Sweep] = 1.1f, [StyleStat.MoveSpeed] = -0.05f, [StyleStat.Weight] = 2.2f, [StyleStat.Cost] = 0.6f });
            AddWeaponSecondarypart(WeaponType.Greatsword, "Guard", new Dictionary<StyleStat, float> { [StyleStat.Parry] = 1.08f, [StyleStat.ParryStamina] = 3f, [StyleStat.Weight] = 0.5f });

            AddWeaponPrimaryPart(WeaponType.Knife, "Blade", "$item_dagger_antler", 2, 2, "Dagger",
                new Dictionary<StyleStat, float> { [StyleStat.Damage] = 0.95f, [StyleStat.Slash] = 0.4f, [StyleStat.Pierce] = 0.6f, [StyleStat.Stamina] = 0.9f, [StyleStat.Backstab] = 1.15f, [StyleStat.DodgeStamina] = -0.05f, [StyleStat.Weight] = 0.1f, [StyleStat.Cost] = 0.6f }, metal: false);

            AddWeaponPrimaryPart(WeaponType.Battleaxe, "Head", "$item_battleaxe_antler", 5, 3, "Dane",
                new Dictionary<StyleStat, float> { [StyleStat.Slash] = 0.7f, [StyleStat.Blunt] = 0.3f, [StyleStat.Chop] = 0.8f, [StyleStat.Stamina] = 1.05f, [StyleStat.Knockback] = 1.2f, [StyleStat.Sweep] = 1.15f, [StyleStat.MoveSpeed] = -0.15f, [StyleStat.Weight] = 1.2f, [StyleStat.Cost] = 0.6f });

            AddWeaponPrimaryPart(WeaponType.Atgeir, "Head", "$item_atgeir_antler", 3, 2, "Atgeir",
                new Dictionary<StyleStat, float> { [StyleStat.Damage] = 1.05f, [StyleStat.Stamina] = 1.05f, [StyleStat.Knockback] = 1.15f, [StyleStat.Stagger] = 1.1f, [StyleStat.MoveSpeed] = -0.05f, [StyleStat.Weight] = 0.8f, [StyleStat.Cost] = 0.6f });

            AddWeaponPrimaryPart(WeaponType.Shortbow, "Limb", "$va_part_antler_shortbow", 3, 2, null, Limbs(-0.025f, 0.65f), metal: false, fits: "Horn");
            AddWeaponPrimaryPart(WeaponType.Longbow, "Limb", "$va_part_antler_longbow", 5, 2, null, Limbs(-0.05f, 1f), metal: false, fits: "Knotwork");
            AddWeaponPrimaryPart(WeaponType.Greatbow, "Limb", "$va_part_antler_greatbow", 7, 3, null, Limbs(-0.1f, 2.1f), metal: false, fits: "Twin");
        }

        private static Dictionary<StyleStat, float> Limbs(float moveSpeed, float weight) =>
            new Dictionary<StyleStat, float> { [StyleStat.ArrowSpeed] = 1.05f, [StyleStat.Knockback] = 1.1f, [StyleStat.RunStamina] = -0.05f, [StyleStat.MoveSpeed] = moveSpeed, [StyleStat.Weight] = weight, [StyleStat.Cost] = 0.6f };

        private static void AddWeaponPrimaryPart(WeaponType weapon, string part, string text, int antlers, int perLevel, string moves, Dictionary<StyleStat, float> style, bool metal = true, string fits = null) {
            API.AddStats(ValheimArmory.PluginGUID, Antler, weapon, part, new PartStats { Cost = new Dictionary<string, Cost> { ["HardAntler"] = new Cost { Amount = antlers, PerLevel = perLevel } } });
            API.AddShape(ValheimArmory.PluginGUID, new NewShape
            {
                Weapon = weapon, Part = part, Name = Antler, Text = text, Model = bundle.LoadAsset<GameObject>($"{weapon}{part}_Antler"),
                Slots = new[] { new Slot { Kinds = MaterialKind.Metal }, new Slot { Name = "Antler", Text = "$va_part_antler", Materials = new[] { Antler } } },
                Looks = new[] { metal ? Painted($"{weapon}AntlerMetal_Iron") : null, Bone(weapon) },
                Style = style, Moves = moves == null ? null : API.GetMoves(weapon, moves), Fits = fits,
            });
            if (metal) { MetalLooks(weapon, part); }
        }

        private static void AddWeaponSecondarypart(WeaponType weapon, string part, Dictionary<StyleStat, float> style) {
            API.AddShape(ValheimArmory.PluginGUID, new NewShape
            {
                Weapon = weapon, Part = part, Name = Antler, Text = "$va_part_antler", Model = bundle.LoadAsset<GameObject>($"{weapon}{part}_Antler"),
                Looks = new[] { Painted($"{weapon}AntlerMetal_Iron") }, Style = style,
            });
            MetalLooks(weapon, part);
        }

        private static void MetalLooks(WeaponType weapon, string part) {
            foreach (string metal in Metals) {
                API.AddLook(ValheimArmory.PluginGUID, Painted($"{weapon}AntlerMetal_{metal}", Glows.TryGetValue(metal, out float glow) ? glow : 0f), metal, weapon, part, Antler);
            }
        }

        private static Look Bone(WeaponType weapon) {
            Look look = Painted($"{weapon}AntlerBone");
            look.Metallic = 0f;
            return look;
        }

        private static Look Painted(string sheet, float glow = 0f) => new Look {
            Albedo = bundle.LoadAsset<Texture2D>(sheet), Normal = bundle.LoadAsset<Texture2D>(sheet + "_n"), MetallicGloss = bundle.LoadAsset<Texture2D>(sheet + "_m"),
            Emission = glow > 0f ? bundle.LoadAsset<Texture2D>(sheet + "_e") : null, EmissionColor = Color.white * glow,
        };
    }
}
