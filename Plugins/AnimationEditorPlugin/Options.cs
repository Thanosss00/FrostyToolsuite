using Frosty.Core;
using FrostySdk.Attributes;
using MeshSetPlugin.Editors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace AnimationEditorPlugin
{
    [DisplayName("Animation Editor Options")]
    public class AnimationEditorOptions : OptionsExtension
    {
        [Category("Export/Import")]
        [DisplayName("Export Skeleton")]
        [Description("Determines the default skeleton selected when exporting animations.")]
        [Editor(typeof(FrostySkeletonEditor))]
        public string ExportSkeletonAsset { get; set; }

        [Category("Export/Import")]
        [DisplayName("Import Skeleton")]
        [Description("Determines the default skeleton selected when importing animations.")]
        [Editor(typeof(FrostySkeletonEditor))]
        public string ImportSkeletonAsset { get; set; }

        [Category("Export/Import")]
        [DisplayName("Create Animations Folder")]
        [Description("Creates a folder for exported animations.")]
        public bool CreateAnimationsFolder { get; set; } = false;

        public override void Load()
        {
            ExportSkeletonAsset = Config.Get<string>("AnimationEditorExportSkeleton", "", ConfigScope.Game);
            ImportSkeletonAsset = Config.Get<string>("AnimationEditorImportSkeleton", "", ConfigScope.Game);
            CreateAnimationsFolder = Config.Get<bool>("AnimationEditorCreateAnimationsFolder", false);
        }

        public override void Save()
        {
            Config.Add("AnimationEditorExportSkeleton", ExportSkeletonAsset, ConfigScope.Game);
            Config.Add("AnimationEditorImportSkeleton", ImportSkeletonAsset, ConfigScope.Game);
            Config.Add("AnimationEditorCreateAnimationsFolder", CreateAnimationsFolder);

            Config.Save();

            if (CreateAnimationsFolder)
                Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Animations"));
        }
    }
}