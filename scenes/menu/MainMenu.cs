using Godot;
using System;

public partial class MainMenu : Control
{

    private void _on_quit_pressed()
    {
        GetTree().Quit();

    }

	private void _on_play_pressed(){
        GetTree().ChangeSceneToFile("res://master.tscn");
	}
}
