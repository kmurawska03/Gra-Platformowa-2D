using Godot;

namespace ColorCode.Scripts.Util;

public partial class CustomText : RichTextLabel
{
    #region Variables
    public string BaseText;
    #endregion
    
    #region Constructor

    public override void _Ready()
    {
        BaseText = Text;
    }

    #endregion
}
