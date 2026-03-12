using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Menus.Buttons.Long;

/// <summary>
/// Changing Scenes
/// </summary>
public partial class CButtonChangeScene : CButtonLong
{
    #region Variables
    [Export] public string NewSceneName = "";
    #endregion
    
    #region Signals
    protected override void OnPressed()
    {
        if (NewSceneName == "") return;
        
        bool isNumeric = int.TryParse(NewSceneName, out int n);
        if (isNumeric) Global.Instance.CustomSceneTransition(Global.Instance.ScenePaths["Level"] + NewSceneName + ".tscn");
        else Global.Instance.CustomSceneTransition(Global.Instance.ScenePaths[NewSceneName]);
    }
    #endregion
}