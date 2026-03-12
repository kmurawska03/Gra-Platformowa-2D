using ColorCode.Scripts.Util;

namespace ColorCode.Scripts.Objects.Interactable;

public partial class Star : Util.Interactable
{
    #region Functions
    protected override void Interact()
    {
        LevelBase parentLevel = (LevelBase)GetParent().GetParent().GetParent();
        parentLevel.Star = true;
        QueueFree();
    }
    #endregion
}
