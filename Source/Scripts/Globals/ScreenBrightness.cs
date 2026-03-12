using System.Globalization;
using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Globals;

public partial class ScreenBrightness : CanvasLayer
{
    #region Variables
    public static ScreenBrightness Instance { get; private set; }
    
    private ColorRect _bRect;
    private PointLight2D _bLight;
    #endregion

    #region Constructor
    public override void _Ready()
    {
        Instance = this;

        if (Global.Instance == null) return;
        
        _bRect = GetNode<ColorRect>("ColorRect");
        _bLight = GetNode<PointLight2D>("Light");
        
        ChangeBrightness(double.Parse(Global.Instance.SettingsData["Brightness"]));
    }
    #endregion
    
    #region Functions
    public void ChangeBrightness(double value)
    {
        _bRect.Color = new Color(_bRect.Color.R, _bRect.Color.G, _bRect.Color.B, (float)(0.001 * value));
        _bLight.Color = new Color(_bLight.Color.R, _bLight.Color.G, _bLight.Color.B, (float)(0.01 * value));
    }
    #endregion
}
