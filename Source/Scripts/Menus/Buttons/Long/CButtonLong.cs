using ColorCode.Scripts.Util;
using Godot;

namespace ColorCode.Scripts.Menus.Buttons.Long;

/// <summary>
/// Base for long buttons
/// </summary>
public abstract partial class CButtonLong : CustomButton
{
    #region Functions
    protected override void SetIcon()
    {
        AnimatedSprite2D iconNode = GetNode<AnimatedSprite2D>("Icon");
        iconNode.Frame = IconFrame;
        iconNode.Visible = true;
    }
    protected override void SetText()
    {
        RichTextLabel buttonText = GetNode<RichTextLabel>("Text");
        buttonText.Text = ButtonText;
        buttonText.Visible = true;
    }
    #endregion
}