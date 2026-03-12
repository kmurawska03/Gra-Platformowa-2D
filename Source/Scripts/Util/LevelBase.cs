using ColorCode.Scripts.Mechanics;
using ColorCode.Scripts.Menus.Buttons.Long;
using ColorCode.Scripts.Menus.Pauses;
using Godot;
using Godot.Collections;

namespace ColorCode.Scripts.Util;

public partial class LevelBase : Node2D
{
    #region Variables
    [Export] public int Level;
    [Export] public bool Star;
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        base._Ready();
        Camera2D playerCamera = Player.Instance.GetNode<Camera2D>("Camera");
        playerCamera.LimitRight = (int)GetNode<ColorRect>("Environment/Boundaries/RightWall").Position.X;
        
        Array<Node> hints = GetNode<Control>("Environment/Hints").GetChildren();
        foreach (Node node in hints)
        {
            CustomText hint = (CustomText)node;
            foreach (var input in Global.Instance.InputNames)
            {
                if (hint.BaseText.Contains(input))
                {
                    hint.Text = hint.BaseText.Replace(input, Global.Instance.SettingsData[input]);
                }
            }
        }
    }
    #endregion
    
    #region Overrides

    public override void _Input(InputEvent @event)
    {
        if (!@event.IsActionPressed("player_pause")) return;
        
        PackedScene pauseScene = GD.Load<PackedScene>(Global.Instance.ScenePaths["Pause"]);
    
        PauseBase pause = (PauseBase)pauseScene.Instantiate();
        pause.GetNode<CButtonChangeScene>("Buttons/Restart").NewSceneName = Level.ToString();
        GetNode<CanvasLayer>("Environment/HUD").AddChild(pause);
    }
    #endregion
}
