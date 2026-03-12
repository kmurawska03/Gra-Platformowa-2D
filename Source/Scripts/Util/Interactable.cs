using Godot;

namespace ColorCode.Scripts.Util;

/// <summary>
/// Base class for all interactable objects (Children of node InteractableBase)
/// </summary>
public abstract partial class Interactable : Node2D
{
    #region Variables
    private bool _interactable;
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        Area2D interactionNode = GetNode<Area2D>("Interaction");
        interactionNode.BodyEntered += OnBodyEntered;
        interactionNode.BodyExited += OnBodyExited;
    }
    #endregion
    
    #region Signals
    private void OnBodyEntered(Node2D body)
    {
        if (body.Name != "Player") return;
        _interactable = true;
    }
    private void OnBodyExited(Node2D body)
    {
        if (body.Name != "Player") return;
        _interactable = false;
    }
    #endregion
    
    #region Overrides
    public override void _Input(InputEvent @event)
    {
        if (_interactable && @event.IsActionPressed("player_interact"))
        {
            Interact();
        }
    }
    #endregion

    #region Functions
    protected abstract void Interact();
    #endregion
}