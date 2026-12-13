namespace Sanctuary.ModularTruck
{
    using Eco.Gameplay.Items;
    using Eco.Shared.Localization;
    // Une réduction de capacité ne détruit jamais les anciennes piles : sortie autorisée, ajout refusé.
    public sealed class CargoRecoveryRestriction : InventoryRestriction
    {
        public override LocString Message => Localizer.DoStr("Capacité réduite par configuration : videz ce stockage avant toute nouvelle entrée.");
        public override int MaxAccepted(Item item)=>0;
    }
}
