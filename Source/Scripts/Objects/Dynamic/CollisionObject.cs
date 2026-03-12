using ColorCode.Scripts.Mechanics;
using Godot;

namespace ColorCode.Scripts.Objects.Dynamic;
/// <summary>
/// Base class for all collision objects
/// </summary>
public partial class CollisionObject : StaticBody2D
{
    #region Variables

    [Export] public Color CollisionColor;
    private Sprite2D _sprite;
    private CollisionShape2D _lightDetection;
    
    private Node2D _playerFlame;
    private bool _isFading;
    private float _minFadeDistance = 30f;
    private float _maxFadeDistance = 200f;

    #endregion

    #region Constructor
    public override void _Ready()
    {
        // Player flame detection
        Area2D lightArea = GetNode<Area2D>("LightDetection");
        lightArea.AreaEntered += OnAreaEntered;
        lightArea.AreaExited += OnAreaExited;
        
        Area2D collisionArea = GetNode<Area2D>("CollisionDetection");
        collisionArea.BodyEntered += OnBodyEntered;
        collisionArea.BodyExited += OnBodyExited;
        
        _lightDetection = lightArea.GetNode<CollisionShape2D>("Circle");
        
        _sprite = GetNode<Sprite2D>("Sprite");
        _sprite.Modulate = CollisionColor;
    }
    #endregion
    
    #region Game Loop
    public override void _Process(double delta)
    {
        if (!_isFading) return;
        float distance = _lightDetection.GlobalPosition.DistanceTo(_playerFlame.GlobalPosition);
        float newAlpha = Mathf.Clamp((distance - _minFadeDistance) / (_maxFadeDistance - _minFadeDistance), 0f, 1f);
        
        _sprite.Modulate = new Color(_sprite.Modulate.R, _sprite.Modulate.G, _sprite.Modulate.B, newAlpha);
    }
    #endregion
    
    #region Signals
    
    private void OnAreaEntered(Area2D area)
    {
        if (area.Name != "Light") return;
        Player.Instance.ShinesOn.Add(this);
        
        Color areaColor = area.GetNode<PointLight2D>("PointLight").Color;
        areaColor.A = 1;
        
        Vector3 colorCheck = new Vector3(
            float.Abs(areaColor.R - CollisionColor.R), 
            float.Abs(areaColor.G - CollisionColor.G), 
            float.Abs(areaColor.B - CollisionColor.B)
            );
        
        // Color check
        if (colorCheck.X >= 0.01 || colorCheck.Y >= 0.01 || colorCheck.Z >= 0.01) return;
        MakeInvisible();
    }

    private void OnAreaExited(Area2D area)
    {
        if (area.Name != "Light") return;
        Player.Instance.ShinesOn.Remove(this);
        MakeVisible();
    }
    
    private void OnBodyEntered(Node2D body)
    {
        if (body.Name == "Player" && Player.Instance != null) Player.Instance.InCollisionWith.Add(this);
    }
    
    private void OnBodyExited(Node2D body)
    {
        if (body.Name == "Player" && Player.Instance != null) Player.Instance.InCollisionWith.Remove(this);
    }
    #endregion
    
    #region Functions
    private void MakeInvisible()
    {
        SetCollisionLayerValue(1, false);
        SetCollisionLayerValue(2, true);
        _isFading = true;
        
        _playerFlame ??= Player.Instance.GetNode<Node2D>("Flame");
    }
    public void MakeVisible()
    {
        SetCollisionLayerValue(1, true);
        SetCollisionLayerValue(2, false);
        _sprite.Modulate = new Color(_sprite.Modulate.R, _sprite.Modulate.G, _sprite.Modulate.B);

        _isFading = false;
    }
    #endregion
}