using ColorCode.Scripts.Globals;
using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Menus.Buttons.Long;

public partial class CButtonSettings : CButtonChangePause
{
    #region Variables
    [Export] private bool _save;
    #endregion
    
    #region Signals
    protected override void OnPressed()
    {
        base.OnPressed();
        if (_save)
        {
            Global.Instance.ChangeInputMap();
            Global.Instance.SaveSettings();
        }
        else
        {
            Global.Instance.LoadSettings();
        }
    }
    #endregion
}
