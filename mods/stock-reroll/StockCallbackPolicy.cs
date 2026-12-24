using System;
using System.Collections.Generic;

namespace StockReroll
{
    // Native supply callbacks reviewed for 0.46D, 1.0.1.2, 1.0.1.5 and 1.0.2.2 (27617545).
    // The exact compiler-generated identities differ between these builds. Do not
    // approve a whole client family: its other actions can spend cash, leave,
    // change visit counters, grant rewards or advance a tutorial.
    internal static class StockCallbackPolicy
    {
        static class GameVersion
        {
            internal static readonly bool Uses101Callbacks = ModReflect.FindType("ModGameVersion") != null
                && ModReflect.StaticMethod<Func<string, bool>>(typeof(ModHelper), "IsGameVersionAtLeast")("1.0.1");
            internal static readonly bool Uses102Callbacks = ModReflect.FindType("ModGameVersion") != null
                && ModReflect.StaticMethod<Func<string, bool>>(typeof(ModHelper), "IsGameVersionAtLeast")("1.0.2");
        }

        static readonly HashSet<string> SupplyCallbacks = CreateCallbacks(beta: true, release102: true);
        static readonly HashSet<string> LegacySupplyCallbacks = CreateCallbacks(beta: false, release102: false);
        static readonly HashSet<string> Release101SupplyCallbacks = CreateCallbacks(beta: true, release102: false);

        internal static bool IsSupply(string declaringType, string method)
        {
            var set = GameVersion.Uses102Callbacks
                ? SupplyCallbacks
                : GameVersion.Uses101Callbacks ? Release101SupplyCallbacks : LegacySupplyCallbacks;
            return declaringType != null && method != null && set.Contains(declaringType + "." + method);
        }

        static HashSet<string> CreateCallbacks(bool beta, bool release102)
        {
            var callbacks = new HashSet<string>(StringComparer.Ordinal);
            string Lambda(string factory, int legacy, int current, int action = 0) =>
                $"<{factory}>b__{(beta ? current : legacy)}_{action}";
            string Closure(string type, int legacy, int current) =>
                $"{type}+<>c__DisplayClass{(beta ? current : legacy)}_0";

            Add(callbacks, "StoreClientList+<>c",
                "<CreateJunker>b__19_0", "<CreateFarmerClientStandard>b__21_0",
                "<CreateStampSeller>b__22_0", "<CreateInventor>b__23_0",
                Lambda("CreateInventorStorage", 39, 42), Lambda("CreateShadyPharmacist", 42, 45),
                Lambda("CreateScrapper", 43, 46), Lambda("CreateMiner", 46, 54),
                Lambda("CreateThief", 56, 64), Lambda("CreatePettyThief", 57, 65),
                Lambda("CreateFoodThief", 58, 66), Lambda("CreateSupplier", 61, 69),
                Lambda("CreateSupplierIntro", 62, 70), Lambda("CreateWaterSeller", 63, 71),
                Lambda("CreateScavBlood", 68, 76), Lambda("CreateGunsmith", 73, 81),
                Lambda("CreateLowerLevelRareMerchant", 74, 82), Lambda("CreateRareLowerLevelChemist", 75, 83),
                Lambda("CreateSecSurplusMerchant", 76, 84), Lambda("CreateBrokeUpperLevel", 79, 87),
                Lambda("CreateLotteryRep", 86, 94, 2), Lambda("CreateLotteryRep", 86, 94, 3));
            Add(callbacks, "StoreClientList+<>c__DisplayClass20_0", "<CreateJunkerSellOnly>b__0");
            Add(callbacks, Closure("StoreClientList", 45, 53), "<CreateLowerLevelChemist>b__0");
            Add(callbacks, Closure("StoreClientList", 49, 57), "<CreateScavGeneral>b__0");
            Add(callbacks, Closure("StoreClientList", 51, 59), "<CreateScavCrate>b__0");
            Add(callbacks, Closure("StoreClientList", 54, 62), "<CreateInsScav>b__0");
            if (beta) Add(callbacks, "StoreClientList+<>c", "<CreateRuinedMachineScav>b__51_0");
            Add(callbacks, "StoreClientListAppraisal+<>c", "<CreateAppraisal1>b__0_0", "<CreateAppraisalRandom>b__3_0");
            Add(callbacks, "StoreClientListBarter+<>c", "<CreateAddictBlood>b__3_0", "<CreateScavBarter>b__4_0");
            Add(callbacks, "StoreClientListBarter+<>c__DisplayClass6_0", "<CreateLowerLevelChemistBarter>b__0");
            Add(callbacks, "StoreClientListCartel+<>c", Lambda("CreateShadyFarmer", 20, 22));
            Add(callbacks, "StoreClientListEvent+<>c",
                "<CreateIceMiner>b__2_0", "<CreateScavengerHouseholdClient>b__8_0",
                "<CreatePanicBuyerClient>b__11_0", "<CreateCorporateBuyerClient>b__13_0",
                "<CreateGenericWaterBuyer>b__14_0", "<CreateFarmerSeedClient>b__21_0",
                "<CreateClinicVolunteerClient>b__27_0");
            Add(callbacks, "StoreClientListGun+<>c",
                Lambda("CreateLLGunSeller", 28, 55), Lambda("CreateMercGunSeller", 29, 56), Lambda("CreateULGunSeller", 30, 57));
            Add(callbacks, "StoreClientListMinor+<>c",
                "<CreateNurse1>b__5_0", "<CreateScavWater>b__7_0", "<CreateScavHaul>b__8_0",
                "<CreateSalvagePilot>b__14_0", "<CreateOldScav>b__17_0", "<CreateFarmerMinor>b__19_0",
                "<CreatePeatClient>b__21_0", "<CreateConspiracyClient>b__22_0", "<CreateRadioactiveWasteCustomer>b__24_0");
            Add(callbacks, "StoreClientListRev+<>c", "<CreateRevRaider>b__0_0", "<CreateRevQuartermaster>b__1_0");
            Add(callbacks, "StoreClientListSpec+<>c",
                Lambda("CreateRetiredGunsmith", 2, 23), Lambda("CreateRetiredFarmer", 3, 24), Lambda("CreateRetiredRancher", 7, 27),
                Lambda("CreateRetiredWaterMerchant", 8, 28), Lambda("CreateRetiredWinemaker", 9, 29),
                Lambda("CreateRetiredJunker", 10, 30), Lambda("CreateRetiredChemist", 12, 32),
                Lambda("CreateRetiredAquafarmer", 6, 26), Lambda("CreateScalper", 15, 35, 1));
            // Build 27316719 renumbered these sale actions. Keep both exact sets
            // for 1.0.1; the junker intro and scalper's first-visit action are separate.
            if (beta)
                Add(callbacks, "StoreClientListSpec+<>c",
                    "<CreateRetiredGunsmith>b__29_0", "<CreateRetiredFarmer>b__32_0",
                    "<CreateRetiredAquafarmer>b__34_0", "<CreateRetiredRancher>b__35_0",
                    "<CreateRetiredWaterMerchant>b__36_0", "<CreateRetiredWinemaker>b__37_0",
                    "<CreateRetiredJunker>b__38_0", "<CreateRetiredChemist>b__40_0",
                    "<CreateScalper>b__43_1");
            Add(callbacks, "StoreClientListSurplus+<>c",
                "<CreateFoodSurplusClient>b__0_0", "<CreateFoodSurplusClient>b__0_1",
                "<CreateMedicalSurplusClient>b__1_0", "<CreateMedicalSurplusClient>b__1_1",
                "<CreateSubstanceSurplusClient>b__2_0", "<CreateSubstanceSurplusClient>b__2_1",
                "<CreateWeaponArmorSurplusClient>b__3_0", "<CreateWeaponArmorSurplusClient>b__3_1",
                "<CreateMaterialSurplusClient>b__4_0", "<CreateMaterialSurplusClient>b__4_1");
            Add(callbacks, "StoreClientListSupplier+<>c",
                "<CreateCourrierBeer>b__0_0", "<CreateCourrierMining>b__2_0",
                "<CreateCourrierChem>b__4_0", "<CreateCourrierPharma>b__6_0",
                release102 ? "<CreateHypertechSmuggler>b__43_0" : Lambda("CreateHypertechSmuggler", 32, 42));
            Add(callbacks, Closure("StoreClientListSupplier", 16, 25), "<CreateScavGenericSeller>b__0");
            Add(callbacks, Closure("StoreClientListSupplier", 27, 37), "<CreateThiefGenericSeller>b__0");
            Add(callbacks, "StoreClientListTier+<>c",
                "<CreateWaterScavenger>b__10_0", "<CreateThirstySpacer>b__11_0", "<CreateHydrationSeeker>b__12_0",
                "<CreateWaterShopper>b__13_0", "<CreateWaterStockPiler>b__14_0");
            Add(callbacks, "StoreClientListWanted+<>c",
                "<CreateWanted1>b__2_1", "<CreateWanted2>b__7_1", "<CreateWanted6>b__31_0", "<CreateWanted7>b__41_2",
                "<CreateWanted1Return>b__5_0", "<CreateWanted2Return>b__9_0");
            Add(callbacks, "StoreClientListWater+<>c",
                "<CreateWaterCompany>b__1_0", "<CreateWaterSellScav>b__2_0", "<CreateDishonestWaterSellScav>b__3_0",
                "<SetHonestWaterSellerDialog>b__5_0", "<SetHonestWaterSellerDialog>b__5_1");
            Add(callbacks, "StoreClientUniqueList+<>c",
                "<CreateGeorgioIntro>b__0_0", "<CreateGeorgioIntro2>b__1_0", "<CreateGeorgio2>b__4_0",
                "<CreateGeorgio3>b__5_0", "<CreateGeorgio4>b__6_0",
                release102 ? "<UniqueEvidenceSeller>b__41_0" : "<UniqueEvidenceSeller>b__40_0",
                release102 ? "<CreateLunCriminel>b__44_0" : "<CreateLunCriminel>b__43_0",
                release102 ? "<CreateOfficerLunSurplus>b__46_0" : "<CreateOfficerLunSurplus>b__45_0",
                release102 ? "<Eleanor3>b__51_0" : "<Eleanor3>b__50_0",
                release102 ? "<Eleanor5>b__54_0" : "<Eleanor5>b__53_0",
                release102 ? "<LandlordWholesale>b__89_0" : "<LandlordWholesale>b__88_0",
                "<CreateGeorgioLuckSale>b__8_0",
                release102 ? "<Nellis3>b__87_0" : "<Nellis3>b__86_0",
                release102 ? "<GrandpaCheng3>b__93_0" : "<GrandpaCheng3>b__92_0");
            return callbacks;
        }

        static void Add(HashSet<string> callbacks, string type, params string[] methods)
        {
            foreach (string method in methods)
                callbacks.Add(type + "." + method);
        }
    }
}
