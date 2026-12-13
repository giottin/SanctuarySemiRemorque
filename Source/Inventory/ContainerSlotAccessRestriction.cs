namespace Sanctuary.ModularTruck
{
    using System;
    using System.Linq;
    using Eco.Gameplay.Items;
    using Eco.Shared.Localization;

    // The existing saved inventory stays visible, but only lifting transactions
    // may move its container. Self-revalidation must still work when loading saves.
    public sealed class ContainerSlotAccessRestriction : InventoryRestriction
    {
        readonly Func<SemiContainerCarrierComponent> carrier;
        public ContainerSlotAccessRestriction(Func<SemiContainerCarrierComponent> carrier) => this.carrier=carrier;
        public override int Priority => base.Priority+2;
        public override LocString Message => Localizer.DoStr("Utilisez le levage du camion pour charger ou déposer ce conteneur au sol.");
        public override RestrictionDescriptor Describe() => new RestrictionDescriptor {
            Label=Localizer.DoStr("Conteneur embarqué"),Types=CargoModuleRegistry.All.Select(d=>d.ItemType).ToArray(),IsPredictable=false
        };
        public override int MaxAccepted(Item item)
        {
            var c=this.carrier();
            if(c==null || CargoModuleRegistry.For(item)==null)return 0;
            return c.TransferInProgress ? -1 : 0;
        }
        public override int MaxAccepted(RestrictionCheckData checkData,Item item)
            => checkData.Source==checkData.Target ? -1 : this.MaxAccepted(item);
        public override int MaxPickup(RestrictionCheckData checkData,Item item,int totalMoved)
        {
            var c=this.carrier();
            return c!=null && c.TransferInProgress ? -1 : 0;
        }
    }
}
