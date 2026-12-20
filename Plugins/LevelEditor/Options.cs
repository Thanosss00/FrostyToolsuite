using Frosty.Core;
using FrostySdk.Attributes;

namespace LevelEditorPlugin.Options
{
    [DisplayName("Level Editor Options")]
    public class LevelEditorOptions : OptionsExtension
    {
        #region General

        [Category("General")]
        [DisplayName("Enable Level Editor")]
        [Description("Enables the Level Editor")]
        public bool LevelEditorEnabled { get; set; } = true;

        [Category("General")]
        [DisplayName("Enable Detached SubWorld Editor")]
        [Description("Enables the Detached SubWorld Editor")]
        public bool DetachedSubWorldEditorEnabled { get; set; } = true;

        [Category("General")]
        [DisplayName("Enable Object Blueprint Editor")]
        [Description("Enables the Object Blueprint Editor")]
        public bool ObjectBlueprintEditorEnabled { get; set; } = true;

        [Category("General")]
        [DisplayName("Enable Logic Prefab Blueprint Editor")]
        [Description("Enables the Logic Prefab Blueprint Editor")]
        public bool LogicPrefabBlueprintEditorEnabled { get; set; } = true;

        [Category("General")]
        [DisplayName("Enable Spatial Prefab Blueprint Editor")]
        [Description("Enables the Spatial Prefab Blueprint Editor")]
        public bool SpatialPrefabBlueprintEditorEnabled { get; set; } = true;

        [Category("General")]
        [DisplayName("Manage Bundles For Objects")]
        [Description("Automatically assigns the bundles from the layer asset to all dependencies of the added objects, including Res/Chunks. Can sometimes crash the game, the Bundle Manager is experimental")]
        public bool BundleManagerEnabled { get; set; } = false;

        #endregion

        #region Viewport

        [Category("Viewport")]
        [DisplayName("Show Ground Reference")]
        [Description("Shows the ground reference when opening the Level Editor")]
        public bool ShowGroundGrid { get; set; } = false;

        [Category("Viewport")]
        [DisplayName("Camera Movement Speed")]
        [Description("Controls how quickly the editor camera moves")]
        public float CameraMovementSpeed { get; set; } = 10.0f;

        [Category("Viewport")]
        [DisplayName("Camera Rotation Sensitivity")]
        [Description("Controls mouse look sensitivity")]
        public float CameraRotationSensitivity { get; set; } = 0.015f;

        #endregion

        public override void Load()
        {
            LevelEditorEnabled = Config.Get<bool>("LevelEditorEnabled", true);
            DetachedSubWorldEditorEnabled = Config.Get<bool>("DetachedSubWorldEditorEnabled", true);
            ObjectBlueprintEditorEnabled = Config.Get<bool>("ObjectBlueprintEditorEnabled", true);
            LogicPrefabBlueprintEditorEnabled = Config.Get<bool>("LogicPrefabBlueprintEditorEnabled", true);
            SpatialPrefabBlueprintEditorEnabled = Config.Get<bool>("SpatialPrefabBlueprintEditorEnabled", true);
            BundleManagerEnabled = Config.Get<bool>("BundleManagerEnabled", false);
            ShowGroundGrid = Config.Get<bool>("ShowGroundGrid", false);
            CameraMovementSpeed = Config.Get<float>("CameraMovementSpeed", 10.0f);
            CameraRotationSensitivity = Config.Get<float>("CameraRotationSensitivity", 0.015f);
        }

        public override void Save()
        {
            Config.Add("LevelEditorEnabled", LevelEditorEnabled);
            Config.Add("DetachedSubWorldEditorEnabled", DetachedSubWorldEditorEnabled);
            Config.Add("ObjectBlueprintEditorEnabled", ObjectBlueprintEditorEnabled);
            Config.Add("LogicPrefabBlueprintEditorEnabled", LogicPrefabBlueprintEditorEnabled);
            Config.Add("SpatialPrefabBlueprintEditorEnabled", SpatialPrefabBlueprintEditorEnabled);
            Config.Add("BundleManagerEnabled", BundleManagerEnabled);
            Config.Add("ShowGroundGrid", ShowGroundGrid);
            Config.Add("CameraMovementSpeed", CameraMovementSpeed);
            Config.Add("CameraRotationSensitivity", CameraRotationSensitivity);
            Config.Save();
        }
    }
}