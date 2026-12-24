using HarmonyLib;

namespace NicoItemManager
{
    [HarmonyPatch(typeof(HydroponicHelper), nameof(HydroponicHelper.GetPlant))]
    internal static class SeedPlantPatch
    {
        static void Postfix(GameItem seed, ref PlantDefinition __result)
        {
            if (NicoItemManagerMod.Active == null || seed == null || __result == null) return;
            int mask = seed.ReadTagInt(SeedOverrides.Marker);
            if (mask == 0) return;

            // GetPlant returns a shared registry entry. Keep native trait calculations,
            // perennial growth and harvest callbacks on a per-query definition.
            bool Edited(string key) => SeedOverrides.Has(mask, key) && seed.IsTag(key);
            int Stat(string key, int fallback) => Edited(key) ? seed.ReadTagInt(key) : fallback;
            var plant = __result;
            __result = new PlantDefinition(plant.id, plant.displayName,
                Edited("HARVEST_ITEM_ID") ? seed.ReadTagString("HARVEST_ITEM_ID") : plant.harvestItemId,
                Stat("REQUIRED_PROGRESS", plant.requiredProgress), Stat("HARVEST_QUANTITY", plant.harvestQuantity))
            {
                waterUseRate = Stat("WATER_USE_RATE", plant.waterUseRate),
                mineralUseRate = Stat("NUTRIMENT_USE_RATE", plant.mineralUseRate),
                nutrimentLevel = Stat("REQUIRED_NUTRIMENT_LEVEL_TAG", plant.nutrimentLevel),
                nutrimentRange = Stat("REQUIRED_NUTRIMENT_RANGE_TAG", plant.nutrimentRange),
                contaminantEffect = Edited("CONTAMINANT_EFFECT_MULT") ? seed.ReadTagDouble("CONTAMINANT_EFFECT_MULT") : plant.contaminantEffect,
                startingHealth = plant.startingHealth,
                refruitProgress = plant.refruitProgress,
                returnsSeeds = plant.returnsSeeds,
                producesDurableGoods = plant.producesDurableGoods,
                innateTraits = plant.innateTraits,
                onHarvest = plant.onHarvest,
                onGrowTick = plant.onGrowTick
            };
        }
    }
}
