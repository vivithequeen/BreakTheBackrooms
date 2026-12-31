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

        if (!Global.Instance.mainSceneReady) { ImGui.EndMainMenuBar(); return; }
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
        ImGui.EndMainMenuBar();
        CheatsUI();
    }

    private bool IsGodMode = false;
    private bool IsFreeCam = false;
    private bool IsGhostCam = false;
    private bool IsFullBright = false;

    public void CheatsUI(){
        ImGui.Begin("Cheats");

        if (ImGui.Checkbox("God Mode", ref IsGodMode))
        {

        }
        if (ImGui.Checkbox("Free Cam", ref IsFreeCam))
        {

        }
        if (ImGui.Checkbox("Ghost Cam", ref IsGhostCam))
        {

        }
        if (ImGui.Checkbox("Full Bright", ref IsFullBright)){

        }


        ImGui.SetNextWindowSize(new System.Numerics.Vector2(480, 300), ImGuiCond.FirstUseEver);


        SubViewport FeedViewport = Global.Instance.mainScene.CheatMinimap;

        var avail = ImGui.GetContentRegionAvail();
        var size = new Vector2I((int)avail.X, (int)avail.Y);

        // match the render resolution to the window
        if (size.X > 1 && size.Y > 1 && FeedViewport.Size != size)
            FeedViewport.Size = size;

        ImGuiGD.SubViewport(FeedViewport);

        ImGui.End();


    }
}
