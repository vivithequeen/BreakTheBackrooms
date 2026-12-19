using Godot;
using System;

public partial class Gun : Node3D
{

    [Export] public float BulletDamage;//damage per bullet
    [Export] public float BulletAmount;
    [Export] public float debounceTime;

    [Export] public AnimationPlayer shootAnim;


    virtual public void FireWeapon(Vector3 firePos, Vector3 bulletHit, Vector3 bulletHitNormal){

    }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    virtual public void shootAnimation(){
        shootAnim.Play("shoot");
    }
}
