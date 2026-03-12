using System;
using ColorCode.Scripts.Mechanics;
using ColorCode.Scripts.Util;
using ColorCode.Scripts.Menus.Buttons.Long;
using Godot;

namespace ColorCode.Scripts.Objects.Interactable;

/// <summary>
/// Object finishing the level
/// </summary>
public partial class Exit : Util.Interactable
{
    #region Functions
    protected override void Interact()
    {
        PackedScene finishScene = GD.Load<PackedScene>(Global.Instance.ScenePaths["Level Finish"]);
        
        Control levelFinish = (Control)finishScene.Instantiate();
        CButtonChangeScene restartButton = levelFinish.GetNode<CButtonChangeScene>("Buttons/Restart");
        CButtonChangeScene nextButton = levelFinish.GetNode<CButtonChangeScene>("Buttons/Next");
        LevelBase parentLevel = (LevelBase)GetParent().GetParent().GetParent();
        
        restartButton.NewSceneName = $"{parentLevel.Level}";

        if (parentLevel.Level == Global.Instance.LevelCount) nextButton.Visible = false;
        else nextButton.NewSceneName = $"{parentLevel.Level + 1}";
        
        //Level Beaten Conditions
        int newStarCount = 0;
        newStarCount += 1;
            
        int timePlayed = parentLevel.GetNode<CustomTimer>("Environment/HUD/TopBar/Bar Box/ColorRect/TimerLabel").TimePlayed;
        if (timePlayed <= Global.Instance.LevelTimeData[parentLevel.Level - 1])
        {
            newStarCount += 1;
        }
        else
        {
            levelFinish.GetNode<Bonfire>("Stars/Timer").Lit = false;

            int timeReq = Global.Instance.LevelTimeData[parentLevel.Level - 1];
            double minutes = Math.Floor(timeReq / 60.0);
            double seconds = timeReq % 60;
            levelFinish.GetNode<RichTextLabel>("Stars/TimeReq").Text = $"{(int)minutes}:{(int)seconds:D2}";
            levelFinish.GetNode<RichTextLabel>("Stars/TimeReq").Visible = true;
            
        }

        if (parentLevel.Star)
        {
            levelFinish.GetNode<Bonfire>("Stars/NoHints").Lit = true;
            newStarCount += 1;
        }
        else
        {
            levelFinish.GetNode<Sprite2D>("Stars/Star").Visible = true;
            levelFinish.GetNode<Bonfire>("Stars/NoHints").Lit = false;
        }
        
        if (newStarCount > Global.Instance.LevelData[$"{parentLevel.Level}"]) Global.Instance.LevelData[$"{parentLevel.Level}"] = newStarCount;
            
        parentLevel.GetNode<CanvasLayer>("Environment/HUD").AddChild(levelFinish);
    }
    #endregion
}