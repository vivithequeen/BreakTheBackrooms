using Godot;
using System;
using System.Transactions;

public partial class Map : Node3D
{
    // 32
    public bool CreateMap(int size)
    {

        string[] pieces = {
            "puzzel_1.tscn" ,
            "puzzel_2.tscn",
            "puzzel_3.tscn" ,
            "puzzel_4.tscn" ,
            "puzzel_5.tscn" ,
        };
        StandardMaterial3D offwhite = GD.Load<StandardMaterial3D>("res://scenes/objects/OffWhiteYellow.tres");
        GD.Print(pieces);
        for (int i = 0; i < size; i++)
        {

            for (int j = 0; j < size; j++)
            {
                GD.Print(j, i, size / 2);
                if(j == size/2 && i == size/2 ){
                    continue;
                }
                string piece = pieces[(int)GD.RandRange(0, pieces.Length - 1)];

                var p = GD.Load<PackedScene>($"res://scenes//map//{piece}");

                var a = p.Instantiate<PuzzelPiece>();
                AddChild(a);

                var rng = new RandomNumberGenerator();

                a.Initialize(new Vector3(i * 32, 0, j * 32), new Vector3(0, rng.RandiRange(0, 4) * (float)Math.PI / 2, 0));
            }
        }


        return true;
    }


    public void Clear(){
        foreach (Node child in GetChildren())
            child.QueueFree();
    }


}
