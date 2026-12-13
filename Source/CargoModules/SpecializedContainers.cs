namespace Sanctuary.ModularTruck
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Controller;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Pipes;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Shared.Items;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Math;
    using Eco.Shared.Serialization;
    using Eco.Shared.SharedTypes;

    internal static class CargoOccupancy
    {
        public static List<BlockOccupancy> Build(bool tanker=false)
        {
            var blocks=new List<BlockOccupancy>();
            for(int x=-1;x<=0;x++) for(int y=0;y<2;y++) for(int z=-2;z<=2;z++)
            {
                if(tanker && y==0 && z==-2)
                    blocks.Add(new BlockOccupancy(new Vector3i(x,y,z),typeof(PipeSlotBlock),
                        new Quaternion(0f,1f,0f,0f),x==0 ? BlockOccupancyType.InputPort : BlockOccupancyType.OutputPort));
                else blocks.Add(new BlockOccupancy(new Vector3i(x,y,z)));
            }
            return blocks;
        }
    }

    [Serialized]
    [RequireComponent(typeof(PropertyAuthComponent))]
    [RequireComponent(typeof(SanctuaryCargoPermissionsComponent))]
    [RequireComponent(typeof(PaintableComponent))]
    [RequireComponent(typeof(LinkComponent))]
    [RequireComponent(typeof(SanctuaryCargoStorageComponent))]
    [RequireComponent(typeof(OccupancyRequirementComponent))]
    [RequireComponent(typeof(ForSaleComponent))]
    [RequireComponent(typeof(SemiContainerSealComponent))]
    [RequireComponent(typeof(StockpileComponent))]
    [RequireComponent(typeof(CargoMassVisualComponent))]
    [RequireComponent(typeof(ModularStockpileComponent))]
    public abstract class SanctuarySolidCargoObject : WorldObject, IRepresentsItem
    {
        protected abstract CargoKind Kind { get; }
        public Type RepresentedItemType => CargoModuleRegistry.Get(this.Kind).ItemType;
        public override TableTextureMode TableTexture => TableTextureMode.Metal;
        protected override void Initialize()
        {
            base.Initialize();
            var definition=CargoModuleRegistry.Get(this.Kind);
            var storage=this.GetComponent<PublicStorageComponent>();
            storage.Initialize(definition.Slots,SemiContainerLoaderItem.CargoMaxWeight);
            storage.Storage.AddInvRestriction(new CargoStorageRestriction(()=>this.Kind));
            storage.Storage.AddInvRestriction(new CargoStackRestriction(()=>this.Kind));
            if(storage.Inventory is LimitedInventory limited)
            {
                limited.EnsureStacks(definition.Slots);
                if(!limited.ShrinkTo(definition.Slots)) storage.Storage.AddInvRestriction(new CargoRecoveryRestriction());
            }
            storage.ShelfLifeMultiplier=definition.ShelfLife;
            this.GetComponent<StockpileComponent>().Initialize(CargoMassVisuals.Dimensions);
        }
    }

    [Serialized, Tag("Usable"), Tag(SemiContainerCarrierComponent.LiftableTag)]

    public partial class SanctuaryMiningContainerObject : SanctuarySolidCargoObject
    {
        static SanctuaryMiningContainerObject() => WorldObject.AddOccupancy<SanctuaryMiningContainerObject>(CargoOccupancy.Build(false));
        public override LocString DisplayName => Localizer.DoStr("Benne minière pour semi-remorque");
        protected override CargoKind Kind => CargoKind.Mining;
    }

    [Serialized, LocDisplayName("Benne minière pour semi-remorque"), LocDescription("Stockage Sanctuary indépendant, transportable avec le chargeur universel."), Weight(12000)]
    [Tag(SemiContainerCarrierComponent.LiftableTag)]
    public partial class SanctuaryMiningContainerItem : WorldObjectItem<SanctuaryMiningContainerObject>, IPersistentData
    {
        protected override OccupancyContext GetOccupancyContext => new SideAttachedContext(0 | DirectionAxisFlags.Down,WorldObject.GetOccupancyInfo(this.WorldObjectType));
        [Serialized, SyncToView] public object PersistentData { get; set; }
    }

    [RequiresSkill(typeof(IndustrySkill),5)]
    public class SanctuaryMiningContainerRecipe : RecipeFamily
    {
        public SanctuaryMiningContainerRecipe()
        {
            var recipe=new Recipe();
            recipe.Init(name:"SanctuaryMiningContainer",displayName:Localizer.DoStr("Benne minière pour semi-remorque"),
                ingredients:new List<IngredientElement>{
                    new IngredientElement(typeof(SteelPlateItem),200,typeof(IndustrySkill)),
                    new IngredientElement(typeof(RivetItem),40,typeof(IndustrySkill)),
                    new IngredientElement(typeof(SteelSpringItem),12,typeof(IndustrySkill)),
                    new IngredientElement(typeof(ElectricMotorItem),4,true),
                },
                items:new List<CraftingElement>{new CraftingElement<SanctuaryMiningContainerItem>()});
            this.Recipes=new List<Recipe>{recipe};
            this.ExperienceOnCraft=12;
            this.LaborInCalories=CreateLaborInCaloriesValue(1000,typeof(IndustrySkill));
            this.CraftMinutes=CreateCraftTimeValue(beneficiary:typeof(SanctuaryMiningContainerRecipe),start:15,skillType:typeof(IndustrySkill));
            this.Initialize(displayText:Localizer.DoStr("Benne minière pour semi-remorque"),recipeType:typeof(SanctuaryMiningContainerRecipe));
            CraftingComponent.AddRecipe(tableType:typeof(RoboticAssemblyLineObject),recipeFamily:this);
        }
    }

    [Serialized, Tag("Usable"), Tag(SemiContainerCarrierComponent.LiftableTag)]

    public partial class SanctuaryLoggingContainerObject : SanctuarySolidCargoObject
    {
        static SanctuaryLoggingContainerObject() => WorldObject.AddOccupancy<SanctuaryLoggingContainerObject>(CargoOccupancy.Build(false));
        public override LocString DisplayName => Localizer.DoStr("Plateau forestier pour semi-remorque");
        protected override CargoKind Kind => CargoKind.Logging;
    }

    [Serialized, LocDisplayName("Plateau forestier pour semi-remorque"), LocDescription("Stockage Sanctuary indépendant, transportable avec le chargeur universel."), Weight(12000)]
    [Tag(SemiContainerCarrierComponent.LiftableTag)]
    public partial class SanctuaryLoggingContainerItem : WorldObjectItem<SanctuaryLoggingContainerObject>, IPersistentData
    {
        protected override OccupancyContext GetOccupancyContext => new SideAttachedContext(0 | DirectionAxisFlags.Down,WorldObject.GetOccupancyInfo(this.WorldObjectType));
        [Serialized, SyncToView] public object PersistentData { get; set; }
    }

    [RequiresSkill(typeof(IndustrySkill),5)]
    public class SanctuaryLoggingContainerRecipe : RecipeFamily
    {
        public SanctuaryLoggingContainerRecipe()
        {
            var recipe=new Recipe();
            recipe.Init(name:"SanctuaryLoggingContainer",displayName:Localizer.DoStr("Plateau forestier pour semi-remorque"),
                ingredients:new List<IngredientElement>{
                    new IngredientElement(typeof(SteelPlateItem),200,typeof(IndustrySkill)),
                    new IngredientElement(typeof(RivetItem),40,typeof(IndustrySkill)),
                    new IngredientElement(typeof(SteelSpringItem),12,typeof(IndustrySkill)),
                    new IngredientElement(typeof(ElectricMotorItem),4,true),
                },
                items:new List<CraftingElement>{new CraftingElement<SanctuaryLoggingContainerItem>()});
            this.Recipes=new List<Recipe>{recipe};
            this.ExperienceOnCraft=12;
            this.LaborInCalories=CreateLaborInCaloriesValue(1000,typeof(IndustrySkill));
            this.CraftMinutes=CreateCraftTimeValue(beneficiary:typeof(SanctuaryLoggingContainerRecipe),start:15,skillType:typeof(IndustrySkill));
            this.Initialize(displayText:Localizer.DoStr("Plateau forestier pour semi-remorque"),recipeType:typeof(SanctuaryLoggingContainerRecipe));
            CraftingComponent.AddRecipe(tableType:typeof(RoboticAssemblyLineObject),recipeFamily:this);
        }
    }

    [Serialized, Tag("Usable"), Tag(SemiContainerCarrierComponent.LiftableTag)]

    public partial class SanctuaryRefrigeratedContainerObject : SanctuarySolidCargoObject
    {
        static SanctuaryRefrigeratedContainerObject() => WorldObject.AddOccupancy<SanctuaryRefrigeratedContainerObject>(CargoOccupancy.Build(false));
        public override LocString DisplayName => Localizer.DoStr("Caisson frigorifique pour semi-remorque");
        protected override CargoKind Kind => CargoKind.Refrigerated;
    }

    [Serialized, LocDisplayName("Caisson frigorifique pour semi-remorque"), LocDescription("Stockage Sanctuary indépendant, transportable avec le chargeur universel."), Weight(12000)]
    [Tag(SemiContainerCarrierComponent.LiftableTag)]
    public partial class SanctuaryRefrigeratedContainerItem : WorldObjectItem<SanctuaryRefrigeratedContainerObject>, IPersistentData
    {
        protected override OccupancyContext GetOccupancyContext => new SideAttachedContext(0 | DirectionAxisFlags.Down,WorldObject.GetOccupancyInfo(this.WorldObjectType));
        [Serialized, SyncToView] public object PersistentData { get; set; }
    }

    [RequiresSkill(typeof(IndustrySkill),5)]
    public class SanctuaryRefrigeratedContainerRecipe : RecipeFamily
    {
        public SanctuaryRefrigeratedContainerRecipe()
        {
            var recipe=new Recipe();
            recipe.Init(name:"SanctuaryRefrigeratedContainer",displayName:Localizer.DoStr("Caisson frigorifique pour semi-remorque"),
                ingredients:new List<IngredientElement>{
                    new IngredientElement(typeof(SteelPlateItem),200,typeof(IndustrySkill)),
                    new IngredientElement(typeof(RivetItem),40,typeof(IndustrySkill)),
                    new IngredientElement(typeof(SteelSpringItem),12,typeof(IndustrySkill)),
                    new IngredientElement(typeof(ElectricMotorItem),4,true),
                    new IngredientElement(typeof(AdvancedCircuitItem),8,true),
                    new IngredientElement(typeof(RefrigeratorItem),1,true), new IngredientElement(typeof(InsulatedCopperWiringItem),20,true)
                },
                items:new List<CraftingElement>{new CraftingElement<SanctuaryRefrigeratedContainerItem>()});
            this.Recipes=new List<Recipe>{recipe};
            this.ExperienceOnCraft=12;
            this.LaborInCalories=CreateLaborInCaloriesValue(1000,typeof(IndustrySkill));
            this.CraftMinutes=CreateCraftTimeValue(beneficiary:typeof(SanctuaryRefrigeratedContainerRecipe),start:15,skillType:typeof(IndustrySkill));
            this.Initialize(displayText:Localizer.DoStr("Caisson frigorifique pour semi-remorque"),recipeType:typeof(SanctuaryRefrigeratedContainerRecipe));
            CraftingComponent.AddRecipe(tableType:typeof(RoboticAssemblyLineObject),recipeFamily:this);
        }
    }

    [Serialized, Tag("Usable"), Tag(SemiContainerCarrierComponent.LiftableTag)]
    [RequireComponent(typeof(PropertyAuthComponent))]
    [RequireComponent(typeof(SanctuaryCargoPermissionsComponent))]
    [RequireComponent(typeof(PaintableComponent))]
    [RequireComponent(typeof(SanctuaryCargoStorageComponent))]
    [RequireComponent(typeof(OccupancyRequirementComponent))]
    [RequireComponent(typeof(ForSaleComponent))]
    [RequireComponent(typeof(LiquidTankComponent))]
    [RequireComponent(typeof(SanctuaryTankerSealComponent))]
    [RequireComponent(typeof(SemiContainerSealComponent))]
    [RequireComponent(typeof(SanctuaryTankerVisualComponent))]
    public partial class SanctuaryTankerContainerObject : WorldObject, IRepresentsItem
    {
        static SanctuaryTankerContainerObject() => WorldObject.AddOccupancy<SanctuaryTankerContainerObject>(CargoOccupancy.Build(true));
        public override LocString DisplayName => Localizer.DoStr("Citerne pour semi-remorque");
        public Type RepresentedItemType => typeof(SanctuaryTankerContainerItem);
        public override TableTextureMode TableTexture => TableTextureMode.Metal;
        protected override void Initialize()
        {
            base.Initialize();
            this.GetComponent<PublicStorageComponent>().Initialize(SanctuarySettings.Current.TankerSlots,SemiContainerLoaderItem.CargoMaxWeight);
            this.GetComponent<PublicStorageComponent>().Storage.AddInvRestriction(new CargoStorageRestriction(()=>CargoKind.Tanker,()=>this.GetComponent<LiquidTankComponent>().Contents.Quantity>0 || !(this.GetComponent<LiquidTankComponent>().InputPipe?.IsDisconnected ?? true) || (this.GetComponent<LiquidTankComponent>().OutputPipe?.TotalLength ?? 0)>0));
            this.GetComponent<PublicStorageComponent>().Storage.AddInvRestriction(new CargoStackRestriction(()=>CargoKind.Tanker));
            // Même unité que la citerne en bois native : millilitres de capacité, litres dans Contents.
            this.GetComponent<LiquidTankComponent>().Configure(SanctuarySettings.Current.TankerCapacityLiters*1000,3f,3f,BlockOccupancyType.InputPort,BlockOccupancyType.OutputPort);
        }
    }

    [Serialized, LocDisplayName("Citerne pour semi-remorque"), LocDescription("Stockage Sanctuary indépendant, transportable avec le chargeur universel."), Weight(12000)]
    [Tag(SemiContainerCarrierComponent.LiftableTag)]
    public partial class SanctuaryTankerContainerItem : WorldObjectItem<SanctuaryTankerContainerObject>, IPersistentData
    {
        protected override OccupancyContext GetOccupancyContext => new SideAttachedContext(0 | DirectionAxisFlags.Down,WorldObject.GetOccupancyInfo(this.WorldObjectType));
        [Serialized, SyncToView] public object PersistentData { get; set; }
    }

    [RequiresSkill(typeof(IndustrySkill),5)]
    public class SanctuaryTankerContainerRecipe : RecipeFamily
    {
        public SanctuaryTankerContainerRecipe()
        {
            var recipe=new Recipe();
            recipe.Init(name:"SanctuaryTankerContainer",displayName:Localizer.DoStr("Citerne pour semi-remorque"),
                ingredients:new List<IngredientElement>{
                    new IngredientElement(typeof(SteelPlateItem),200,typeof(IndustrySkill)),
                    new IngredientElement(typeof(RivetItem),40,typeof(IndustrySkill)),
                    new IngredientElement(typeof(SteelSpringItem),12,typeof(IndustrySkill)),
                    new IngredientElement(typeof(ElectricMotorItem),4,true),
                    new IngredientElement(typeof(SteelLiquidTankItem),1,true), new IngredientElement(typeof(SteelPipeItem),24,true)
                },
                items:new List<CraftingElement>{new CraftingElement<SanctuaryTankerContainerItem>()});
            this.Recipes=new List<Recipe>{recipe};
            this.ExperienceOnCraft=12;
            this.LaborInCalories=CreateLaborInCaloriesValue(1000,typeof(IndustrySkill));
            this.CraftMinutes=CreateCraftTimeValue(beneficiary:typeof(SanctuaryTankerContainerRecipe),start:15,skillType:typeof(IndustrySkill));
            this.Initialize(displayText:Localizer.DoStr("Citerne pour semi-remorque"),recipeType:typeof(SanctuaryTankerContainerRecipe));
            CraftingComponent.AddRecipe(tableType:typeof(RoboticAssemblyLineObject),recipeFamily:this);
        }
    }
}
