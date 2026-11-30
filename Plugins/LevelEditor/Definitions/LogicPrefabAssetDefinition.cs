using Frosty.Controls;
using Frosty.Core.Controls;
using FrostySdk.Interfaces;
using LevelEditorPlugin.Editors;
using System.Windows.Media;
using Frosty.Core;

namespace LevelEditorPlugin.Definitions
{
    public class LogicPrefabAssetDefinition : BaseAssetDefinition
    {
        protected override ImageSource ImageIcon => Icons.LogicBlueprintImageSource;
        protected override SvgImageData SvgIcon => Icons.LogicBlueprintIcon;

        public override FrostyAssetEditor GetEditor(ILogger logger)
        {
#if GW1
            return null;
#else
            if (!Config.Get<bool>("LogicPrefabBlueprintEditorEnabled", true))
                return null;

            return new LogicPrefabEditor(logger);
#endif
        }
    }
}
