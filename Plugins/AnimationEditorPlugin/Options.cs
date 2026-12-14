using Frosty.Core;
using FrostySdk.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MeshSetPlugin.Editors;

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

        public override void Load()
        {
            ExportSkeletonAsset = Config.Get<string>("AnimationEditorExportSkeleton", "", ConfigScope.Game);
            ImportSkeletonAsset = Config.Get<string>("AnimationEditorImportSkeleton", "", ConfigScope.Game);
        }

        public override void Save()
        {
            Config.Add("AnimationEditorExportSkeleton", ExportSkeletonAsset, ConfigScope.Game);
            Config.Add("AnimationEditorImportSkeleton", ImportSkeletonAsset, ConfigScope.Game);

            Config.Save();
        }
    }
}