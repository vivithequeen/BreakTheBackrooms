using System;
using Godot;
public partial class Projectile: Area3D
{
    Variant TargetClass;

    Vector3 velocity;
    public float speed = 0;

    public void Initialize(Vector3 initpos, Vector3 direction){
        GlobalPosition = initpos;
        velocity = direction * speed;
    }
	public override void _PhysicsProcess(double delta)
    {
        GlobalPosition += velocity;
	}
}
