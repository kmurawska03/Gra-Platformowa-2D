using System.Collections.Generic;
using Godot;
using ColorCode.Scripts.Objects.Dynamic;

namespace ColorCode.Scripts.Mechanics;

/// <summary>
/// Singleton of the Player character in the game. Handles player movement, animation, death and extinguishing the flame.
/// </summary>
public partial class Player : CharacterBody2D
{
    #region Variables
    public static Player Instance { get; private set; }

    public readonly List<CollisionObject> InCollisionWith = [];
    public readonly List<CollisionObject> ShinesOn = [];
    
    private Vector2 _startingPosition;
    [Export] public Color StartingColor;

    private float _speed = 400.0f;
    private float _jumpSpeed = -890.0f;
    private int _direction;
    private float _gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle() * 2.0f;

    private enum PlayerState
    {
        Idle,
        WalkRight,
        WalkLeft,
        JumpUp,
        JumpRight,
        JumpLeft
    }
    private PlayerState _currentState = PlayerState.Idle;
    
    private AnimationPlayer _animationPlayer;
    private AnimatedSprite2D _playerSprite;
    private Node2D _flame;
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        Instance = this;
        _startingPosition = Position;
        _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        _playerSprite = GetNode<AnimatedSprite2D>("PlayerSprite");
        _flame = GetNode<Node2D>("Flame");
    
        // Light up at the start
        if (StartingColor.A == 0) return;
        PointLight2D light = _flame.GetNode<Area2D>("Light").GetNode<PointLight2D>("PointLight");
        light.Visible = true;
        light.Color = StartingColor;
    
        AnimatedSprite2D flameSprite = _flame.GetNode<AnimatedSprite2D>("FlameSprite");
        flameSprite.Visible = true;
        flameSprite.SelfModulate = new Color(StartingColor.R, StartingColor.G, StartingColor.B, 0.5f);
    }
    #endregion
    
    #region Destructor
    public override void _ExitTree()
    {
        if (Instance == this) Instance = null;
    }
    #endregion
    
    #region Overrides
    
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("flame_end")) ExtinguishFlame();
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;
        velocity.Y += _gravity * (float)delta;
        
        PlayerState state = _currentState;

        if (IsOnFloor())
        {
            if (Input.IsActionJustPressed("player_up"))
            {
                switch (state)
                {
                    case PlayerState.Idle: state = PlayerState.JumpUp; break;
                    case PlayerState.WalkRight: state = PlayerState.JumpRight; break;
                    case PlayerState.WalkLeft: state = PlayerState.JumpLeft; break;
                }
                
                velocity.Y = _jumpSpeed;
            }
            else if (Input.IsActionPressed("player_right"))
            {
                _direction = 1;
                state = PlayerState.WalkRight;
            }
            else if (Input.IsActionPressed("player_left"))
            {
                _direction = -1;
                state = PlayerState.WalkLeft;
            }
            else
            {
                _direction = 0;
                state = PlayerState.Idle;
            }
        }
        else
        {
            if (Input.IsActionPressed("player_right"))
            {
                _direction = 1;
                state = PlayerState.JumpRight;
            }
            else if (Input.IsActionPressed("player_left"))
            {
                _direction = -1;
                state = PlayerState.JumpLeft;
            }
            else
            {
                _direction = 0;
                state = PlayerState.JumpUp;
            }
        }

        velocity.X = _direction * _speed;
        
        if (state != _currentState) ChangeState(state);
        Velocity = velocity;
        MoveAndSlide();
    }

    #endregion
    
    #region Functions
    private void ChangeState(PlayerState newState)
    {
        if (_currentState == newState) return;
        Vector2 newFlamePosition;
        switch (newState)
        {
            case PlayerState.WalkRight:
                _playerSprite.FlipH = false;
                _playerSprite.Animation = "Walk";
                _animationPlayer.Play("Walk");
                
                newFlamePosition = new Vector2(-5, _flame.Position.Y);
                _flame.Position = newFlamePosition;
                break;
            
            case PlayerState.WalkLeft:
                _playerSprite.FlipH = true;
                _playerSprite.Animation = "Walk";
                _animationPlayer.Play("Walk");
                
                newFlamePosition = new Vector2(5, _flame.Position.Y);
                _flame.Position = newFlamePosition;
                break;
            
            case PlayerState.JumpRight:
                _playerSprite.FlipH = false;
                _playerSprite.Animation = "Idle";
                _animationPlayer.Play("Idle");
                
                newFlamePosition = new Vector2(-5, _flame.Position.Y);
                _flame.Position = newFlamePosition;
                break;
            
            case PlayerState.JumpLeft:
                _playerSprite.FlipH = true;
                _playerSprite.Animation = "Idle";
                _animationPlayer.Play("Idle");
                
                newFlamePosition = new Vector2(5, _flame.Position.Y);
                _flame.Position = newFlamePosition;
                break;
            
            default:
                _playerSprite.Animation = "Idle";
                _animationPlayer.Play("Idle");
                break;
        }

        _currentState = newState;
    }

    private void ExtinguishFlame()
    {
        PointLight2D light = GetNode<Node2D>("Flame").GetNode<Area2D>("Light").GetNode<PointLight2D>("PointLight");
        light.Visible = false;
        light.Color = new Color(0, 0, 0);
        
        AnimatedSprite2D flameSprite = GetNode<Node2D>("Flame").GetNode<AnimatedSprite2D>("FlameSprite");
        flameSprite.Visible = false;
        flameSprite.SelfModulate = new Color(0, 0, 0);

        if (InCollisionWith.Count != 0)
        {
            Die();
            return;
        }

        if (ShinesOn.Count == 0) return;
        
        foreach (CollisionObject cObject in ShinesOn)
        {
            cObject.MakeVisible();
        }
        ShinesOn.Clear();
        
    }

    public void Die()
    {
        Position = _startingPosition;
        _playerSprite.FlipH = false;
        
        PointLight2D light = _flame.GetNode<Area2D>("Light").GetNode<PointLight2D>("PointLight");
        light.Visible = (StartingColor.A != 0);
        light.Color = StartingColor;
        
        AnimatedSprite2D flameSprite = _flame.GetNode<AnimatedSprite2D>("FlameSprite");
        flameSprite.Visible = (StartingColor.A != 0);
        flameSprite.SelfModulate = new Color(StartingColor.R, StartingColor.G, StartingColor.B, 0.5f);
    }
    #endregion
}
