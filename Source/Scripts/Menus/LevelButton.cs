using ColorCode.Scripts.Util;
using Godot;
using Godot.Collections;

namespace ColorCode.Scripts.Menus;
public partial class LevelButton : Control
{
    #region Variables
    public int Level = 1;
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        TextureButton button = GetNode<TextureButton>("Button");
        button.Pressed += OnPressed;

        HBoxContainer starsNode = GetNode<HBoxContainer>("Box/Stars");
        if (button.Disabled)
        {
            GetNode<RichTextLabel>("Box/Text").Text = "X";
            starsNode.Visible = false;
        }
        else
        {
            GetNode<RichTextLabel>("Box/Text").Text = $"{Level}";

            int levelData = Global.Instance.LevelData[$"{Level}"];
            
            if (levelData > 0) starsNode.GetNode<Sprite2D>("Sprite1").SelfModulate = new Color(0.76f, 0.66f, 0.24f);
            if (levelData > 1) starsNode.GetNode<Sprite2D>("Sprite2").SelfModulate = new Color(0.76f, 0.66f, 0.24f);
            if (levelData > 2) starsNode.GetNode<Sprite2D>("Sprite3").SelfModulate = new Color(0.76f, 0.66f, 0.24f);
        }
    }
    #endregion
    
    #region Signals
    private void OnPressed()
    {
        Global.Instance.CustomSceneTransition(Global.Instance.ScenePaths["Level"] + $"{Level}.tscn");
    }
    #endregion
}
