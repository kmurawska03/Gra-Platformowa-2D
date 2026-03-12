using System;
using Godot;
using ColorCode.Scripts.Mechanics;

namespace ColorCode.Scripts.Objects.Interactable;

/// <summary>
/// Object changing player's flame color
/// </summary>
public partial class Bonfire : Util.Interactable
{
    #region Variables
    [Export] private Color _flameColor;
    public bool Lit = true;
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        base._Ready();
        
        _flameColor.A = 0.5f;
        Random random = new Random();
        GetNode<AnimatedSprite2D>("Flame").Frame = random.Next(0, 8);
        
        SetColor(_flameColor);

        if (Lit) return;
        GetNode<PointLight2D>("PointLight").Visible = false;
        GetNode<AnimatedSprite2D>("Flame").Visible = false;
    }
    #endregion
    
    #region Functions
    protected override void Interact()
    {
        PointLight2D light = Player.Instance.GetNode<Node2D>("Flame").GetNode<Area2D>("Light").GetNode<PointLight2D>("PointLight");
        light.Visible = true;

        Color newColor = CalculateColor(light.Color, _flameColor);
        light.Color = newColor;
        
        AnimatedSprite2D flameSprite = Player.Instance.GetNode<Node2D>("Flame").GetNode<AnimatedSprite2D>("FlameSprite");
        flameSprite.Visible = true;
        flameSprite.SelfModulate = new Color(newColor.R, newColor.G, newColor.B, 0.5f);
    }

    private Color CalculateColor(Color playerColor, Color flameColor)
    {
        Color newColor = (playerColor is { R: 0, G: 0, B: 0 }) ? flameColor : (playerColor + flameColor)/2.0f;
        newColor.R = float.Clamp(newColor.R, 0, 1);
        newColor.G = float.Clamp(newColor.G, 0, 1);
        newColor.B = float.Clamp(newColor.B, 0, 1);
        newColor.A = 1.0f;
        
        return newColor;
    }

    public void SetColor(Color color)
    {
        GetNode<AnimatedSprite2D>("Flame").SelfModulate = color;
        GetNode<PointLight2D>("PointLight").Color = color;
    }
    #endregion
}

