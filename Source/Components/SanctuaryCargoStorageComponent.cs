namespace Sanctuary.ModularTruck
{
    using Eco.Gameplay.Components.Storage;
    using Eco.Core.Utils;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Shared.Serialization;
    using Eco.Shared.Localization;
    using System;
    using System.Linq;

    [Serialized, HasIcon("StorageComponent"), CreateComponentTabLoc("Storage",false)]
    public class SanctuaryCargoStorageComponent : PublicStorageComponent
    {
        public override void Initialize()
        {
            base.Initialize();
            var definition=CargoModuleRegistry.For(this.Parent);
            if(definition!=null) CargoInventoryRules.Apply(this,()=>definition.Kind,()=>{
                var tank=this.Parent.GetComponent<Eco.Gameplay.Pipes.LiquidComponents.LiquidTankComponent>();
                return tank!=null && (tank.Contents.Quantity>0 || !(tank.InputPipe?.IsDisconnected ?? true) || (tank.OutputPipe?.TotalLength ?? 0)>0);
            });
        }
        // Référence transitoire, ouverte exclusivement sous le verrou du chargeur.
        // TryPickUp natif peut alors déplacer le contenu ET le conteneur dans le même pack.
        internal Inventory LiftDestination { get; set; }
        internal bool LiftAlreadyStaged { get; set; }
        public override InventoryMoveResult TryPickup(Player player,InventoryChangeSet changes,Inventory targetInventory,bool force)
            => this.LiftAlreadyStaged ? new InventoryMoveResult(Result.Succeeded,false,0)
                : base.TryPickup(player,changes,this.LiftDestination ?? targetInventory,force);
    }

    internal static class CargoInventoryRules
    {
        internal static void NormalizeLegacyTanker(PublicStorageComponent storage)
        {
            var inventory=storage.Inventory;
            if(inventory is LimitedInventory limited) limited.EnsureStacks(SanctuarySettings.Current.TankerSlots);
            var rule=new CargoStackRestriction(()=>CargoKind.Tanker);
            var stacks=inventory.NonEmptyStacks.Select(s=>(Item:s.Item,Quantity:s.Quantity)).ToArray();
            if(!stacks.Any(s=>s.Quantity>rule.MaxAccepted(s.Item)))return;
            using(var changes=InventoryChangeSet.New(inventory))
            {
                foreach(var stack in stacks)changes.RemoveItemsUnique(stack.Item,stack.Quantity,inventory);
                foreach(var stack in stacks)changes.AddItem(stack.Item,stack.Quantity,inventory);
                if(!changes.TryApply().Success)throw new InvalidOperationException("Tanker slot migration refused; original inventory retained.");
            }
        }

        public static void Apply(PublicStorageComponent storage,Func<CargoKind> kind,Func<bool> liquid=null)
        {
            if(storage.Inventory is LimitedInventory limited) limited.EnsureStacks(SanctuarySettings.Current.SlotsFor(kind()));
            storage.Inventory.RemoveAllRestrictions(r=>r is CargoStorageRestriction || r is CargoStackRestriction);
            storage.Inventory.AddInvRestriction(new CargoStorageRestriction(kind,liquid));
            storage.Inventory.AddInvRestriction(new CargoStackRestriction(kind));
            var weights=storage.Inventory.Restrictions.OfType<WeightRestriction>().ToArray();
            if(weights.Length==0) WeightRestriction.Add(storage.Inventory,SanctuarySettings.Current.WeightFor(kind()));
            else foreach(var weight in weights) weight.SetMaxWeight(SanctuarySettings.Current.WeightFor(kind()));
            if(kind()==CargoKind.Tanker) NormalizeLegacyTanker(storage);
        }
    }
}
