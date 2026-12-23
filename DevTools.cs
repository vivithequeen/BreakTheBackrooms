using Godot;
using System;
using ImGuiGodot;
using ImGuiNET;


public partial class DevTools : Node
{
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        ImGui.BeginMainMenuBar();
        ImGui.Text($"FPS: {Engine.GetFramesPerSecond()}");
        ImGui.EndMainMenuBar();
        return;
        if (ImGui.Button($"Start Level"))
        {
            Global.Instance.mainScene.CreateLevel();
        }
        if (ImGui.Button($"End Level"))
        {
            Global.Instance.mainScene.EndLevel();
        }
        if (ImGui.Button("ScreenMessageTest"))
        {
            Global.Instance.mainScene.ShowMessage("hello", 0.5f, 0.001f);
        }

        ImGui.Text($"Current Money: {Global.Instance.Money}");

        ImGui.Text($"LevelActive: {Global.Instance.mainScene.levelActive} LevelTimer: {Global.Instance.mainScene.levelTimer}");


    }
}
