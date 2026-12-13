namespace Sanctuary.ModularTruck
{
    using System.Linq;
    using Eco.Core.Controller;
    using Eco.Gameplay.Aliases;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Shared.Serialization;

    [Serialized]
    public sealed class CargoConsumerPermissions
    {
        [Serialized] public IAlias[] Consumers { get; set; }
    }

    // Les droits fonciers restent ceux de la parcelle d'arrivée. La liste propre
    // au stockage est conservée via le mécanisme IPersistentData natif d'Eco.
    [Serialized, NoIcon]
    public sealed class SanctuaryCargoPermissionsComponent : WorldObjectComponent, IPersistentData
    {
        CargoConsumerPermissions pending;
        public object PersistentData
        {
            get => this.pending ?? new CargoConsumerPermissions { Consumers=this.Parent?.GetComponent<PropertyAuthComponent>()?.UsersWithConsumerAccess.CurrentSelection.ToArray() ?? System.Array.Empty<IAlias>() };
            set { this.pending=value as CargoConsumerPermissions; this.Restore(); }
        }
        public override void Initialize() { base.Initialize(); this.Restore(); }
        void Restore()
        {
            var auth=this.Parent?.GetComponent<PropertyAuthComponent>();
            if(this.pending==null || auth==null) return;
            auth.UsersWithConsumerAccess.Clear();
            foreach(var alias in this.pending.Consumers ?? System.Array.Empty<IAlias>()) if(alias!=null) auth.UsersWithConsumerAccess.Add(alias);
            this.pending=null;
        }
    }
}
