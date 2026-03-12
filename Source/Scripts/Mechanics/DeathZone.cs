using Godot;

namespace ColorCode.Scripts.Mechanics;

/// <summary>
/// Line resetting player movement to prevent infinite fall
/// </summary>
public partial class DeathZone : Area2D
{
    #region Constructor
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }
    #endregion
    
    #region Signals
    private void OnBodyEntered(Node2D body)
    {
        if (body.Name != "Player") return;
        Player.Instance.Die();
    }
    #endregion
}
