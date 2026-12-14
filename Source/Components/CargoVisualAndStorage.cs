namespace Sanctuary.ModularTruck
{
    using System;
    using System.Linq;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Shared.Serialization;

    public partial class SemiContainerCarrierComponent
    {
        bool? lastVisualCarrying;
        CargoKind? lastVisualKind;
        [Serialized] public CargoKind ActiveKind { get; set; }
        public CargoKind CurrentKind => CargoModuleRegistry.For(this.carrySlot?.Inventory.NonEmptyStacks.FirstOrDefault()?.Item)?.Kind ?? this.ActiveKind;

        void ConfigureCargo(CargoKind kind)
        {
            var definition=CargoModuleRegistry.Get(kind);
            var inventory=this.cargo.Inventory as LimitedInventory;
            if (inventory==null) throw new InvalidOperationException("Inventaire limité Eco attendu.");
            if (!inventory.IsEmpty && kind!=this.ActiveKind) throw new InvalidOperationException("Vider le stockage avant tout changement de type.");
            inventory.EnsureStacks(definition.Slots);
            if (!inventory.ShrinkTo(definition.Slots)) throw new InvalidOperationException("Réduction de capacité refusée ; contenu conservé.");
            this.ActiveKind=kind;
            CargoInventoryRules.Apply(this.cargo,()=>this.CurrentKind,()=>this.CarriedLiters>0);
            this.cargo.ShelfLifeMultiplier=definition.ShelfLife;
            this.cargo.Storage.ShelfLifeMultiplier=definition.ShelfLife;
            Inventory.InventoryEffectsChanged.Invoke(this.cargo.Storage);
        }

        void SyncCargoVisuals()
        {
            this.lastVisualCarrying=this.IsCarrying;
            this.lastVisualKind=this.CurrentKind;
            // Saved inventories are restored after component initialization. A
            // loaded mesh must also restore its anchor's Loaded animation pose.
            if(!this.LiftInProgress)this.SetLiftRestPose();
            // Hide both empty transport inventories; retain access to orphaned
            // goods if a recovery is ever needed. Fuel is a separate component.
            this.carrySlot.HiddenFromUI=!this.IsCarrying;
            this.cargo.HiddenFromUI=!this.IsCarrying && this.cargo.Inventory.IsEmpty && this.CarriedLiters<=0;
            this.SyncMountedCollisions();
            // L'ancien état reste faux : chaque stockage possède maintenant son propre visuel.
            this.Parent.SetAnimatedState(ContainerVisualState,false);
            foreach(var definition in CargoModuleRegistry.All)
                this.Parent.SetAnimatedState(definition.VisualState,this.IsCarrying && this.CurrentKind==definition.Kind);
            float fraction=(this.CarriedLiters>0 ? SanctuaryTankerVisualComponent.LiquidGrams(this.CarriedLiquid,this.CarriedLiters) : CargoMassVisuals.Grams(this.cargo.Inventory))/SanctuarySettings.Current.WeightFor(CargoKind.Tanker);
            SanctuaryTankerVisualComponent.SetLevels(this.Parent,this.IsCarrying && this.CurrentKind==CargoKind.Tanker ? fraction : 0);
            CargoMassVisuals.UpdateBlocks(this.Parent,this.cargo.Inventory,this.IsCarrying ? this.CurrentKind : CargoKind.Tanker,nameof(SemiContainerLoaderItem));
            this.RefreshVehiclePaintForCargo();
        }
    }
}
