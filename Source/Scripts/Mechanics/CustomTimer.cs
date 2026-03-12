using System;
using Godot;

namespace ColorCode.Scripts.Mechanics;

public partial class CustomTimer : RichTextLabel
{
    #region Variables

    private Timer _timer;
    public int TimePlayed;

    #endregion

    #region Constructor

    public override void _Ready()
    {
        _timer = GetNode<Timer>("Timer");
        _timer.Timeout += _OnTimerTimeout;
        
        _timer.WaitTime = 1.0;
        _timer.Start();
        
        _UpdateLabel();
    }

    #endregion

    #region Functions

    private void _UpdateLabel()
    {
        double minutes = Math.Floor(TimePlayed / 60.0);
        double seconds = TimePlayed % 60;
        Text = $"{(int)minutes}:{(int)seconds:D2}";
    }

    private void _OnTimerTimeout()
    {
        TimePlayed += 1;
        _UpdateLabel();
    }
    #endregion
}
