namespace Sanctuary.ModularTruck
{
    using System;
    using System.Linq;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Shared.Serialization;

    [Serialized] public enum CargoKind { Universal, Mining, Logging, Refrigerated, Tanker }

    public sealed class CargoModuleDefinition
    {
        public CargoKind Kind { get; }
        public string Id { get; }
        public Type ItemType { get; }
        public Type ObjectType { get; }
        public int Slots => SanctuarySettings.Current.SlotsFor(this.Kind);
        public float ShelfLife => this.Kind==CargoKind.Refrigerated ? SanctuarySettings.Current.RefrigeratedShelfLifeMultiplier : 1f;
        public string VisualState => "SanctuaryCargo" + this.Kind;
        public CargoModuleDefinition(CargoKind kind, string id, Type item, Type obj, int slots, float shelfLife = 1f)
        { this.Kind=kind; this.Id=id; this.ItemType=item; this.ObjectType=obj; }
    }

    public static class CargoModuleRegistry
    {
        public static readonly CargoModuleDefinition[] All = {
            new(CargoKind.Universal,"sanctuary.universal.v1",typeof(SanctuaryUniversalContainerItem),typeof(SanctuaryUniversalContainerObject),40),
            new(CargoKind.Mining,"sanctuary.mining.v1",typeof(SanctuaryMiningContainerItem),typeof(SanctuaryMiningContainerObject),80),
            new(CargoKind.Logging,"sanctuary.logging.v1",typeof(SanctuaryLoggingContainerItem),typeof(SanctuaryLoggingContainerObject),80),
            new(CargoKind.Refrigerated,"sanctuary.refrigerated.v1",typeof(SanctuaryRefrigeratedContainerItem),typeof(SanctuaryRefrigeratedContainerObject),80,1.9f),
            new(CargoKind.Tanker,"sanctuary.tanker.v1",typeof(SanctuaryTankerContainerItem),typeof(SanctuaryTankerContainerObject),1)
        };
        public static CargoModuleDefinition Get(CargoKind kind) => All.First(d=>d.Kind==kind);
        public static CargoModuleDefinition For(Item item) => item==null ? null : All.FirstOrDefault(d=>d.ItemType==item.Type);
        public static CargoModuleDefinition For(WorldObject obj) => obj==null ? null : All.FirstOrDefault(d=>d.ObjectType==obj.GetType());
    }
}
