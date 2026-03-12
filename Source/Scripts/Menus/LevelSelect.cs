using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Menus;
public partial class LevelSelect : Control
{
    #region Constructor
    public override void _Ready()
    {
        int levelCount = Global.Instance.LevelCount;
        
        GridContainer levelGrid = GetNode<GridContainer>("Level Grid");
        PackedScene levelButtonScene = GD.Load<PackedScene>(Global.Instance.ScenePaths["Level Button"]);

        bool lastBeatenFound = false;
        for(int i = 1; i <= levelCount; i++)
        {
            LevelButton newButton = (LevelButton)levelButtonScene.Instantiate();
            newButton.Level = i;

            if (!lastBeatenFound)
            {
                if (Global.Instance.LevelData[$"{i}"] == 0) lastBeatenFound = true;
            }
            else
            {
                newButton.GetNode<TextureButton>("Button").Disabled = true;
            }
            
            levelGrid.AddChild(newButton);
        }
    }
    #endregion
    
    
}
