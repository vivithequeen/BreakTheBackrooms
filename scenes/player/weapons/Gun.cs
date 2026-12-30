using Godot;
using System;

public partial class Gun : Node3D
{

    [Export] public float BulletDamage;//damage per bullet
    [Export] public float BulletAmount;
    [Export] public float debounceTime;
    [Export] public float spread;

    [Export] public bool automatic;
    [Export] public AnimationPlayer shootAnim;

    [Export] public Texture2D crossHairTexture;

    virtual public void FireWeapon(Vector3 firePos, Vector3 bulletHit, Vector3 bulletHitNormal)
    {
        var p = GD.Load<PackedScene>("res://scenes/projectiles/player_projectile.tscn");

        Vector3 direction = (bulletHit - firePos).Normalized();

        // Two axes perpendicular to the aim direction
        Vector3 helper = Mathf.Abs(direction.Dot(Vector3.Up)) > 0.99f ? Vector3.Right : Vector3.Up;
        Vector3 right = direction.Cross(helper).Normalized();
        Vector3 up = right.Cross(direction);

        // spread = max angle from center, in degrees
        float maxRadius = Mathf.Tan(Mathf.DegToRad(spread));

        for (int i = 0; i < BulletAmount; i++)
        {
            var a = p.Instantiate<Projectile>();
            Global.Instance.mainScene.AddChild(a);

            float theta = Global.Instance.rng.RandfRange(0, Mathf.Tau);
            float r = maxRadius * Mathf.Sqrt(Global.Instance.rng.Randf());

            Vector3 offset = right * (r * Mathf.Cos(theta)) + up * (r * Mathf.Sin(theta));

            a.Initialize(firePos, (direction + offset).Normalized());
        }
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
