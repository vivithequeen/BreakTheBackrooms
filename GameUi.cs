using Godot;
using System;

public partial class GameUi : CanvasLayer
{
    Label timer;
    public Label bigText;
    public Label interact;

    public TextureRect CrossHair;

    public override void _Ready(){
        timer = GetNode<Label>("timer");
        bigText = GetNode<Label>("CenterContainer/Label");
        interact = GetNode<Label>("interact/Label");
        CrossHair = GetNode<TextureRect>("CenterContainer2/TextureRect");
        Global.Instance.gameUi = this;

    }
    public override void _Process(double delta)
    {
        timer.Visible = Global.Instance.mainScene.levelActive;
        timer.Text = $"{Math.Round(Global.Instance.mainScene.levelTimer, 1)}";
    }

    public void SetInteractLabel(String t){
        interact.Text = t;
    }
}
