using ColorCode.Scripts.Menus.Pauses;
using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Menus.Buttons.Long;

/// <summary>
/// Changing Scenes
/// </summary>
public partial class CButtonChangePause : CButtonLong
{
    #region Variables
    public enum PauseType {
        Finish,
        Pause,
        Settings
    }
    [Export] public bool TurnOffPause;
    [Export] public PauseType NewPauseName = PauseType.Pause;
    #endregion
    
    #region Signals
    protected override void OnPressed()
    {
        if (TurnOffPause)
        {
            PauseBase.Instance.QueueFree();
        }
        else
        {

            string pauseName = "";
            switch (NewPauseName)
            {
                case PauseType.Finish:
                    return;

                case PauseType.Pause:
                    pauseName = "Pause";
                    break;

                case PauseType.Settings:
                    pauseName = "Settings";
                    break;
            }

            Node parent = GetTree().Root;
            PackedScene pauseScene = GD.Load<PackedScene>(Global.Instance.ScenePaths[pauseName]);
            PauseBase pause = (PauseBase)pauseScene.Instantiate();

            if (PauseBase.Instance != null)
            {
                parent = PauseBase.Instance.GetParent();
                PauseBase.Instance.QueueFree();
            }
            else
            {
                if (NewPauseName == PauseType.Settings)
                {
                    pause.GetNode<CButtonSettings>("Buttons/Cancel").TurnOffPause = true;
                    pause.GetNode<CButtonSettings>("Buttons/Save").TurnOffPause = true;
                }
            }

            CreateNewPause(pause, parent);
        }
    }
    #endregion
    
    #region Functions
    private async void CreateNewPause(PauseBase newPause, Node parent)
    {
        if (PauseBase.Instance != null) await ToSignal(PauseBase.Instance, "tree_exited");
        if (parent is CanvasLayer && newPause.Name == "Pause")
        {
            LevelBase typedParent = (LevelBase)parent.GetParent().GetParent();
            newPause.GetNode<CButtonChangeScene>("Buttons/Restart").NewSceneName = typedParent.Level.ToString();
        }
        parent.AddChild(newPause);
    }
    #endregion
}