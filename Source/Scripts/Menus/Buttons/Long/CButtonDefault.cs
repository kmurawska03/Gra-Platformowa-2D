using ColorCode.Scripts.Util;
using Godot;
using Godot.Collections;

namespace ColorCode.Scripts.Menus.Buttons.Long;

public partial class CButtonDefault : CButtonLong
{
    #region Variables
    private Dictionary<string, string> _defaultSettingsData = new()
    {
        { "Brightness", "20" },
        { "Volume", "50" },
        { "player_left", "A" },
        { "player_right", "D" },
        { "player_up", "W" },
        { "player_interact", "E" },
        { "flame_end", "Z" },
        { "player_pause", "Escape" },
    };
    #endregion
    
    #region Signals
    protected override void OnPressed()
    {
        Global.Instance.SettingsData = _defaultSettingsData.Duplicate(true);
        
        GetParent().GetParent().GetNode<HSlider>("VBoxContainer/Adjustments/Sliders/Brightness").Value = 20;
        GetParent().GetParent().GetNode<HSlider>("VBoxContainer/Adjustments/Sliders/Volume").Value = 50;
        
        Array<Node> keys = GetParent().GetParent().GetNode<VBoxContainer>("VBoxContainer/Keybinds/Labels/Keys/Buttons").GetChildren();
        foreach (Node node in keys)
        {
            ChangeInput key = (ChangeInput)node;
            key.SetText();
        }
    }
    #endregion
}