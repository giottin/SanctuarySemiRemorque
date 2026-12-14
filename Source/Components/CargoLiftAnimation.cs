namespace Sanctuary.ModularTruck
{
    using System;
    using System.Threading.Tasks;
    using Eco.Core.Controller;
    using Eco.Gameplay.Objects;
    using Eco.Core.Utils;
    using Eco.Shared.Serialization;
    using System.Linq;
    using System.Reflection;
    using Eco.Mods.TechTree;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Players;
    using Eco.Shared.Math;
    using Eco.World;
    using Vector3=System.Numerics.Vector3;

    // Eco 14.3's existing input component sends these two native RPC IDs. Keep
    // their auth/deserialization and route only Sanctuary's deliberately empty
    // bridge to our transactional carrier. Other trucks use the original delegates.
    // No core file or client assembly is modified.
    internal static class SanctuaryNativeLiftInput
    {
        static readonly object Gate=new();
        static bool installed;
        internal static void Install()
        {
            lock(Gate)
            {
                if(installed)return;
                var lookup=RPCManager.GetOrBuildLookup(typeof(DumpsterCarrierComponent));
                var pickup=lookup[nameof(DumpsterCarrierComponent.TryPickupDumpster)].Single();
                var setdown=lookup[nameof(DumpsterCarrierComponent.TryPlaceDumpster)].Single();
                var field=typeof(RPCMethod).GetField("<Func>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)
                    ?? throw new System.NotSupportedException("Eco 14.3 native RPC adapter is unavailable.");
                var originalPickup=pickup.Func;var originalSetdown=setdown.Func;
                field.SetValue(pickup,(System.Func<object,object[],object>)((target,args)=> {
                    if(target is DumpsterCarrierComponent c && c.Parent is SemiTruckObject && c.Name=="SanctuaryNativeInput")
                    { c.Parent.GetComponent<SemiContainerCarrierComponent>(nameof(SemiContainerLoaderItem))?.NativePickup((Player)args[0]);return null; }
                    return originalPickup(target,args);
                }));
                field.SetValue(setdown,(System.Func<object,object[],object>)((target,args)=> {
                    if(target is DumpsterCarrierComponent c && c.Parent is SemiTruckObject && c.Name=="SanctuaryNativeInput")
                    { c.Parent.GetComponent<SemiContainerCarrierComponent>(nameof(SemiContainerLoaderItem))?.NativeSetdown((Player)args[0],(Vector3)args[1],(Quaternion)args[2]);return null; }
                    return originalSetdown(target,args);
                }));
                installed=true;
            }
        }
    }

    [Serialized, NoIcon]
    public class SemiLiftOperationSealComponent : WorldObjectComponent, IPickupConfirmationComponent
    {
        public Result CanPickup() => this.Parent.GetComponent<SemiContainerCarrierComponent>(nameof(SemiContainerLoaderItem))?.LiftInProgress==true
            ? Result.FailLoc($"Attendez la fin de la manutention avant de récupérer le camion.") : Result.Succeeded;
    }

    public partial class SemiContainerCarrierComponent
    {
        internal static Vector3 SnapSetdownToGround(Vector3 position)
        {
            var cell=position.XYZi();
            foreach(int dy in new[]{0,-1,1,-2,2,-3,3})
                if((cell+new Vector3i(0,dy,0)).IsJustAboveGround())return new Vector3(position.X,cell.Y+dy,position.Z);
            return position;
        }
        internal const double LiftDuration = 6.266667;
        internal const double PickupGripTime = 3.233333;
        internal const double SetdownReleaseTime = LiftDuration-PickupGripTime;
        bool liftAnimating;
        internal bool LiftInProgress => this.liftAnimating;
        double animationStarted;

        // Keep Eco's fuel, parts, authorization and underwater checks intact.
        // Only driver input is locked while the lift is moving.
        void InitializeLift()
        {
            // Lock the native driving controller, not Drivable: the latter also
            // switches off the engine and its sound on every client.
            this.Parent.SetAnimatedState("SanctuaryLiftLocked",false);
            this.Parent.SetAnimatedState("SanctuaryLiftDriving",false);
            this.Parent.GetComponent<Eco.Gameplay.Components.MountComponent>().MountValidation.Add((seat,player)=>
                this.LiftInProgress ? Result.FailLoc($"Attendez la fin de la manutention avant de monter.") : Result.Succeeded);
            this.Parent.SetAnimatedState("SanctuaryLiftPickup",false);
            this.Parent.SetAnimatedState("SanctuaryLiftUnload",false);
            this.SetLiftRestPose();
        }

        void BeginLift(bool unload)
        {
            this.ClearCargoHighlight();
            this.liftAnimating=true;
            this.SyncMountedCollisions();
            this.animationStarted=Eco.Shared.Time.TimeUtil.Seconds;
            this.Parent.SetAnimatedState("SanctuaryLiftLocked",true);
            this.UpdateLiftDriving();
            this.Parent.SetAnimatedState("SanctuaryLiftLoaded",false);
            this.Parent.SetAnimatedState("SanctuaryLiftIdle",false);
            this.Parent.SetAnimatedState(unload?"SanctuaryLiftUnload":"SanctuaryLiftPickup",true);
        }

        async Task FinishLift()
        {
            if(this.liftAnimating)
            {
                double remaining=LiftDuration-(Eco.Shared.Time.TimeUtil.Seconds-this.animationStarted);
                if(remaining>0)await Task.Delay(TimeSpan.FromSeconds(remaining));
            }
            if(this.Parent.IsDestroyed){this.liftAnimating=false;return;}
            this.Parent.SetAnimatedState("SanctuaryLiftPickup",false);
            this.Parent.SetAnimatedState("SanctuaryLiftUnload",false);
            this.SetLiftRestPose();
            this.liftAnimating=false;
            this.SyncMountedCollisions();
            this.Parent.SetAnimatedState("SanctuaryLiftLocked",false);
            this.UpdateLiftDriving();
        }

        void UpdateLiftDriving() => this.Parent.SetAnimatedState("SanctuaryLiftDriving",!this.LiftInProgress && this.Vehicle.Driver!=null && this.Vehicle.Drivable);

        void SyncMountedCollisions()
        {
            foreach(var definition in CargoModuleRegistry.All)
                this.Parent.SetAnimatedState("SanctuaryCargoCollision"+definition.Kind,this.IsCarrying && this.CurrentKind==definition.Kind && !this.LiftInProgress);
        }

        void SetLiftRestPose()
        {
            this.Parent.SetAnimatedState("SanctuaryLiftLoaded",this.IsCarrying);
            this.Parent.SetAnimatedState("SanctuaryLiftIdle",!this.IsCarrying);
        }
    }
}
