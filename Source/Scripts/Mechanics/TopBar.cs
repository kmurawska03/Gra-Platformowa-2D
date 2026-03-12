using System;
using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Mechanics;

public partial class TopBar : Control
{
    #region Variables

    private RichTextLabel _colorLabel; 
    private ColorRect _colorRectNode; 
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        _colorLabel = GetNode<RichTextLabel>("Bar Box/Color Box/ColorLabel");
        _colorRectNode = GetNode<ColorRect>("Bar Box/Color Box/ColorRect");
        SetHints();
        Callable.From(() =>
            {
                Color flameColor = Player.Instance.StartingColor;
                _colorLabel.Text = $"R:{Math.Round(flameColor.R * 255)}  G:{Math.Round(flameColor.G * 255)}  B:{Math.Round(flameColor.B * 255)}";
                _SetColor();
            }
        ).CallDeferred();
    }
    #endregion

    #region Overrides
    public override void _Input(InputEvent @event)
    {
        if (!@event.IsActionPressed("flame_end") && !@event.IsActionPressed("player_interact")) return;
        _SetColor();
    }
    #endregion
    
    #region Functions
    private void _SetColor()
    {
        Color flameColor = Player.Instance.GetNode<PointLight2D>("Flame/Light/PointLight").Color;
        _colorLabel.Text = $"R:{Math.Round(flameColor.R * 255)}  G:{Math.Round(flameColor.G * 255)}  B:{Math.Round(flameColor.B * 255)}";

        Callable.From(() =>
            {
                _colorRectNode.SetColor(flameColor);
            }
        ).CallDeferred();
    }

    public void SetHints()
    {
        GetNode<RichTextLabel>("Bar Box/Help").Text = $"Interact: {Global.Instance.SettingsData["player_interact"]}, " +
                                                      $"Flame off: {Global.Instance.SettingsData["flame_end"]}, " +
                                                      $"Pause: {Global.Instance.SettingsData["player_pause"]}";
    }
    #endregion
}
