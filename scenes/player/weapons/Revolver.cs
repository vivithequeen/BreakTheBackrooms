using Godot;
using System;

public partial class Revolver : Gun
{
    [Export]
    AnimatedSprite3D MuzzelFlash;

    [Export]

    Godot.Collections.Array<AnimatedSprite3D> MuzzelFlashParticles;

    public override void FireWeapon(Vector3 firePos, Vector3 bulletHit, Vector3 bulletHitNormal){
        GD.Print(MuzzelFlashParticles);

        foreach (AnimatedSprite3D n in MuzzelFlashParticles)
        {
            GD.Print(n);
            n.Play("flash");
        }



        var p = GD.Load<PackedScene>($"res://scenes/player/weapons/bullet_line.tscn");

        var a = p.Instantiate<BulletLine>();
        Global.Instance.mainScene.AddChild(a);

        a.Initialize(firePos, bulletHit);
    }
}
