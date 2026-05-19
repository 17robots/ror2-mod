using BepInEx;
using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ExamplePlugin
{
    // This is an example plugin that can be put in
    // BepInEx/plugins/ExamplePlugin/ExamplePlugin.dll to test out.
    // It's a small plugin that adds a relatively simple item to the game,
    // and gives you that item whenever you press F2.

    // This attribute specifies that we have a dependency on a given BepInEx Plugin,
    // We need the R2API ItemAPI dependency because we are using for adding our item to the game.
    // You don't need this if you're not using R2API in your plugin,
    // it's just to tell BepInEx to initialize R2API before this plugin so it's safe to use R2API.
    [BepInDependency(ItemAPI.PluginGUID)]

    // This one is because we use a .language file for language tokens
    // More info in https://risk-of-thunder.github.io/R2Wiki/Mod-Creation/Assets/Localization/
    [BepInDependency(LanguageAPI.PluginGUID)]

    // This attribute is required, and lists metadata for your plugin.
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]

    // This is the main declaration of our plugin class.
    // BepInEx searches for all classes inheriting from BaseUnityPlugin to initialize on startup.
    // BaseUnityPlugin itself inherits from MonoBehaviour,
    // so you can use this as a reference for what you can declare and use in your plugin class
    // More information in the Unity Docs: https://docs.unity3d.com/ScriptReference/MonoBehaviour.html
    public class ExamplePlugin : BaseUnityPlugin
    {
        // The Plugin GUID should be a unique ID for this plugin,
        // which is human readable (as it is used in places like the config).
        // If we see this PluginGUID as it is on thunderstore,
        // we will deprecate this mod.
        // Change the PluginAuthor and the PluginName !
        public const string PluginGUID = PluginAuthor + "." + PluginName;
        public const string PluginAuthor = "Amsuperman";
        public const string PluginName = "ItemPlayground";
        public const string PluginVersion = "1.0.0";

        // We need our item definition to persist through our functions, and therefore make it a class field.
        //private static ItemDef myItemDef;
        private static ItemDef hardenedHorn;
        private static BuffDef attrition;

        // The Awake() method is run at the very start when the game is initialized.
        public void Awake()
        {
            // Init our logging class so that we can properly log for debugging
            Log.Init(Logger);

            // Item Definition. The dummy item has been commented out--------------------------------------------------------------------------------------------------------------------
            //myItemDef = ScriptableObject.CreateInstance<ItemDef>();
            hardenedHorn = ScriptableObject.CreateInstance<ItemDef>();
            
            attrition = ScriptableObject.CreateInstance<BuffDef>();
            attrition.isDebuff = true;
            attrition.isDOT = true;
            attrition.canStack = true;
            attrition.buffColor = Color.cyan;
            attrition.iconSprite = Addressables.LoadAssetAsync<Sprite>("RoR2/base/common/buffs/desperado.png").WaitForCompletion();

            // Language Tokens, explained there https://risk-of-thunder.github.io/R2Wiki/Mod-Creation/Assets/Localization/------------------------------------
            /*
            myItemDef.name = "EXAMPLE_CLOAKONKILL_NAME";
            myItemDef.nameToken = "EXAMPLE_CLOAKONKILL_NAME";
            myItemDef.pickupToken = "EXAMPLE_CLOAKONKILL_PICKUP";
            myItemDef.descriptionToken = "EXAMPLE_CLOAKONKILL_DESC";
            myItemDef.loreToken = "EXAMPLE_CLOAKONKILL_LORE";
            */

            hardenedHorn.name = "EXAMPLE_HORN_NAME";
            hardenedHorn.nameToken = "EXAMPLE_HORN_TOKEN";
            hardenedHorn.pickupToken = "EXAMPLE_HORN_PIXKUP";
            hardenedHorn.descriptionToken = "EXAMPLE_HORN_DESC";
            hardenedHorn.loreToken = "EXAMPLE_HORN_LORE";

            // The tier determines what rarity the item is:---------------------------------------------------------------------------------------------------
            // Tier1=white, Tier2=green, Tier3=red, Lunar=Lunar, Boss=yellow, NoTier= helper items, like the tonic affliction, difficulty helpers, etc.
#pragma warning disable Publicizer001 // Accessing a member that was not originally public. Here we ignore this warning because with how this example is setup we are forced to do this.
            //myItemDef._itemTierDef = Addressables.LoadAssetAsync<ItemTierDef>("RoR2/Base/Common/Tier2Def.asset").WaitForCompletion();
            hardenedHorn._itemTierDef = Addressables.LoadAssetAsync<ItemTierDef>("RoR2/Base/Common/Tier1Def.asset").WaitForCompletion();
#pragma warning restore Publicizer001
            // Instead of loading the itemtierdef directly, you can also do this like below as a workaround
            // myItemDef.deprecatedTier = ItemTier.Tier2;

            // You can create your own icons and prefabs through assetbundles, but to keep this example plugin brief, we'll be using question marks.
            //myItemDef.pickupIconSprite = Addressables.LoadAssetAsync<Sprite>("RoR2/Base/Common/MiscIcons/texMysteryIcon.png").WaitForCompletion();
            hardenedHorn.pickupIconSprite = Addressables.LoadAssetAsync<Sprite>("RoR2/Base/Common/MiscIcons/texMysteryIcon.png").WaitForCompletion();
#pragma warning disable CS0618 // Type or member is obsolete
            //myItemDef.pickupModelPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Mystery/PickupMystery.prefab").WaitForCompletion();
            hardenedHorn.pickupModelPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Mystery/PickupMystery.prefab").WaitForCompletion();
#pragma warning restore CS0618

            // Taken by shrines, printers, etc? NoTier items use false.--------------------------------------------------------------------------------------
            //myItemDef.canRemove = true;
            hardenedHorn.canRemove = true;

            // Pickup notification, visible in inventory? NoTier items use true.-----------------------------------------------------------------------------
            //myItemDef.hidden = false;
            hardenedHorn.hidden = false;

            // You can add your own display rules here,------------------------------------------------------------------------------------------------------
            // where the first argument passed are the default display rules:
            // the ones used when no specific display rules for a character are found.
            // For this example, we are omitting them,
            // as they are quite a pain to set up without tools like https://thunderstore.io/package/KingEnderBrine/ItemDisplayPlacementHelper/
            var displayRules = new ItemDisplayRuleDict(null);

            // Then finally add it to R2API------------------------------------------------------------------------------------------------------------------
            //ItemAPI.Add(new CustomItem(myItemDef, displayRules));
            ItemAPI.Add(new CustomItem(hardenedHorn, displayRules));

            // But now we have defined an item, but it doesn't do anything yet. So we'll need to define that ourselves. Adds logic to events.----------------
            //GlobalEventManager.onCharacterDeathGlobal += GlobalEventManager_onCharacterDeathGlobal;
            RecalculateStatsAPI.GetStatCoefficients += RecalculateStatsAPI_GetStatCoefficients;
        }

        //Item effect logic----------------------------------------------------------------------------------------------------------------------------------

        //Hardened Horn damage boost
        private void RecalculateStatsAPI_GetStatCoefficients(CharacterBody sender, RecalculateStatsAPI.StatHookEventArgs args)
        {
            //Inventory exists?
            if (sender.inventory)
            {
                //Check for more than 0 items
                var hornCount = sender.inventory.GetItemCountEffective(hardenedHorn.itemIndex);
                if (hornCount > 0)
                {
                    //Adds a 7% damage multiplier per each item
                    args.damageMultAdd = 0.07f * hornCount;
                }
            }
        }

        //Cutthroat's Garb cloaking
        /*
        private void GlobalEventManager_onCharacterDeathGlobal(DamageReport report)
        {
            // If a character was killed by the world, we shouldn't do anything.
            if (!report.attacker || !report.attackerBody)
            {
                return;
            }

            var attackerCharacterBody = report.attackerBody;

            // We need an inventory to do check for our item
            if (attackerCharacterBody.inventory)
            {
                // Store the amount of our item we have
                var garbCount = attackerCharacterBody.inventory.GetItemCountEffective(myItemDef.itemIndex);
                if (garbCount > 0 &&
                    // Roll for our 50% chance.
                    Util.CheckRoll(50, attackerCharacterBody.master))
                {
                    // Since we passed all checks, we now give our attacker the cloaked buff.
                    // Note how we are scaling the buff duration depending on the number of the custom item in our inventory.
                    attackerCharacterBody.AddTimedBuff(RoR2Content.Buffs.Cloak, 3 + garbCount);
                }
            }
        }

        // The Update() method is run on every frame of the game.
        private void Update()
        {
            // This if statement checks if the player has currently pressed F2.
            if (Input.GetKeyDown(KeyCode.F2))
            {
                // Get the player body to use a position:
                var transform = PlayerCharacterMasterController.instances[0].master.GetBodyObject().transform;

                // And then drop our defined item in front of the player.

                Log.Info($"Player pressed F2. Spawning our custom item at coordinates {transform.position}");
#pragma warning disable CS0618 // Type or member is obsolete
                PickupDropletController.CreatePickupDroplet(PickupCatalog.FindPickupIndex(myItemDef.itemIndex), transform.position, transform.forward * 20f);
#pragma warning restore CS0618 // Type or member is obsolete
            }
        }
        */
    }
}
