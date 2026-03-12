using ColorCode.Scripts.Util;

namespace ColorCode.Scripts.Menus.Buttons.Long;

/// <summary>
/// Exit game
/// </summary>
public partial class CButtonQuit : CButtonLong
{
    #region Signals
    protected override void OnPressed()
    {
        Global.Instance.SaveGame();
        GetTree().Quit();
    }
    #endregion
}