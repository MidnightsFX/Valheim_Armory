// ValheimArmory
//  Adding tidbits to Valheim
// File:    ValheimArmory.cs
// Project: ValheimArmory

using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Jotunn.Entities;
using Jotunn.Managers;
using Jotunn.Utils;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
using ValheimArmory.common;
using ValheimArmory.patches;

namespace ValheimArmory
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    // Loads first when it is installed, so that this mod can add weapon parts to its forge.
    [BepInDependency(ValheimArmoryEvolution.API.PluginGUID, BepInDependency.DependencyFlags.SoftDependency)]
    [NetworkCompatibility(CompatibilityLevel.ClientMustHaveMod, VersionStrictness.Minor)]
    internal class ValheimArmory : BaseUnityPlugin
    {
        public const string PluginGUID = "MidnightsFX.ValheimArmory";
        public const string PluginName = "ValheimArmory";
        public const string PluginVersion = "1.39.0";

        internal static AssetBundle EmbeddedResourceBundle;
        CustomLocalization Localization;
        public static ManualLogSource Log;


        public void Awake()
        {
            // build the config class, and ensure defaults are available / configs ingested.
            ValConfig cfg = new ValConfig(Config);
            Log = this.Logger;
            // Load assets
            LoadAssets();

            // Build the piece & item creation classes, provide configuration for toggles and loaded resources
            // new ValheimArmoryPieces(EmbeddedResourceBundle); // not used right now
            new ValheimArmoryItems();
            // UnloadAssets();
            EvolutionParts.Add();

            // extra Modifying Weapon configurations
            PrefabManager.OnVanillaPrefabsAvailable += WeaponModifier.SetupEffects;
            PrefabManager.OnVanillaPrefabsAvailable += WeaponModifier.ModifyVanillaHammersToWarhammers;
            PrefabManager.OnVanillaPrefabsAvailable += WeaponModifier.ApplyModHammerConfig;
            PrefabManager.OnVanillaPrefabsAvailable += WeaponModifier.ModifyVanillaKnife;
            PrefabManager.OnVanillaPrefabsAvailable += WeaponModifier.ApplySledgeStance;
            PrefabManager.OnVanillaPrefabsAvailable += DualWeapons.CreateDualWeapons;
            MinimapManager.OnVanillaMapDataLoaded += WeaponModifier.ToggleVanillaFlintAxe;
            MinimapManager.OnVanillaMapDataLoaded += WeaponModifier.ToggleVanillaFlintSpear;
            PrefabManager.OnPrefabsRegistered += StatusModifiers.SyncStatusEffectsToConfig;
            ItemManager.OnItemsRegisteredFejd += UnsupportedShaders.Fix;
            ItemManager.OnItemsRegistered += UnsupportedShaders.Fix;
            ValConfig.OnChangeDebounced(ValConfig.VanillaHammersHavePrimaryAttack, WeaponModifier.OnConfigChangeModifyHammers);
            ValConfig.OnChangeDebounced(ValConfig.ModHammersHavePrimaryAttack, WeaponModifier.OnConfigChangeModifyModHammers);
            ValConfig.OnChangeDebounced(ValConfig.VanillaAbyssalKnifeBluntDamageConvert, WeaponModifier.OnConfigChangeModifyVanillaKnife);

            Assembly assembly = Assembly.GetExecutingAssembly();
            Harmony harmony = new(PluginGUID);
            harmony.PatchAll(assembly);

            ValConfig.EnableDeferredSave();
            ValConfig.SetupMainFileWatcher();
            AddLocalizations();
        }

        public void OnDestroy()
        {
            // A config write still waiting on its delay would otherwise be lost when the game closes.
            ValConfig.SavePending();
        }

        // This loads all localizations within the localization directory.
        // Localizations should be plain JSON objects with each of the two required entries being seperate eg:
        // "item_sword": "sword-name-here",
        // "item_sword_description": "sword-description-here",
        // the localization file itself should be a casematched language as defined by one of the "folder" language names from here:
        // https://valheim-modding.github.io/Jotunn/data/localization/language-list.html
        private void AddLocalizations()
        {
            Localization = LocalizationManager.Instance.GetLocalization();
            //LocalizationManager.Instance.AddLocalization(Localization);

            // Ensure localization folder exists
            var translationFolder = Path.Combine(BepInEx.Paths.ConfigPath, "ValheimArmory", "localizations");
            Directory.CreateDirectory(translationFolder);
            //SimpleJson.SimpleJson.CurrentJsonSerializerStrategy

            
            // ValheimArmory.localizations.English.json,ValheimArmory.localizations.German.json,ValheimArmory.localizations.Russian.json
            // load all localization files within the localizations directory
            foreach (string embeddedResouce in typeof(ValheimArmory).Assembly.GetManifestResourceNames())
            {
                if (!embeddedResouce.Contains("localizations")) { continue; }
                // Read the localization file
                string localization = ReadEmbeddedResourceFile(embeddedResouce);
                // since I use comments in the localization that are not valid JSON those need to be stripped
                string cleaned_localization = Regex.Replace(localization, @"\/\/.*", "");
                Dictionary<string, string> internal_localization = SimpleJson.SimpleJson.DeserializeObject<Dictionary<string, string>>(cleaned_localization);
                // Just the localization name
                var localization_name = embeddedResouce.Split('.');
                string ondiskLocalization = Path.Combine(BepInEx.Paths.ConfigPath, "ValheimArmory", "localizations", $"{localization_name[2]}.json");
                if (File.Exists(ondiskLocalization)) {
                    string cached_translation_file = File.ReadAllText(ondiskLocalization);
                    try {
                        Dictionary<string, string> cached_localization = SimpleJson.SimpleJson.DeserializeObject<Dictionary<string, string>>(cached_translation_file);
                        cached_localization = UpdateLocalizationWithMissingKeys(internal_localization, cached_localization);
                        //Logger.LogInfo($"Reading {ondiskLocalization}");
                        File.WriteAllText(ondiskLocalization, SimpleJson.SimpleJson.SerializeObject(cached_localization));
                        string updated_local_translation = File.ReadAllText(ondiskLocalization);
                        Localization.AddJsonFile(localization_name[2], updated_local_translation);
                    } catch {
                        Logger.LogWarning("Failed to update on-disk localization, it will be overwritten.");
                        File.WriteAllText(ondiskLocalization, cleaned_localization);
                        //Logger.LogInfo($"Reading {embeddedResouce}");
                        Localization.AddJsonFile(localization_name[2], cleaned_localization);
                    }
                } else {
                    File.WriteAllText(ondiskLocalization, cleaned_localization);
                    //Logger.LogInfo($"Reading {embeddedResouce}");
                    Localization.AddJsonFile(localization_name[2], cleaned_localization);
                }

                Logger.LogDebug($"Added localization: '{localization_name[2]}'");
                // Logging some characters seem to cause issues sometimes
                // if (VAConfig.EnableDebugMode.Value == true) { Logger.LogInfo($"Localization Text: {cleaned_localization}"); }
                //Localization.AddTranslation(localization_name[2], localization);
                // Localization.AddJsonFile(localization_name[2], cleaned_localization);
            }
        }

        private Dictionary<string, string> UpdateLocalizationWithMissingKeys(Dictionary<string, string> internal_localization, Dictionary<string, string> cached_localization) {
            if (internal_localization.Keys != cached_localization.Keys)
            {
                List<string> extra_keys = cached_localization.Keys.ToList();
                foreach (KeyValuePair<string, string> entry in internal_localization)
                {
                    extra_keys.Remove(entry.Key);
                    if (!cached_localization.ContainsKey(entry.Key))
                    {
                        Logger.LogDebug($"Adding missing localization key {entry.Key}");
                        cached_localization.Add(entry.Key, entry.Value);
                    }
                }
                if (extra_keys.Count > 0)
                {
                    Logger.LogDebug($"Removing extra keys {string.Join(",", extra_keys)}.");
                    foreach (string key in extra_keys)
                    {
                        cached_localization.Remove(key);
                    }
                }
            }
            return cached_localization;
        }

        private void LoadAssets()
        {
            if (ValConfig.EnableDebugMode.Value == true)
            {
                Logger.LogInfo($"Embedded resources: {string.Join(",", typeof(ValheimArmory).Assembly.GetManifestResourceNames())}");
            }
            EmbeddedResourceBundle = AssetUtils.LoadAssetBundleFromResources("ValheimArmory.AssetsEmbedded.vabundle", typeof(ValheimArmory).Assembly);

            if (ValConfig.EnableDebugMode.Value == true)
            {
                Logger.LogInfo($"Asset Names: {string.Join(",", EmbeddedResourceBundle.GetAllAssetNames())}");
            }
        }

        private void UnloadAssets()
        {
            EmbeddedResourceBundle.Unload(false);
        }

        // This reads an embedded file resouce name, these are all resouces packed into the DLL
        // they all have a format following this:
        // ValheimArmory.localizations.English.json
        private string ReadEmbeddedResourceFile(string filename)
        {
            using (var stream = typeof(ValheimArmory).Assembly.GetManifestResourceStream(filename))
            {
                using (var reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }

    }
}