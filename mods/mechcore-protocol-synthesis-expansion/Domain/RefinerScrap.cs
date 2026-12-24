using MechcoreProtocol.SynthesisExpansion.Definitions;
using Nicokobo.ContentInterop;

namespace MechcoreProtocol.SynthesisExpansion.Domain;

internal static class RefinerScrap
{
    private const string Block = "compacted_scrap_metal";
    private const string CountTag = "COMPACTED_MATERIAL_COUNT_INT";

    internal static int Units(GameItem item)
    {
        if (item.identifier == "scrap_metal") return item.unitCount;
        if (item.identifier != Block || item.unitCount != 1 || !item.IsTag("COMPACTED_MATERIAL_TAG")) return 0;
        int count = item.GetTagReadonly(CountTag).GetInt();
        return count is >= 1 and <= 20 ? count : 0;
    }

    // Smelting has at most one rule each for ore and scrap. Only the last
    // selected block can be partial; Forge removes whole blocks as single items.
    internal static List<BatchInput>? Select(GameGridInventory input, RecipeDefinition recipe, out BatchInput? partialBlock)
    {
        partialBlock = null;
        var takes = new List<BatchInput>();
        foreach (var rule in recipe.ItemInputs)
        {
            int remaining = rule.Amount;
            foreach (var item in input.childItems)
            {
                if (!SynthesisIngredients.Matches(item, rule, recipe.OutputRule)) continue;
                int available = item.identifier == Block ? Units(item) : item.unitCount;
                int count = Math.Min(available, remaining);
                if (count <= 0) continue;
                if (item.identifier == Block && count < available)
                    partialBlock = new BatchInput(item, count, available);
                else
                    takes.Add(new BatchInput(item, item.identifier == Block ? 1 : count, item.unitCount));
                remaining -= count;
                if (remaining == 0) break;
            }
            if (remaining != 0) return null;
        }
        return takes;
    }

    internal static bool RunWithPartialBlock(BatchInput take, Func<bool> run)
    {
        var block = take.Item;
        long original = block.unitValue;
        int remaining = take.Before - take.Count;
        bool committed = false;
        try
        {
            // Match vanilla's per-unit integer division, leaving any remainder in the block.
            for (int count = take.Before; count > remaining; count--)
                block.unitValue -= block.unitValue / count;
            block.ModifyTag(CountTag, tag => tag.SetInt(remaining));
            block.Validate();
            if (Units(block) != remaining) throw new InvalidOperationException("Scrap block debit mismatch");
            committed = run();
            return committed;
        }
        finally
        {
            if (!committed)
            {
                block.unitValue = original;
                block.ModifyTag(CountTag, tag => tag.SetInt(take.Before));
                block.Validate();
            }
        }
    }
}
