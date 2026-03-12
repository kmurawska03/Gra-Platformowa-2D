using System.Globalization;
using ColorCode.Scripts.Globals;
using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Menus.Pauses;

public partial class BrightnessSlider : HSlider
{
    #region Constructor
    public override void _Ready()
    {
        Value = int.Parse(Global.Instance.SettingsData["Brightness"]);
        
        ValueChanged += _OnValueChanged;
    }
    #endregion
    
    #region Signals
    private void _OnValueChanged(double value)
    {
        if (ScreenBrightness.Instance == null) return;
        Global.Instance.SettingsData["Brightness"] = value.ToString(CultureInfo.InvariantCulture);
        ScreenBrightness.Instance.ChangeBrightness(value);
    }
    #endregion
}
