using ColorCode.Scripts.Mechanics;
using ColorCode.Scripts.Objects.Interactable;
using Godot;

namespace ColorCode.Scripts.Menus.Pauses;

/// <summary>
/// Base class for all pause menus. Only one Pause Menu can exist at a time
/// </summary>
public partial class PauseBase : Control
{
    #region Variable
    public static PauseBase Instance { get; private set; }
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        if (Instance == null) Instance = this;
        else this.QueueFree();

        if (Instance.Name == "LevelFinish" && Player.Instance != null && Player.Instance.GetNode<PointLight2D>("Flame/Light/PointLight").Visible)
        {
            Color playerColor = Player.Instance.GetNode<PointLight2D>("Flame/Light/PointLight").Color;
            GetNode<Bonfire>("Stars/Finished").SetColor(playerColor);
            GetNode<Bonfire>("Stars/NoHints").SetColor(playerColor);
            GetNode<Bonfire>("Stars/Timer").SetColor(playerColor);
        }

        GetTree().Paused = true;
    }
    #endregion
    
    #region Destructor
    public override void _ExitTree()
    {
        if (Instance == this) Instance = null;

        GetTree().Paused = false;
    }
    #endregion
    
    #region Overrides
    public override void _Input(InputEvent @event)
    {
        if (!@event.IsActionPressed("player_pause") 
            || Instance.Name != "Pause") return;

        Instance.QueueFree();
    }
    #endregion
}
