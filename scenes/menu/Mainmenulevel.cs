using Godot;
using System;

public partial class Mainmenulevel : Node3D
{
    [Export] AnimationPlayer player;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        player.Play("spin");
    }

}
