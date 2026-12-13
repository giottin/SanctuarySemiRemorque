namespace Sanctuary.ModularTruck
{
    using System;
    using System.Threading.Tasks;
    using Eco.Core.Controller;
    using Eco.Gameplay.Objects;
    using Eco.Core.Utils;
    using Eco.Shared.Serialization;

    [Serialized, NoIcon]
    public class SemiLiftOperationSealComponent : WorldObjectComponent, IPickupConfirmationComponent
    {
        public Result CanPickup() => this.Parent.GetComponent<SemiContainerCarrierComponent>(nameof(SemiContainerLoaderItem))?.LiftInProgress==true
            ? Result.FailLoc($"Attendez la fin de la manutention avant de récupérer le camion.") : Result.Succeeded;
    }

    public partial class SemiContainerCarrierComponent
    {
        internal const double LiftDuration = 6.266667;
        internal const double PickupGripTime = 3.233333;
        internal const double SetdownReleaseTime = LiftDuration-PickupGripTime;
        bool liftAnimating;
        internal bool LiftInProgress => this.liftAnimating;
        double animationStarted;

        // The extra check participates in Eco's normal drivability calculation:
        // it does not replace fuel, parts, authorization or underwater checks.
        void InitializeLift()
        {
            this.Vehicle.SetAdditionalDrivableCheck(()=>!this.liftAnimating);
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
            this.Vehicle.Changed(nameof(this.Vehicle.Drivable));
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
            this.Vehicle.Changed(nameof(this.Vehicle.Drivable));
        }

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
