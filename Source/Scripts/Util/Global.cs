using System;
using System.Collections.Generic;
using ColorCode.Scripts.Globals;
using ColorCode.Scripts.Mechanics;
using ColorCode.Scripts.Util.OpenGL;
using Godot;
using Godot.Collections;

namespace ColorCode.Scripts.Util;

/// <summary>
/// Singleton with global variables and settings
/// </summary>
public partial class Global : Node2D
{
    #region Variables
    public static Global Instance { get; private set; }
    public int LevelCount = 5;

    public Godot.Collections.Dictionary<string, string> ScenePaths = new()
    {
        { "Main Menu", "res://Scenes/Menus/main_menu.tscn" },
        { "Level Select", "res://Scenes/Menus/level_select.tscn" },
        { "Level Finish", "res://Scenes/Menus/Pauses/level_finish.tscn" },
        { "Level", "res://Scenes/Levels/lvl" },
        
        { "Pause", "res://Scenes/Menus/Pauses/pause.tscn"},
        { "Settings", "res://Scenes/Menus/Pauses/settings.tscn"},
        
        { "Level Button", "res://Scenes/Menus/Elements/level_button.tscn" },
        
        { "Object Sheet", "res://Assets/Sheets/ObjectSheet.png"}
    };

    public int[] LevelTimeData = 
    {
        600, 1, 10,
        15, 1, 0
    };

    public Godot.Collections.Dictionary<string, int> LevelData = new();

    public readonly List<string> InputNames = new() {"player_left", "player_right", "player_up", "player_interact", "flame_end", "player_pause"};
    public Godot.Collections.Dictionary<string, string> SettingsData = new()
    {
        { "Brightness", "20" },
        { "Volume", "50" },
        { "player_left", "A" },
        { "player_right", "D" },
        { "player_up", "W" },
        { "player_interact", "E" },
        { "flame_end", "Z" },
        { "player_pause", "Escape" },
    };
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        Instance = this;
        _LoadGame();
        LoadSettings();
        ChangeInputMap();
    }
    #endregion

    #region Signals
    public override void _Notification(int what)
    {
        if (what != NotificationWMCloseRequest) return;
        SaveGame();
        GetTree().Quit();
    }
    #endregion
    
    #region Functions

    public void SaveGame()
    {
        FileAccess saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);
        string jsonData = Json.Stringify(LevelData);
        saveFile.StoreLine(jsonData);
    }
    private void _LoadGame()
    {
        if (!FileAccess.FileExists("user://savegame.save"))
        {
            CreateLevelData();
            return;
        }

        FileAccess saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Read);

        while (saveFile.GetPosition() < saveFile.GetLength())
        {
            string jsonString = saveFile.GetLine();
            Json json = new Json();

            Error parseResult = json.Parse(jsonString);
            if (parseResult != Error.Ok)
            {
                GD.Print($"JSON Parse Error: {json.GetErrorMessage()} in {jsonString} at line {json.GetErrorLine()}");
                continue;
            }

            Godot.Collections.Dictionary<string, int> saveData = (Godot.Collections.Dictionary<string, int>)json.Data;
            LevelData = saveData;
            if (saveData.Count < LevelCount) CreateLevelData();
        }
        
    }

    public void SaveSettings()
    {
        FileAccess saveFile = FileAccess.Open("user://savesettings.save", FileAccess.ModeFlags.Write);
        string jsonData = Json.Stringify(SettingsData);
        saveFile.StoreLine(jsonData);
        saveFile.Close();
    }
    public void LoadSettings()
    {
        if (!FileAccess.FileExists("user://savesettings.save")) return;
        
        FileAccess saveFile = FileAccess.Open("user://savesettings.save", FileAccess.ModeFlags.Read);
        SettingsData = new Godot.Collections.Dictionary<string, string>();
        
        while (saveFile.GetPosition() < saveFile.GetLength())
        {
            string jsonString = saveFile.GetLine();
            Json json = new Json();

            Error parseResult = json.Parse(jsonString);
            if (parseResult != Error.Ok)
            {
                GD.Print($"JSON Parse Error: {json.GetErrorMessage()} in {jsonString} at line {json.GetErrorLine()}");
                continue;
            }

            Godot.Collections.Dictionary<string, string> saveData = (Godot.Collections.Dictionary<string, string>)json.Data;
            SettingsData = saveData;
        }
        if (SettingsData.Count == 0) SettingsData = new()
        {
            { "Brightness", "20" },
            { "Volume", "50" },
            { "player_left", "A" },
            { "player_right", "D" },
            { "player_up", "W" },
            { "player_interact", "E" },
            { "flame_end", "Z" },
            { "player_pause", "Escape" },
        };
        
        ChangeInputMap();
        if (ScreenBrightness.Instance != null) ScreenBrightness.Instance.ChangeBrightness(double.Parse(SettingsData["Brightness"]));
        
        saveFile.Close();
    }
    
    public void CreateLevelData()
    {
        for (int i = LevelData.Count + 1; i <= LevelCount; i++)
        {
            LevelData.Add($"{i}", 0);
        }
    }

    public void ChangeInputMap()
    {
        foreach (string input in InputNames)
        {
            InputMap.ActionEraseEvents(input);
            
            InputEventKey newEvent = new();
            newEvent.PhysicalKeycode = (Key)Enum.Parse(typeof(Key), SettingsData[input], ignoreCase: true);
            InputMap.ActionAddEvent(input,  newEvent);
        }
        
        LevelBase levelBase = GetNodeOrNull<LevelBase>("/root/Level");

        if (levelBase == null) return;

        levelBase.GetNode<TopBar>("Environment/HUD/TopBar").SetHints();
        Array<Node> hints = levelBase.GetNode<Control>("Environment/Hints").GetChildren();
        foreach (Node node in hints)
        {
            CustomText hint = (CustomText)node;
            foreach (var input in InputNames)
            {
                if (hint.BaseText.Contains(input))
                {
                    hint.Text = hint.BaseText.Replace(input, SettingsData[input]);
                }
            }
        }
    }

    public void CustomSceneTransition(string filePath)
    {
        if (Transition.Instance.IsAnimating) return;

        Transition.Instance.StartAnimation();
        GetTree().ChangeSceneToFile(filePath);
        Transition.Instance.OnFramePostDraw();

    }
    #endregion
}