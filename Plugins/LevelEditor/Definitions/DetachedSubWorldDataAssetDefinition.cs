using Frosty.Controls;
using Frosty.Core.Controls;
using FrostySdk.Interfaces;
using LevelEditorPlugin.Editors;
using System.Windows.Media;
using Frosty.Core;

namespace LevelEditorPlugin.Definitions
{
    public class DetachedSubWorldDataAssetDefinition : BaseAssetDefinition
    {
        protected override ImageSource ImageIcon => Icons.DetachedSubWorldImageSource;
        protected override SvgImageData SvgIcon => Icons.DetachedSubWorldIcon;

        public override FrostyAssetEditor GetEditor(ILogger logger)
        {
            if (!Config.Get<bool>("DetachedSubWorldEditorEnabled", true))
                return null;

            return new LevelEditor(logger);
        }
    }
}
