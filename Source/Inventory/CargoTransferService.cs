namespace Sanctuary.ModularTruck
{
    using Eco.Gameplay.Items;
    using Eco.Gameplay.GameActions;
    using Eco.Gameplay.Players;

    /// <summary>Transfert natif complet : aucune reconstruction par type/quantité.
    /// Le ramassage/placement reste une opération distincte, à valider en jeu.</summary>
    internal static class CargoTransferService
    {
        public static bool TryMoveAll(Inventory source, Inventory destination, User user)
        {
            if (source == destination || source.IsEmpty) return true;
            using var pack = new GameActionPack(InventoryChangeSet.New(new[] { source, destination }, user));
            var changes = pack.GetChangeSetOrDefault<InventoryChangeSet>();
            var move = changes.MoveAllItems(source, destination, allowPartial: false);
            if (move.Result.Failed || move.PartialMove) return false;
            return pack.TryPerform(user).Success;
        }
    }
}
