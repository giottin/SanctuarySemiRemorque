namespace Sanctuary.ModularTruck
{
    using System;
    using Eco.Core.Plugins;

    public sealed class SanctuaryTransportConfig
    {
        public int ConfigVersion { get; set; }=3;
        public int UniversalSlots { get; set; }=40;
        public int MiningSlots { get; set; }=80;
        public int LoggingSlots { get; set; }=80;
        public int RefrigeratedSlots { get; set; }=80;
        public int UniversalMaxWeightGrams { get; set; }=30000000;
        public int SpecializedMaxWeightGrams { get; set; }=50000000;
        public float StackMultiplier { get; set; }=1f;
        public float RefrigeratedShelfLifeMultiplier { get; set; }=1.9f;
        public int TankerSlots { get; set; }=16;
        public int TankerCapacityLiters { get; set; }=50000;
        public int TankerPackagedUnits { get; set; }=1666;
        public int WeightFor(CargoKind kind) => kind==CargoKind.Universal ? this.UniversalMaxWeightGrams : this.SpecializedMaxWeightGrams;
        public string[] MiningTags { get; set; }={"Silica","Excavatable","CrushedRock","Rock","Ore","ConcentratedOre","Coal"};
        public string[] LoggingTags { get; set; }={"Wood"};
        public string[] LoggingExcludedTags { get; set; }={"Hewn","Lumber","Composites","WoodBoard"};
        public int SlotsFor(CargoKind kind) => kind switch {
            CargoKind.Mining=>this.MiningSlots, CargoKind.Logging=>this.LoggingSlots,
            CargoKind.Refrigerated=>this.RefrigeratedSlots, CargoKind.Tanker=>this.TankerSlots, _=>this.UniversalSlots };
        public void Validate()
        {
            if(this.ConfigVersion!=3) throw new InvalidOperationException("Version de configuration non prise en charge ; fichier conservé.");
            foreach(var value in new[]{this.UniversalSlots,this.MiningSlots,this.LoggingSlots,this.RefrigeratedSlots,this.TankerSlots})
                if(value<1 || value>160) throw new InvalidOperationException("Capacité Sanctuary : 1 à 160 slots.");
            foreach(var value in new[]{this.UniversalMaxWeightGrams,this.SpecializedMaxWeightGrams})
                if(value<1000 || value>100000000) throw new InvalidOperationException("Masse : 1000 à 100000000 grammes.");
            if(!float.IsFinite(this.StackMultiplier) || this.StackMultiplier<1 || this.StackMultiplier>6) throw new InvalidOperationException("Multiplicateur Sanctuary : 1 à 6.");
            if(!float.IsFinite(this.RefrigeratedShelfLifeMultiplier) || this.RefrigeratedShelfLifeMultiplier<1 || this.RefrigeratedShelfLifeMultiplier>10) throw new InvalidOperationException("Conservation Sanctuary : 1 à 10.");
            if(this.TankerCapacityLiters<1 || this.TankerCapacityLiters>100000) throw new InvalidOperationException("Citerne : 1 à 100000 litres.");
            if(this.TankerPackagedUnits<1 || this.TankerPackagedUnits>100000) throw new InvalidOperationException("Citerne : 1 à 100000 unités de carburant conditionné.");
            if(this.MiningTags==null || this.LoggingTags==null || this.LoggingExcludedTags==null) throw new InvalidOperationException("Listes de tags Sanctuary nulles.");
        }
    }

    public static class SanctuarySettings
    {
        static readonly Lazy<SanctuaryTransportConfig> Config=new(()=>{
            var file=new PluginConfig<SanctuaryTransportConfig>("SanctuaryModularTruck",preserveReferences:false,buildConfigProperties:false);
            if(file.Config.ConfigVersion==1)
            {
                if(file.Config.TankerCapacityLiters==3600)file.Config.TankerCapacityLiters=50000;
                if(file.Config.TankerPackagedUnits==120)file.Config.TankerPackagedUnits=1666;
                file.Config.ConfigVersion=2;
            }
            if(file.Config.ConfigVersion==2) file.Config.ConfigVersion=3;
            file.Config.Validate();
            file.SaveAsync().GetAwaiter().GetResult();
            return file.Config;
        });
        // Lecture unique par processus : changement de configuration = redémarrage.
        public static SanctuaryTransportConfig Current => Config.Value;
    }
}
