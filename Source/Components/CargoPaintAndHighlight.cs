namespace Sanctuary.ModularTruck
{
    using System;
    using System.Linq;
    using Eco.Core.Controller;
    using Eco.Gameplay.Components;
    using Eco.Shared.Items;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Shared.Serialization;
    using Eco.Shared.Time;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;

    public partial class SemiContainerCarrierComponent
    {
        User highlightedDriver;
        WorldObject highlightedCargo;
        double nextHighlightUpdate;
        double nextVisualUpdate;
        // Container paint is independent metadata; truck paint must never replace it.
        internal static PaintableItemData SnapshotPaint(PaintableItemData source) => new PaintableItemData {
            ChannelOneColor=source.ChannelOneColor,ChannelTwoColor=source.ChannelTwoColor,ChannelThreeColor=source.ChannelThreeColor,
            Textures=(string[])source.Textures.Clone(),TextureColors=(int[])source.TextureColors.Clone()
        };
        internal PaintableItemData CarriedPaint()
        {
            var item=this.carrySlot?.Inventory.NonEmptyStacks.FirstOrDefault()?.Item as IPersistentData;
            return item?.PersistentData is ItemPersistentData persistent
                && persistent.TryGetPersistentData<PaintableComponent>(out var stored)
                ? stored as PaintableItemData : null;
        }
        // Read the container's own metadata. Never write truck colors into it.
        void UpdateCarriedTruckPaint()
        {
            if(!this.IsCarrying)return;
            var own=this.CarriedPaint();
            var defaults=this.CurrentKind switch {
                CargoKind.Mining=>new ByteColor(153,79,20),CargoKind.Logging=>new ByteColor(51,74,51),
                CargoKind.Refrigerated=>new ByteColor(199,212,204),CargoKind.Tanker=>new ByteColor(140,156,163),
                _=>new ByteColor(41,92,117)};
            var colors=new[]{own?.ChannelOneColor ?? ByteColor.Clear,own?.ChannelTwoColor ?? ByteColor.Clear,own?.ChannelThreeColor ?? ByteColor.Clear};
            var fallback=new[]{defaults,new ByteColor(26,36,43),new ByteColor(74,84,92)};
            for(int i=0;i<3;i++)
            {
                var color=colors[i].A==0?fallback[i]:colors[i];
                this.Parent.SetAnimatedState("SanctuaryCargoPaint"+(i+1)+"R",color.R/255f);
                this.Parent.SetAnimatedState("SanctuaryCargoPaint"+(i+1)+"G",color.G/255f);
                this.Parent.SetAnimatedState("SanctuaryCargoPaint"+(i+1)+"B",color.B/255f);
            }
        }
        internal static void RestoreContainerPaint(WorldObject cargo,PaintableItemData own)
        {
            if(own==null)return;
            var target=cargo.GetComponent<PaintableComponent>();
            target.SetColor(1,own.ChannelOneColor);target.SetColor(2,own.ChannelTwoColor);target.SetColor(3,own.ChannelThreeColor);
            target.PaintData.Textures=(string[])own.Textures.Clone();target.PaintData.TextureColors=(int[])own.TextureColors.Clone();
            target.Changed(nameof(target.PaintData));
        }
        void RefreshVehiclePaintForCargo() => this.UpdateCarriedTruckPaint();
        internal void ReapplyVehiclePaint()
        {
            // Preserve the controller identity: native clients subscribe to its
            // channel fields. Replacing PaintData disconnects those subscriptions.
            var component=this.Parent.GetComponent<PaintableComponent>();
            component.Changed(nameof(component.PaintData));
        }
        string previousRearText;
        internal static string LayoutRearPlate(string text)
        {
            const int columns=14;
            var lines=new System.Collections.Generic.List<string>();
            foreach(var paragraph in text.Replace("\r","").Split('\n'))
            {
                string remaining=paragraph.Trim();
                while(remaining.Length>columns)
                {
                    int split=remaining.LastIndexOf(' ',columns,columns);
                    if(split<1)split=columns;
                    lines.Add(remaining.Substring(0,split));remaining=remaining.Substring(split).TrimStart();
                }
                lines.Add(remaining);
            }
            if(lines.Count==1)return lines[0];
            return string.Concat(lines.Select(line=>line.PadLeft((columns+line.Length)/2).PadRight(columns)));
        }
        internal void UpdateRearPlate()
        {
            string text=this.Parent.GetComponent<CustomTextComponent>()?.TextData?.Text ?? "";
            if(text==this.previousRearText)return;
            this.previousRearText=text;
            text=LayoutRearPlate(text);
            int count=Math.Min(200,text.Length);
            for(int i=0;i<200;i++)
            {
                int code=i<count?text[i]:32;
                code=code switch {339=>0,338=>1,8364=>2,8211=>3,8212=>4,8217=>5,8230=>6,_=>code};
                if(code==10 || code==13 || code==9)code=32;
                if(code>255)code=63;
                this.Parent.SetAnimatedState("SanctuaryPlate"+i,code/255f);
            }
            this.Parent.SetAnimatedState("SanctuaryPlateLength",count/200f);
        }
        public override void Tick()
        {
            if(TimeUtil.Seconds<this.nextHighlightUpdate)return;
            this.nextHighlightUpdate=TimeUtil.Seconds+.05;
            this.UpdateLiftDriving();
            if(TimeUtil.Seconds>=this.nextVisualUpdate)
            {
                this.nextVisualUpdate=TimeUtil.Seconds+.25;
                this.UpdateRearPlate();
                this.UpdateCarriedTruckPaint();
                if(this.lastVisualCarrying!=this.IsCarrying || this.lastVisualKind!=this.CurrentKind)this.SyncVisual();
                if(!this.LiftInProgress)this.SetLiftRestPose();
            }
            var driver=this.Vehicle?.Driver;
            var candidate=driver!=null && !this.IsCarrying && !this.Busy && !this.OperationPending
                && this.Parent.IsAuthorized(driver.User,AccessType.FullAccess)
                ? FindNearestLiftable(this.Parent.Position+this.Parent.Rotation.RotateVector(this.PickupOffset)) : null;
            if(candidate!=null && (!candidate.IsAuthorized(driver.User,AccessType.FullAccess) || CargoModuleRegistry.For(candidate)==null || this.CheckLiquidForLift(candidate).Failed)) candidate=null;
            if(this.highlightedCargo!=candidate || this.highlightedDriver!=driver?.User)
            {
                this.ClearCargoHighlight();this.highlightedDriver=driver?.User;this.highlightedCargo=candidate;
            }
            // Short lifetime is also a fallback if a driver disconnects or a module is removed.
            if(candidate!=null && this.highlightedDriver.ConstantHighlightSetting.TryAddOrUpdate(candidate,HighlightPurpose.Common,.75))
                this.highlightedDriver.ConstantHighlightSetting.Changed(nameof(ConstantHighlightSetting.IDsObjectToHighLight));
        }
        void ClearCargoHighlight()
        {
            if(this.highlightedCargo!=null && this.highlightedDriver?.ConstantHighlightSetting.TryRemove(this.highlightedCargo,HighlightPurpose.Common)==true)
                this.highlightedDriver.ConstantHighlightSetting.Changed(nameof(ConstantHighlightSetting.IDsObjectToHighLight));
            this.highlightedCargo=null;this.highlightedDriver=null;
        }
        public override void Destroy() {this.ClearCargoHighlight();base.Destroy();}
    }
}
