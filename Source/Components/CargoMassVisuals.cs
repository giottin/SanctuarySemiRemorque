namespace Sanctuary.ModularTruck
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Eco.Gameplay.Items;
    using Eco.Core.Controller;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Objects;
    using Eco.Shared.Serialization;
    using Eco.Shared.Math;
    using Eco.Shared.Utils;
    using Eco.World.Blocks;

    internal static class CargoMassVisuals
    {
        public const int Cells=20;
        public static readonly Vector3i Dimensions=new Vector3i(2,2,5);
        public static float Grams(Inventory inventory) => inventory.NonEmptyStacks.Sum(s=>s.Weight)*ItemModifiers.WeightModifier;
        public static void UpdateBlocks(WorldObject obj,Inventory inventory,CargoKind kind,string name=null)
        {
            var stockpile=obj.GetComponent<StockpileComponent>(name);
            if(stockpile?.BlockTypes==null || stockpile.BlockTypes.Length!=Cells)return;
            var items=inventory.NonEmptyStacks.GroupBy(s=>s.Item.Type)
                .Select(g=>new {Item=g.First().Item,Mass=g.Sum(s=>s.Weight)*ItemModifiers.WeightModifier}).Where(g=>g.Mass>0).ToArray();
            float total=items.Sum(g=>g.Mass);
            int filled=kind==CargoKind.Tanker?0:Math.Clamp((int)Math.Ceiling(total/SanctuarySettings.Current.WeightFor(kind)*Cells),0,Cells);
            var changed=new HashSet<Vector3i>();
            for(int cell=0;cell<Cells;cell++)
            {
                int x=cell%2,z=(cell%10)/2,y=cell/10;
                int index=ArrayUtils.Index(Dimensions,x,y,z);
                Type block=null;
                if(cell<filled && items.Length>0)
                {
                    float cursor=(cell+.5f)*total/filled,sum=0;
                    var selected=items[items.Length-1].Item;
                    foreach(var item in items) { sum+=item.Mass;if(cursor<=sum){selected=item.Item;break;} }
                    block=selected is BlockItem b && !b.DisplayCrate && b.BlockTypes.Length>0 ? b.BlockTypes[b.BlockTypes.Length-1] : typeof(StockpileCrateBlock);
                }
                if(stockpile.BlockTypes[index]!=block) {stockpile.BlockTypes[index]=block;changed.Add(new Vector3i(x,y,z));}
            }
            // Uses the native ModularStockpileComponent synchronization and native client block models.
            if(changed.Count>0)stockpile.OnBlocksChanged.Invoke(changed);
        }
    }

    [Serialized,NoIcon]
    public sealed class CargoMassVisualComponent : WorldObjectComponent
    {
        bool updating;
        public override void Initialize()
        {
            base.Initialize();
            this.Parent.GetComponent<StockpileComponent>().OnBlocksChanged.Add(_=>this.Refresh());
            this.Refresh();
        }
        // Inventory changes and native block rebuilds both reach the callback above.
        void Refresh()
        {
            if(this.updating)return;
            var definition=CargoModuleRegistry.For(this.Parent);
            var storage=this.Parent.GetComponent<PublicStorageComponent>();
            if(definition==null || storage==null)return;
            try {this.updating=true;CargoMassVisuals.UpdateBlocks(this.Parent,storage.Inventory,definition.Kind);}
            finally {this.updating=false;}
        }
    }
}
