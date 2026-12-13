namespace Sanctuary.ModularTruck
{
    using System;
    using System.Linq;
    using Eco.Core.Controller;
    using Eco.Core.Items;
    using Eco.Core.Utils;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Shared.Serialization;
    using Eco.Shared.Math;
    using Eco.Gameplay.Placement;
    using Eco.World;
    using Vector3=System.Numerics.Vector3;
    using Eco.Gameplay.Utils;

    [Serialized, NoIcon]
    public class SanctuaryTankerSealComponent : WorldObjectComponent, IPickupConfirmationComponent
    {
        public Result CanPickup() => SanctuaryTankerVisualComponent.Liters(this.Parent.GetComponent<LiquidTankComponent>())>0
            ? Result.FailLoc($"La citerne contient du liquide. Utilisez le camion ou videz-la avant ramassage.") : Result.Succeeded;
    }

    [Serialized, NoIcon]
    public class SanctuaryTankerVisualComponent : WorldObjectComponent
    {
        public override void Initialize()
        {
            base.Initialize();
            var contents=this.Parent.GetComponent<LiquidTankComponent>().Contents;
            contents.SubscribeAndCall(nameof(ItemStack.FractionalQuantity),this.OnContentsChanged);
            contents.Subscribe(nameof(ItemStack.Quantity),this.OnContentsChanged);
            this.Parent.GetComponent<PublicStorageComponent>().Inventory.OnChanged.Add(_=>this.OnContentsChanged());
        }
        void OnContentsChanged()
        {
            var tank=this.Parent.GetComponent<LiquidTankComponent>();
            var inventory=this.Parent.GetComponent<PublicStorageComponent>().Inventory;
            bool packaged=!inventory.IsEmpty;
            float rate=packaged ? 0f : 3f;
            tank.Configure(SanctuarySettings.Current.TankerCapacityLiters*1000,rate,rate,BlockOccupancyType.InputPort,BlockOccupancyType.OutputPort);
            if(tank.InputPipe!=null) { tank.InputPipe.MaxFlowRate=rate; tank.OutputPipe.MaxFlowRate=rate; tank.LateTick(); }
            SetLevels(this.Parent,(packaged ? CargoMassVisuals.Grams(inventory) : LiquidGrams(tank.Contents.Item,Liters(tank)))/SanctuarySettings.Current.WeightFor(CargoKind.Tanker));
        }
        internal static float Liters(LiquidTankComponent tank) => tank.Contents.Item!=null && tank.Contents.Quantity>0 ? tank.Contents.FractionalQuantity : 0f;
        internal static float LiquidGrams(Item item,float liters) => liters*Math.Max(1000,(item?.Weight ?? 0)*1000);
        internal static void SetLevels(WorldObject obj,float fraction)
        {
            for(int level=1;level<=4;level++) obj.SetAnimatedState("SanctuaryTank"+(level*25),fraction>=(level==1 ? .000001f : level==4 ? .995f : (level-1)/3f));
        }
    }

    public partial class SemiContainerCarrierComponent
    {
        internal static bool TryFindTankerSetdown(WorldObjectItem item,Vector3 requested,Quaternion heading,out Vector3 position,out Quaternion rotation)
        {
            var forward=heading.RotateVector(new Vector3(0,0,1));
            float yaw=MathF.Round(MathF.Atan2(forward.X,forward.Z)/(MathF.PI/2))*(MathF.PI/2);
            rotation=new Quaternion(0,MathF.Sin(yaw/2),0,MathF.Cos(yaw/2));
            var anchor=new Vector3(MathF.Floor(requested.X)+.5f,MathF.Floor(requested.Y),MathF.Floor(requested.Z)+.5f);
            foreach(int dy in new[]{0,-1,1,-2,2,-3,3})
            {
                var candidate=World.GetWrappedWorldPosition(anchor+new Vector3(0,dy,0));
                var cell=candidate.XYZi();
                if(!cell.IsJustAboveGround())continue;
                if(item.OccupancyContext!=null && item.OccupancyContext.CurrentPlacementStatus(cell,rotation).Any(r=>!r.Success || !r.Val))continue;
                if(WorldObjectPlacementUtils.IsValidPlacement(item,candidate,rotation,null).Failed)continue;
                position=candidate;return true;
            }
            position=requested;return false;
        }
        [Serialized] public Item CarriedLiquid { get; set; }
        [Serialized] public float CarriedLiters { get; set; }

        Result TakeLiquidFrom(WorldObject container)
        {
            var result=this.CheckLiquidForLift(container);
            if(result.Failed) return result;
            this.CaptureLiquidForLift(container);
            return Result.Succeeded;
        }

        Result CheckLiquidForLift(WorldObject container)
        {
            var tank=container.GetComponent<LiquidTankComponent>();
            if(tank==null) return Result.Succeeded;
            if(tank.AllowOutput || !tank.InputPipe.IsDisconnected || tank.OutputPipe.TotalLength>0) return Result.FailLoc($"Fermez la sortie et déconnectez les tuyaux de la citerne avant chargement.");
            // Un litre natif = 1000 quantités d'un item [Liquid]. Les fluides sans poids
            // déclaré utilisent une borne conservatrice de 1 kg/L pour le transport.
            if(SanctuaryTankerVisualComponent.Liters(tank)*Math.Max(1000,(tank.Contents.Item?.Weight ?? 0)*1000)>SemiContainerLoaderItem.CargoMaxWeight)
                return Result.FailLoc($"La masse du liquide dépasse la limite de transport du camion.");
            if(this.CarriedLiters>0) throw new InvalidOperationException("Liquide de récupération déjà présent ; aucune nouvelle prise autorisée.");
            return Result.Succeeded;
        }

        void CaptureLiquidForLift(WorldObject container)
        {
            var tank=container.GetComponent<LiquidTankComponent>();
            if(tank==null) return;
            this.CarriedLiquid=tank.Contents.Item;
            this.CarriedLiters=SanctuaryTankerVisualComponent.Liters(tank);
            // Le composant natif vide son contenu au ramassage : le transfert est donc explicite.
            tank.Contents.Clear();
            this.SyncVisual();
        }

        void GiveLiquidTo(WorldObject container)
        {
            if(this.CarriedLiters<=0) return;
            var tank=container.GetComponent<LiquidTankComponent>();
            if(tank==null || SanctuaryTankerVisualComponent.Liters(tank)>0) throw new InvalidOperationException("Cible liquide absente ou non vide ; liquide conservé dans le camion.");
            tank.AllowOutput=false;
            tank.Contents.ModifyFractional(this.CarriedLiquid,this.CarriedLiters);
            this.CarriedLiters=0;
            this.CarriedLiquid=null;
            this.SyncVisual();
        }
    }
}
