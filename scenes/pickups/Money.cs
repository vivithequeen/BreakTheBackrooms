using Godot;
using System;

public partial class Money : Pickups
{
    AnimationPlayer anim;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        anim = GetNode<AnimationPlayer>("AnimationPlayer");
        anim.Play("idle");
	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {

    }
    public void _on_area_3d_body_entered(Node3D body){
        if (body is Player){
            Global.Instance.Money += 10;
            //play sound and whtnot
        }
    }
}
