using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecursiveDFS : MazeLogic
{

    public override void GenerateMaps()
    {
        Generate(5, 5);
    }

    void Generate(int x, int z)
    {
        if (CountSquareNeighbours(x, z) >= 2) return;
        map[x, z] = 0;

        Generate(x + 1, z);
        Generate(x - 1, z);
        Generate(x, z + 1);
        Generate(x, z - 1);
    }// Start is called before the first frame update
    
}
