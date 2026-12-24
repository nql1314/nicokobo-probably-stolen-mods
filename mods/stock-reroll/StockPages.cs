using System;
using System.Collections.Generic;
using System.Linq;
using StockCleanup = Nicokobo.ModUtilities.ItemGraphCleanup;

namespace StockReroll
{
    // 100-Rev13 lacks stock pages. Bind the newer public game operations only
    // when present so the same Mod can still load on the previous release.
    internal sealed class StockPages
    {
        static readonly Type PageHelper = ModReflect.FindType("StockPageHelper");
        static readonly Func<StoreClient, List<GameItem>> GetHeld = PageHelper == null
            ? null : ModReflect.StaticMethod<Func<StoreClient, List<GameItem>>>(PageHelper, "GetHeldItems");
        static readonly Func<StoreClient, int> GetPageCount = PageHelper == null
            ? null : ModReflect.StaticMethod<Func<StoreClient, int>>(PageHelper, "GetPageCount");
        static readonly Action Clear = PageHelper == null
            ? null : ModReflect.StaticMethod<Action>(PageHelper, "Clear");

        internal static bool HasMultiplePages(StoreClient client) =>
            client != null && GetPageCount != null && GetPageCount(client) > 1;

        readonly StoreClient client;
        readonly Predicate<GameItem> keep;
        readonly IReadOnlyList<GameItem> original;
        readonly HashSet<GameItem> originalReferences;
        readonly List<(GameInventory Page, GameItem Item)> detached = new List<(GameInventory, GameItem)>();

        internal StockPages(StoreClient client, Predicate<GameItem> keep = null)
        {
            this.client = client;
            this.keep = keep;
            original = ReadHeld();
            originalReferences = new HashSet<GameItem>(original);
            OldCount = original.Count(ShouldReroll);
        }

        internal int OldCount { get; }
        internal int NewCount => ReadHeld().Count(ShouldReroll);
        // A detached sole page can be dropped by native generation. Refuse that
        // layout before mutation so original items always have a native page to return to.
        internal bool CanDetach => OldCount == 0 || GetPageCount(client) > 1;

        bool ShouldReroll(GameItem item) => !GeneralHelper.IsItemOwned(item) && (keep == null || !keep(item));

        IReadOnlyList<GameItem> ReadHeld() =>
            client == null || GetHeld == null ? (IReadOnlyList<GameItem>)Array.Empty<GameItem>() : GetHeld(client);

        internal bool Detach()
        {
            foreach (GameItem item in original)
            {
                if (!ShouldReroll(item))
                    continue;
                GameInventory page = item.parentInventory;
                if (page == null || !StockRerollMod.DetachItem(page, item))
                    return false;
                detached.Add((page, item));
            }
            return true;
        }

        internal void Commit()
        {
            StockCleanup.Destroy(detached.Select(entry => entry.Item).ToList());
            ClearIfEmpty();
        }

        internal void Rollback()
        {
            var held = ReadHeld();
            foreach (GameItem item in held)
                if (!originalReferences.Contains(item))
                    StockCleanup.Destroy(item);
            // Reattach to the same inventory at the item's unchanged coordinates.
            // Placing through the stock helper could merge or destroy an original item.
            foreach (var entry in detached)
                if (entry.Item.parentInventory == null && !entry.Page.UncheckedAccept(entry.Item))
                    throw new InvalidOperationException("Could not restore detached stock to its original page.");
            ClearIfEmpty();
        }

        void ClearIfEmpty()
        {
            if (client != null && GetPageCount != null && GetPageCount(client) > 0 && ReadHeld().Count == 0)
                Clear();
        }
    }
}
