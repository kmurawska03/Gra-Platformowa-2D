using Godot;

namespace ColorCode.Scripts.Util;

/// <summary>
/// Base class for UI buttons
/// </summary>
public abstract partial class CustomButton : TextureButton
{
    #region Variables
    [Export] protected string ButtonText = "";
    [Export] private bool _isIcon = true;
    [Export] protected int IconFrame;
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        Pressed += OnPressed;

        if (_isIcon) SetIcon();
        else SetText();
    }
    #endregion
    
    #region Functions
    protected abstract void SetIcon();
    protected abstract void SetText();
    #endregion
    
    #region Signals
    protected abstract void OnPressed();
    #endregion
}