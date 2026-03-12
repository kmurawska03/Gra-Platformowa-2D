using ColorCode.Scripts.Menus.Pauses;
using ColorCode.Scripts.Util;
using Godot;
using Godot.Collections;

namespace ColorCode.Scripts.Menus.Buttons;

public partial class DeleteSave : Button
{
    #region Variables
    private AtlasTexture _texture;
    
    private bool _editing;

    private float _x = 1770.0f;
    private float _width = 150.0f;
    private float _height = 100.0f;
    
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        _texture = (AtlasTexture)GetNode<NinePatchRect>("Texture").Texture.Duplicate();
        GetNode<NinePatchRect>("Texture").Texture = _texture;

        GetNode<ConfirmationDialog>("Confirmation").Confirmed += _OnConfirmed;
        
        Pressed += _OnPressed;
        
        FocusExited += _OnFocusLost;
        ButtonDown += _OnButtonDown;
        MouseEntered += _OnMouseEnter;
        MouseExited += _OnMouseExited;
    }
    #endregion
    
    #region Signals

    private void _OnConfirmed()
    {
        Global.Instance.LevelData = new Dictionary<string, int>();
        Global.Instance.CreateLevelData();
        Global.Instance.SaveGame();

        if(PauseBase.Instance != null) PauseBase.Instance.QueueFree();
        Global.Instance.CustomSceneTransition(Global.Instance.ScenePaths["Main Menu"]);
    }
    
    private void _OnPressed()
    {
        _texture.Region = new Rect2(_x, 1180, _width, _height);
        GetNode<ConfirmationDialog>("Confirmation").Visible = true;
    }

    private void _OnButtonDown()
    {
        _texture.Region = new Rect2(_x, 1280, _width, _height);
    }

    private void _OnFocusLost()
    {
        _texture.Region = new Rect2(_x, 1080, _width, _height);
    }
    
    private void _OnMouseEnter()
    {
        _texture.Region = new Rect2(_x, 1380, _width, _height);
    }
    
    private void _OnMouseExited()
    {
        _texture.Region = new Rect2(_x, 1080, _width, _height);
    }
    #endregion
}
