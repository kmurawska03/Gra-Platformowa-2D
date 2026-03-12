using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Menus.Buttons;

public partial class ChangeInput : Button
{
    #region Variables
    [Export] private string _action = "";
    private string _input = "";

    private RichTextLabel _text;
    private AtlasTexture _texture;
    
    private bool _editing;

    private float _x = 1770.0f;
    private float _width = 150.0f;
    private float _height = 100.0f;
    
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        _text = GetNode<RichTextLabel>("Text");
        _texture = (AtlasTexture)GetNode<NinePatchRect>("Texture").Texture.Duplicate();
        GetNode<NinePatchRect>("Texture").Texture = _texture;
        
        _input = Global.Instance.SettingsData[_action];
        _text.Text = _input;
        
        Pressed += _OnPressed;
        
        FocusExited += _OnFocusLost;
        ButtonDown += _OnButtonDown;
        MouseEntered += _OnMouseEnter;
        MouseExited += _OnMouseExited;
    }
    #endregion
    
    #region Signals
    private void _OnPressed()
    {
        _texture.Region = new Rect2(_x, 1180, _width, _height);
        _editing = true;
    }

    private void _OnButtonDown()
    {
        if(!_editing) _texture.Region = new Rect2(_x, 1280, _width, _height);
    }

    private void _OnFocusLost()
    {
        _texture.Region = new Rect2(_x, 1080, _width, _height);
        _editing = false;
    }
    
    private void _OnMouseEnter()
    {
        if(!_editing) _texture.Region = new Rect2(_x, 1380, _width, _height);
    }
    
    private void _OnMouseExited()
    {
        if(!_editing) _texture.Region = new Rect2(_x, 1080, _width, _height);
    }
    #endregion
    #region Functions
    public void SetText()
    {
        _input = Global.Instance.SettingsData[_action];
        _text.Text = _input;
    }
    #endregion
    
    #region Overrides
    public override void _Input(InputEvent @event)
    {
        if (!_editing) return;
        
        string keyString;
        
        if (@event is InputEventKey) keyString = ((InputEventKey)@event).PhysicalKeycode.ToString();
        else return;
        
        if (keyString == "") return;
        
        foreach (string input in Global.Instance.InputNames)
        {
            if (Global.Instance.SettingsData[input] == keyString) return;
        }

        _input = keyString;
        _text.Text = keyString;
        Global.Instance.SettingsData[_action] = keyString;
        
        ReleaseFocus();
    }
    #endregion
}
