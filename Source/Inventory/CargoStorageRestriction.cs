namespace Sanctuary.ModularTruck
{
    using System;
    using System.Linq;
    using Eco.Core.Items;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Pipes;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;

    public sealed class CargoStorageRestriction : InventoryRestriction
    {
        readonly Func<CargoKind> kind;
        readonly Func<bool> liquidOrConnected;
        public CargoStorageRestriction(Func<CargoKind> kind,Func<bool> liquidOrConnected=null) { this.kind=kind; this.liquidOrConnected=liquidOrConnected; }
        public override LocString Message => Localizer.DoStr("Marchandise incompatible avec ce stockage Sanctuary.");
        public override RestrictionDescriptor Describe() => new RestrictionDescriptor {
            Label=Localizer.DoStr(this.kind().ToString()),
            Types=Item.AllItemsIncludingHidden.Where(item=>this.MaxAccepted(item)!=0).Select(item=>item.Type).ToArray(),
            IsPredictable=this.kind()!=CargoKind.Tanker
        };
        public override int MaxAccepted(Item item)
        {
            if (item == null || item is VehicleToolItem || CargoModuleRegistry.For(item)!=null) return 0;
            // Dirt also implements the pipe-output interface in vanilla (waste systems).
            // It is still a solid mining load and must precede the fluid exclusion.
            if(this.kind()==CargoKind.Mining && (item is SandItem || item is DirtItem || item is ClayItem || item is PeatItem))return -1;
            if(item is ICanExitFromPipe)return 0;
            if (item is WorldObjectItem && item is IPersistentData data && data.PersistentData != null) return 0;
            var tags=item.Tags().Select(t=>t.Name);
            return this.kind() switch {
                CargoKind.Mining => item is SandItem || item is DirtItem || item is ClayItem || item is PeatItem
                    || tags.Intersect(SanctuarySettings.Current.MiningTags).Any() ? -1 : 0,
                CargoKind.Logging => tags.Intersect(SanctuarySettings.Current.LoggingTags).Any() && !tags.Intersect(SanctuarySettings.Current.LoggingExcludedTags).Any() ? -1 : 0,
                CargoKind.Refrigerated => item is FoodItem || item is ColoredFlowerItem || item is PlantFibersItem || item is CottonBollItem || item is FlaxStemItem || item is KelpItem || tags.Contains("Crop") ? -1 : 0,
                CargoKind.Tanker => tags.Contains("Liquid Fuel") && !(this.liquidOrConnected?.Invoke() ?? false) ? -1 : 0,
                _ => tags.Contains("Liquid Fuel") ? 0 : -1
            };
        }
    }

    public sealed class CargoStackRestriction : StackLimitRestriction
    {
        readonly Func<CargoKind> kind;
        public CargoStackRestriction(Func<CargoKind> kind) : base(1,true) => this.kind=kind;
        protected override int GetMaxItemsOverrider(Item item) => this.kind()==CargoKind.Tanker
            ? Math.Max(1,item.Weight>0 ? (int)Math.Ceiling(SanctuarySettings.Current.WeightFor(CargoKind.Tanker)/(double)SanctuarySettings.Current.TankerSlots/item.Weight) : item.MaxStackSize)
            : Math.Max((int)Math.Ceiling(item.MaxStackSize*SanctuarySettings.Current.StackMultiplier),
                item.Weight>0 ? (int)Math.Ceiling(SanctuarySettings.Current.WeightFor(this.kind())/(double)SanctuarySettings.Current.SlotsFor(this.kind())/item.Weight) : item.MaxStackSize);
    }
}
