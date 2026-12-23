using Godot;
using System;

public partial class EntityProjectile : Area3D
{
    Vector3 velocity;
    float speed = 0.1f;

    public void Initialize(Vector3 initpos, Vector3 direction){
        GlobalPosition = initpos;
        velocity = direction * speed;
    }
	public override void _PhysicsProcess(double delta)
    {
        GlobalPosition += velocity;
	}
}
