using Godot;
using System;

public partial class BulletLine : Node3D
{
    MeshInstance3D line;
    public void Initialize(Vector3 startPos, Vector3 endPos)
    {
        line = GetNode<MeshInstance3D>("line");

        line.Mesh = new CylinderMesh();


        Vector3 p = line.Position;
        p.Z = startPos.DistanceTo(endPos) / -2;
        line.Position = p;
        CylinderMesh m = (CylinderMesh)line.Mesh;

        m.TopRadius = 0.05f;
        m.BottomRadius = 0.05f;

        StandardMaterial3D s = new StandardMaterial3D();
        s.AlbedoColor = new Color(255, 255, 0);
        s.EmissionEnabled = true;
        s.Emission = new Color(255, 255, 0);
        s.DisableReceiveShadows = true;
        m.Material = s;

        GlobalPosition = startPos;
        m.Height = startPos.DistanceTo(endPos);

        LookAt(endPos);

        GD.Print("im alive!");



        AnimationPlayer anim = GetNode<AnimationPlayer>("AnimationPlayer");
        anim.Play("run");
    }

}
