using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeLogic : MonoBehaviour
{
    public int width = 30; //x length
    public int depth = 30; //z length
    public GameObject Cube; //Maze Wall
    public byte[,] map;

    // Tuliskan 3 Method berikut

    void InitialiseMap() // initialise all Maps with 1
    {
        map = new byte[width, depth];
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                map[x, z] = 1; //1 = wall 0 = corridor
            }
        }
    }

    public virtual void GenerateMaps()
    {
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                if (Random.Range(0, 100) < 50)
                    map[x, z] = 0; //1 = wall 0 = corridor
            }
        }
    }

    void DrawMaps() // Draw All Value With GameObject
    {
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                if (map[x, z] == 1)
                {
                    Vector3 pos = new Vector3(x, 0, z);
                    GameObject wall = Instantiate(Cube, pos, Quaternion.identity);
                }
            }
        }
    }

    public int CountSquareNeighbours(int x, int z)
    {
        int count = 0;
        if (x <= 0 || x >= width - 1 || z <= 0 || z >= depth - 1) return 5;
        if (map[x - 1, z] == 0) count++;
        if (map[x + 1, z] == 0) count++;
        if (map[x, z + 1] == 0) count++;
        if (map[x, z - 1] == 0) count++;
        return count;
    }
    void Start()
    {
        InitialiseMap();
        GenerateMaps();
        DrawMaps();
    }
}
