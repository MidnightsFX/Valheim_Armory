using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ValheimArmoryEvolution {

    /// <summary>
    /// Adds to the parts Valheim Armory Evolution forges weapons from, and reads the ones there are. Copy this file into your mod
    /// as it is: it needs no reference to the other mod, and without that mod every call does nothing. README.md beside it has
    /// examples and lists the names of weapons and parts.
    ///
    /// Name the mod as a soft dependency, so that yours starts after it, and call from your plugin's Awake:
    /// [BepInDependency(ValheimArmoryEvolution.API.PluginGUID, BepInDependency.DependencyFlags.SoftDependency)]
    ///
    /// Parts, materials and shapes are named as in the mod's settings files. sourceId is your plugin's GUID. An Add call takes
    /// effect at once, so add a material before what names it. What cannot be added is refused with an error in the log that
    /// names your mod and says why, and the call returns false.
    ///
    /// A Text is what players read: the words themselves, or a token such as "$mymod_antler". Your mod adds a token's
    /// translations to the game, English among them, as it does for its items.
    ///
    /// The Get calls read what the mod comes with and what mods have added so far, not what a server's settings files make of it.
    /// Each returns a copy that is yours to change and to add from. A name there is none of gives null and a warning in the log
    /// with the ones there are.
    /// </summary>
    public static class API {
        /// <summary>The API version of this file.</summary>
        public const int ApiVersion = 1;

        /// <summary>The mod's GUID, for the soft dependency.</summary>
        public const string PluginGUID = "MidnightsFX.ValheimArmoryEvolution";

        private static readonly MethodInfo GetApiVersionMethod;
        private static readonly MethodInfo IsOpenMethod;

        private static readonly MethodInfo AddMaterialMethod;
        private static readonly MethodInfo AddStatsMethod;
        private static readonly MethodInfo AddShapeMethod;
        private static readonly MethodInfo AddModelMethod;
        private static readonly MethodInfo AddLookMethod;

        private static readonly MethodInfo GetMaterialsMethod;
        private static readonly MethodInfo GetShapesMethod;
        private static readonly MethodInfo GetStatsMethod;
        private static readonly MethodInfo GetStyleMethod;
        private static readonly MethodInfo GetMovesMethod;

        static API() {
            Type receiver = Type.GetType("ValheimArmoryEvolution.modules.APIReceiver, ValheimArmoryEvolution");
            if (receiver == null) { return; }

            GetApiVersionMethod = receiver.GetMethod("GetApiVersion");
            IsOpenMethod = receiver.GetMethod("IsOpen");

            AddMaterialMethod = receiver.GetMethod("AddMaterial");
            AddStatsMethod = receiver.GetMethod("AddStats");
            AddShapeMethod = receiver.GetMethod("AddShape");
            AddModelMethod = receiver.GetMethod("AddModel");
            AddLookMethod = receiver.GetMethod("AddLook");

            GetMaterialsMethod = receiver.GetMethod("GetMaterials");
            GetShapesMethod = receiver.GetMethod("GetShapes");
            GetStatsMethod = receiver.GetMethod("GetStats");
            GetStyleMethod = receiver.GetMethod("GetStyle");
            GetMovesMethod = receiver.GetMethod("GetMoves");
        }

        /// <summary>True when Valheim Armory Evolution is installed and has started. Check this before anything else.</summary>
        public static bool IsAvailable => InstalledApiVersion > 0;

        /// <summary>
        /// The API version of the installed mod, 0 when there is none or it has not started. A call that is newer than the
        /// installed mod does nothing and returns false or null, and a field or an enum's name that is newer is left out with a
        /// warning.
        /// </summary>
        public static int InstalledApiVersion => GetApiVersionMethod == null ? 0 : (int)GetApiVersionMethod.Invoke(null, null);

        /// <summary>True while parts can still be added, which ends as the main menu first has the game's items.</summary>
        public static bool IsOpen => (bool)Call(IsOpenMethod, false);

        /// <summary>Adds something parts can be made of. It goes into nothing until <see cref="AddStats"/> says what it gives a part.</summary>
        public static bool AddMaterial(string sourceId, NewMaterial material) =>
            (bool)Call(AddMaterialMethod, false, sourceId, Pack(material));

        /// <summary>
        /// Says what a material gives a part. With it the part comes in the material, in every shape that takes its kind.
        /// </summary>
        /// <param name="shapes">Shapes that also come in it, although they take no material of its kind.</param>
        public static bool AddStats(string sourceId, string material, WeaponType weapon, string part, PartStats stats, params string[] shapes) =>
            (bool)Call(AddStatsMethod, false, sourceId, material, Pack(weapon), part, Pack(stats), shapes);

        /// <summary>Adds a shape a part can have.</summary>
        public static bool AddShape(string sourceId, NewShape shape) =>
            (bool)Call(AddShapeMethod, false, sourceId, Pack(shape));

        /// <summary>
        /// Gives a shape there is another model: in one material, or fitted to one shape of the part that leads the weapon, or
        /// throughout when neither is given.
        /// </summary>
        /// <param name="model">As <see cref="NewShape.Model"/>.</param>
        /// <param name="leadShape">The shape of the leading part it is fitted to.</param>
        /// <param name="looks">As <see cref="NewShape.Looks"/>.</param>
        /// <param name="glow">As <see cref="NewShape.Glow"/>.</param>
        public static bool AddModel(string sourceId, GameObject model, WeaponType weapon, string part, string shape, string material = null, string leadShape = null, Look[] looks = null, GameObject glow = null) =>
            (bool)Call(AddModelMethod, false, sourceId, model, Pack(weapon), part, shape, material, leadShape, Pack(looks), glow);

        /// <summary>
        /// Changes how parts look: those of this material, weapon, part and shape, each left out for any. Where several fit, the
        /// one for a shape comes before the one for a part, that before the one for a weapon, and each with a material before one
        /// without.
        /// </summary>
        public static bool AddLook(string sourceId, Look look, string material = null, WeaponType? weapon = null, string part = null, string shape = null) =>
            (bool)Call(AddLookMethod, false, sourceId, Pack(look), material, Pack(weapon), part, shape);

        /// <summary>The materials a part has numbers for.</summary>
        public static List<string> GetMaterials(WeaponType weapon, string part) =>
            (List<string>)Call(GetMaterialsMethod, null, Pack(weapon), part);

        /// <summary>The shapes a part can have.</summary>
        public static List<string> GetShapes(WeaponType weapon, string part) =>
            (List<string>)Call(GetShapesMethod, null, Pack(weapon), part);

        /// <summary>What a material gives a part, with every number the part has.</summary>
        public static PartStats GetStats(string material, WeaponType weapon, string part) =>
            (PartStats)Unpack(Call(GetStatsMethod, null, material, Pack(weapon), part), typeof(PartStats));

        /// <summary>What a shape changes, with every entry there is.</summary>
        public static Dictionary<StyleStat, float> GetStyle(WeaponType weapon, string part, string shape) =>
            (Dictionary<StyleStat, float>)Unpack(Call(GetStyleMethod, null, Pack(weapon), part, shape), typeof(Dictionary<StyleStat, float>));

        /// <summary>How a weapon with this shape of its leading part is swung.</summary>
        /// <param name="pair">For a fist weapon: how one on each hand is.</param>
        public static Moves GetMoves(WeaponType weapon, string shape, bool pair = false) =>
            (Moves)Unpack(Call(GetMovesMethod, null, Pack(weapon), shape, pair), typeof(Moves));

        // The mod itself uses these enums too, and saves their names in items and settings files: a name never changes.

        /// <summary>The kinds of weapons there are.</summary>
        public enum WeaponType {
            Sword, Axe, Mace, Knife, Fist, Spear, Atgeir, Greatsword, Battleaxe, Sledge, Buckler, RoundShield, KiteShield, TowerShield, Shortbow, Longbow, Greatbow,
            LightCrossbow, Crossbow, HeavyCrossbow, Pickaxe, ThrowingAxe, Staff, SummonStaff, Relic, Wand, Focus,
        }

        /// <summary>The kinds of materials there are. A slot can take several: MaterialKind.Metal | MaterialKind.Bone.</summary>
        [Flags]
        public enum MaterialKind {
            Metal = 1, Wood = 2, Bone = 4, Scale = 8, Leather = 16, Shell = 32,
            /// <summary>The bones of bows, of bucklers' rims, atgeirs' charms and staffs' antlers.</summary>
            RareBone = 64,
            /// <summary>What gives the core of a staff or a wand its element: that of the mod's own material it is Like.</summary>
            Essence = 128,
        }

        /// <summary>
        /// What a shape can change. Those of all parts of a weapon count together: the ones that say "times" are multiplied,
        /// so that 1 changes nothing, and the others are added up, so that 0 changes nothing. Parts.yaml says which of them do
        /// something on what is not swung by hand.
        /// </summary>
        public enum StyleStat {
            /// <summary>Times the damage, except that to trees. A pickaxe's Mining comes on top of it.</summary>
            Damage,
            /// <summary>Times the damage to trees.</summary>
            Chop,
            /// <summary>Times the stamina a swing, drawing a bow or loading a crossbow takes, and the stamina or eitr of a spell.</summary>
            Stamina,
            /// <summary>Times the block power.</summary>
            Block,
            /// <summary>Times the block force, which pushes back what is blocked.</summary>
            Deflection,
            /// <summary>Times the parry bonus. A kite or tower shield cannot parry.</summary>
            Parry,
            /// <summary>Times the knockback.</summary>
            Knockback,
            /// <summary>Times the backstab bonus.</summary>
            Backstab,
            /// <summary>Times the durability.</summary>
            Durability,
            /// <summary>Times how much each hit staggers.</summary>
            Stagger,
            /// <summary>Times how wide swings and slams reach.</summary>
            Sweep,
            /// <summary>Times how fast one walks while swinging.</summary>
            SwingMove,
            /// <summary>Times the adrenaline from hits, blocks and parries, which a trinket makes use of.</summary>
            Adrenaline,
            /// <summary>Times the damage of a thrown spear or throwing axe.</summary>
            Throw,
            /// <summary>Times the speed of a thrown spear or throwing axe.</summary>
            ThrowSpeed,
            /// <summary>Times the time a bow takes to draw.</summary>
            DrawTime,
            /// <summary>Times the speed of a bow's arrows.</summary>
            ArrowSpeed,
            /// <summary>Times the time a crossbow takes to load.</summary>
            ReloadTime,
            /// <summary>Times the speed of a crossbow's bolts.</summary>
            BoltSpeed,
            /// <summary>Times the damage a pickaxe does to rock.</summary>
            Mining,
            /// <summary>Times the width of the hole a pickaxe digs: from 0.7 to 1.5 in all, in steps of a tenth.</summary>
            Dig,
            /// <summary>Times how much of its gem's damage and chances each hit of a staff's or wand's spell, or of a summoned creature, has.</summary>
            GemShare,
            /// <summary>Times what this part's own material costs.</summary>
            Cost,
            /// <summary>
            /// How much of the slash, pierce and blunt damage together is slash: 0.5 is half. What this and the next two leave over
            /// stays as the material has it.
            /// </summary>
            Slash,
            /// <summary>How much of those three together is pierce.</summary>
            Pierce,
            /// <summary>How much of those three together is blunt.</summary>
            Blunt,
            /// <summary>Added to the reach, in meters.</summary>
            Range,
            /// <summary>Added to the movement speed while the weapon is out: 0.01 is 1% faster.</summary>
            MoveSpeed,
            /// <summary>Added to the stamina blocking takes while the weapon is out: -0.05 is 5% less.</summary>
            BlockStamina,
            /// <summary>Added to the stamina dodging takes while the weapon is out: -0.05 is 5% less.</summary>
            DodgeStamina,
            /// <summary>Added to the stamina running takes while the weapon is out: -0.05 is 5% less.</summary>
            RunStamina,
            /// <summary>Added to the stamina a parry with the weapon gives back.</summary>
            ParryStamina,
            /// <summary>Added to the stamina a swing is spared for each point of health its wielder is missing.</summary>
            HurtStamina,
            /// <summary>Added to the weight.</summary>
            Weight,
            /// <summary>Added to how far a fully drawn arrow or a bolt may stray, in degrees: below 0 is steadier.</summary>
            Spread,
            /// <summary>Added to how fast eitr comes back while the weapon is out: 0.05 is 5% faster. Only the parts of staffs and wands have it.</summary>
            EitrRegen,
            /// <summary>Times the health of what a summoning staff calls. Damage and Knockback are of its hits too.</summary>
            Health,
            /// <summary>Added to the part of its holder's health a summoning staff's cast or a use of a blood relic takes: 0.3 is 30%. Only an idol and a relic's head have it.</summary>
            HealthCost,
            /// <summary>Times how long it is until a blood relic or a focus can be used again, and what a raised ward takes a second.</summary>
            Cooldown,
            /// <summary>Times the health a blood relic takes.</summary>
            HealthUse,
            /// <summary>Times how fast a blood relic teaches Blood Magic.</summary>
            BloodMagic,
            /// <summary>Added to the part of its holder's health a raised ward takes a second. Only a relic's head has it.</summary>
            HealthDrain,
            /// <summary>Added to the seconds until a blood relic or a focus can be used again. Only its head has it.</summary>
            Rest,
            /// <summary>Added to the eitr a use of a focus takes. Only its head has it.</summary>
            EitrCost,
            /// <summary>Added to the part of each hit that a focus adds in its element: 0.01 is one more percent.</summary>
            Infusion,
        }

        /// <summary>How heavy a one-handed weapon counts beside one in the other hand.</summary>
        public enum PairWeight { Quick, Light, Balanced, Heavy }

        /// <summary>Which of a pair of weapons lands a swing. The last two are for animations that hit twice.</summary>
        public enum Hands { Main, Off, Both, MainThenOff, OffThenMain }

        /// <summary>Something parts can be made of.</summary>
        public class NewMaterial {
            /// <summary>
            /// Letters, digits and single underscores, starting with a letter, and nobody else's: begin it with your mod's. It is
            /// saved in items and is the material's key in Materials.yaml, so never change it.
            /// </summary>
            public string Name;
            /// <summary>What it is called: "Antler" or "$mymod_antler". Left out, its Name.</summary>
            public string Text;
            /// <summary>It goes into the slots that take this kind. Left out, it goes only where it is named.</summary>
            public MaterialKind Kind;
            /// <summary>
            /// The material that lends this one what it does not have: numbers left out of its stats, its look, the game's weapon of
            /// its tier, its forge level, and what the other parts of a plain weapon are made of.
            /// </summary>
            public string Like = "Bronze";
            /// <summary>The prefab of the item whose picture stands for it at the forge.</summary>
            public string Item;
            /// <summary>
            /// The add-on a station needs near it to work this: 1 for none, 2 for the Swamp's, 3 the Mountain's, 4 the Plains', 5 the
            /// Mistlands', 6 the Ashlands' and 7 the Deep North's. Left at 0, that of the material it is like.
            /// </summary>
            public int ForgeLevel;
        }

        /// <summary>What a material gives a part.</summary>
        public class PartStats {
            /// <summary>
            /// By their names in Materials.yaml, with a dot for one inside another: "Stamina", "Damage.Slash". Those left out are
            /// as the material it is like has them.
            /// </summary>
            public Dictionary<string, float> Values = new Dictionary<string, float>();
            /// <summary>What it costs, by the item's prefab. Null for what the material it is like costs, empty for nothing.</summary>
            public Dictionary<string, Cost> Cost;
            /// <summary>What it costs as one of a shape's other materials, by the name of the slot, where that is not Cost.</summary>
            public Dictionary<string, Dictionary<string, Cost>> SlotCost;
        }

        /// <summary>How many of an item: to forge a weapon, and more for each level.</summary>
        public class Cost {
            public int Amount;
            public int PerLevel;
        }

        /// <summary>A shape a part can have.</summary>
        public class NewShape {
            public WeaponType? Weapon;
            public string Part;
            /// <summary>As a material's name is, and the shape's key in Parts.yaml. No two shapes of a part may have the same.</summary>
            public string Name;
            /// <summary>
            /// What it is called, which for the part that leads a weapon is the weapon's name: "Longsword" or "$mymod_longsword".
            /// Left out, its Name.
            /// </summary>
            public string Text;
            /// <summary>
            /// One mesh with a material for each slot, in their order (but none for metal in one marked no_metal), and an empty child
            /// for each mark; any further materials wear the weapon's plain grip. README.md lists the marks each part needs.
            /// </summary>
            public GameObject Model;
            /// <summary>A look for each slot, whatever material is chosen for it. Null, or a null among them, for the chosen material's own.</summary>
            public Look[] Looks;
            /// <summary>
            /// For a part that leads a weapon: the shape of it that this one is outlined like. The mod has tips and wraps for each
            /// curve of a bow's limbs, and rims for some shields' faces, and puts those made for that shape on this one.
            /// </summary>
            public string Fits;
            /// <summary>For a part that leads a weapon with gems: the shell its glow is drawn on. Left out, one is made from the model.</summary>
            public GameObject Glow;
            /// <summary>What it is made of, one to four materials. Left out, those of the part's plain shape.</summary>
            public Slot[] Slots;
            /// <summary>What it changes. Left out, nothing.</summary>
            public Dictionary<StyleStat, float> Style;
            /// <summary>
            /// The add-on a station needs near it to make this shape, by the same numbers as a material's. Its materials need their own
            /// as well. Left at 0 it needs none, but an idol and the head of a relic or a focus need that of the shape they fit.
            /// </summary>
            public int ForgeLevel;
            /// <summary>For the part that leads a weapon swung by hand: how it is swung. What is left out is as the plain shape has it.</summary>
            public Moves Moves;
            /// <summary>For the part that leads a fist weapon: how one on each hand is swung.</summary>
            public Moves PairMoves;
        }

        /// <summary>One of the materials a shape is made of. The first slot is the one that gives the part its numbers.</summary>
        public class Slot {
            /// <summary>One of the mod's slot names (Material, Antler, Backing, Binding, Bone, Chain, Charms, Cord, Essence, Fittings, Gears, Handle, Horn, Lames, Mechanism, Scale, Shell, Wood, Wrap) or one of your own.</summary>
            public string Name = "Material";
            /// <summary>What it is called: "Tines" or "$mymod_tines". Left out, as the mod calls its own of that name, else its Name.</summary>
            public string Text;
            /// <summary>It takes every material of these kinds that has numbers for the part.</summary>
            public MaterialKind Kinds;
            /// <summary>And these materials, of whatever kind.</summary>
            public string[] Materials;
        }

        /// <summary>What a part looks like. Everything left out stays as the part would look without it, so a Tint alone recolors it.</summary>
        public class Look {
            /// <summary>Used in place of the mod's own material, with the shader of the game's weapons unless KeepShader is set.</summary>
            public Material Material;
            public bool KeepShader;
            /// <summary>A texture on the layout of the part's mesh. One with an Albedo has no maps but those given beside it.</summary>
            public Texture2D Albedo;
            /// <summary>How metallic it is in red, how shiny in alpha.</summary>
            public Texture2D MetallicGloss;
            public Texture2D Normal;
            public Texture2D Emission;
            public Color EmissionColor = Color.white;
            public Color? Tint;
            /// <summary>From 0 to 1. With an Albedo, 1 for a metal and 0 for anything else unless it is set.</summary>
            public float? Metallic;

            /// <summary>The looks a model comes with: those of its mesh's materials, in order.</summary>
            public static Look[] Of(GameObject model, bool keepShader = false) {
                List<Look> looks = new List<Look>();
                foreach (Material material in model.GetComponentInChildren<Renderer>(true).sharedMaterials) { looks.Add(new Look { Material = material, KeepShader = keepShader }); }
                return looks.ToArray();
            }
        }

        /// <summary>How a weapon is swung. Movesets.yaml says more about each field.</summary>
        public class Moves {
            public PairWeight? Weight;
            /// <summary>The swings of a combo in order, as many as you like.</summary>
            public List<Swing> Combo;
            /// <summary>The secondary attack, which for a spear or a throwing axe is the throw.</summary>
            public Swing Secondary;
        }

        /// <summary>One attack.</summary>
        public class Swing {
            /// <summary>The game's animation trigger for it, of any weapon: "swing_longsword0", "knife_stab0", "greatsword2".</summary>
            public string Animation;
            /// <summary>For a pair: which weapon lands it.</summary>
            public Hands Hands = Hands.Main;
            /// <summary>Times the game's own speed, at least 0.1.</summary>
            public float Speed = 1f;
            /// <summary>This and the next three multiply what the weapon has.</summary>
            public float Damage = 1f;
            public float Stamina = 1f;
            public float Stagger = 1f;
            /// <summary>Below 0 it pulls the target in.</summary>
            public float Knockback = 1f;
            /// <summary>Added to the weapon's reach, in meters.</summary>
            public float Range;
            /// <summary>Width of the arc that is hit, in degrees. 0 keeps the weapon's own.</summary>
            public float Angle;
            /// <summary>Above 0, the swing is a smash that hits everything within this many meters of where it strikes the ground.</summary>
            public float Radius;
            /// <summary>True to strike from above, false from the side. Left out, the weapon's own.</summary>
            public bool? Overhead;
            /// <summary>Seconds from the hit until the next swing may start. 0 leaves it to the animation.</summary>
            public float NextAfter;
            /// <summary>The animation trigger of a second swing that follows at once within the same attack, with the same hit.</summary>
            public string Then;
            /// <summary>For a pickaxe. Above 0, a hit on rock damages every piece of it within this many meters, and they share the damage.</summary>
            public float Shatter;
            /// <summary>How many times each hit of the swing strikes, one shortly after the other, each with the damage above. Only the first digs.</summary>
            public int Strikes = 1;
        }

        private static object Call(MethodInfo method, object fallback, params object[] args) {
            return method == null || IsAvailable == false ? fallback : method.Invoke(null, args);
        }

        private static bool IsOurs(Type type) => type.DeclaringType == typeof(API);

        // The types above are others in your mod's copy of this file than in the mod itself, so an enum crosses as its name and a
        // class as a dictionary of its fields by name. A field left as it was is left out, so that an older mod only hears of a
        // new one that is used. What a field is unless it is set can therefore never change either.
        internal static object Pack(object value) {
            if (value == null || value is string) { return value; }
            if (value is Enum) { return value.ToString(); }
            if (IsOurs(value.GetType())) {
                Dictionary<string, object> fields = new Dictionary<string, object>();
                object unset = Activator.CreateInstance(value.GetType());
                foreach (FieldInfo field in value.GetType().GetFields()) {
                    object set = field.GetValue(value);
                    if (set != null && set.Equals(field.GetValue(unset)) == false) { fields[field.Name] = Pack(set); }
                }
                return fields;
            }
            if (value is IDictionary entries) {
                Dictionary<string, object> packed = new Dictionary<string, object>();
                foreach (DictionaryEntry entry in entries) { packed[(string)Pack(entry.Key)] = Pack(entry.Value); }
                return packed;
            }
            if (value is IList items) {
                List<object> packed = new List<object>();
                foreach (object item in items) { packed.Add(Pack(item)); }
                return packed;
            }
            // A number, a color, or one of Unity's own objects.
            return value;
        }

        // unknown: takes the names of fields and in enums that this copy of the file does not have. An enum of those alone is null.
        internal static object Unpack(object value, Type type, List<string> unknown = null) {
            if (value == null) { return null; }
            type = Nullable.GetUnderlyingType(type) ?? type;
            if (type.IsEnum) {
                int number = 0;
                bool known = false;
                foreach (string name in ((string)value).Split(new[] { ", " }, StringSplitOptions.None)) {
                    if (Enum.IsDefined(type, name)) {
                        known = true;
                        number |= (int)Enum.Parse(type, name);
                    } else { unknown?.Add(name); }
                }
                return known ? Enum.ToObject(type, number) : null;
            }
            if (IsOurs(type)) {
                object made = Activator.CreateInstance(type);
                foreach (KeyValuePair<string, object> entry in (Dictionary<string, object>)value) {
                    FieldInfo field = type.GetField(entry.Key);
                    if (field == null) { unknown?.Add(entry.Key); }
                    else if (Unpack(entry.Value, field.FieldType, unknown) is object set) { field.SetValue(made, set); }
                }
                return made;
            }
            if (value is Dictionary<string, object> entries) {
                IDictionary made = (IDictionary)Activator.CreateInstance(type);
                Type[] of = type.GetGenericArguments();
                foreach (KeyValuePair<string, object> entry in entries) {
                    if (Unpack(entry.Key, of[0], unknown) is object key) { made[key] = Unpack(entry.Value, of[1], unknown); }
                }
                return made;
            }
            if (value is List<object> items) {
                Type of = type.IsArray ? type.GetElementType() : type.GetGenericArguments()[0];
                Array made = Array.CreateInstance(of, items.Count);
                for (int i = 0; i < made.Length; i++) { made.SetValue(Unpack(items[i], of, unknown), i); }
                return type.IsArray ? made : Activator.CreateInstance(type, made);
            }
            return value;
        }
    }
}
