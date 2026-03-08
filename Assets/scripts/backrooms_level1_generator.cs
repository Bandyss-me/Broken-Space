using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;
using System.Collections.Generic;

public class backrooms_level1_generator : MonoBehaviour
{
    public GameObject wall;
    Cell[,] grid;
    public NavMeshSurface surface;

    void Start()
    {
        Generate();
        BuildWalls();
        surface.BuildNavMesh();
    }

    void Generate()
    {
        grid=new Cell[76,76];
        for (int x = 0; x < 76; x++)
            for (int y = 0; y < 76; y++)
                grid[x,y] = new Cell();
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        Vector2Int current = new Vector2Int(0,0);
        grid[0,0].visited = true;
        stack.Push(current);
        while(stack.Count > 0)
        {
            current = stack.Pop();
            List<Vector2Int> neighbors = GetUnvisitedNeighbors(current);
            if(neighbors.Count > 0)
            {
                stack.Push(current);
                Vector2Int next = neighbors[Random.Range(0, neighbors.Count)];
                RemoveWall(current, next);
                grid[next.x, next.y].visited = true;
                stack.Push(next);
            }
        }
    }

    List<Vector2Int> GetUnvisitedNeighbors(Vector2Int cell)
    {
        List<Vector2Int> list = new List<Vector2Int>();
        if(cell.x > 0 && !grid[cell.x-1,cell.y].visited)
            list.Add(new Vector2Int(cell.x-1,cell.y));
        if(cell.x < 75 && !grid[cell.x+1,cell.y].visited)
            list.Add(new Vector2Int(cell.x+1,cell.y));
        if(cell.y > 0 && !grid[cell.x,cell.y-1].visited)
            list.Add(new Vector2Int(cell.x,cell.y-1));
        if(cell.y < 75 && !grid[cell.x,cell.y+1].visited)
            list.Add(new Vector2Int(cell.x,cell.y+1));
        return list;
    }

    void RemoveWall(Vector2Int a, Vector2Int b)
    {
        if(a.x == b.x)
        {
            if(a.y > b.y)
            {
                grid[a.x,a.y].wallS = false;
                grid[b.x,b.y].wallN = false;
            }
            else
            {
                grid[a.x,a.y].wallN = false;
                grid[b.x,b.y].wallS = false;
            }
        }
        if(a.y == b.y)
        {
            if(a.x > b.x)
            {
                grid[a.x,a.y].wallW = false;
                grid[b.x,b.y].wallE = false;
            }
            else
            {
                grid[a.x,a.y].wallE = false;
                grid[b.x,b.y].wallW = false;
            }
        }
    }

    void BuildWalls()
    {
        for(int x=0;x<76;x++)
            for(int y=0;y<76;y++)
            {
                Vector3 pos = new Vector3(x*8,0,y*8);

                if(grid[x,y].wallN)
                    Instantiate(wall,pos + new Vector3(0,0,4) - new Vector3(300,0,300),Quaternion.Euler(0,90,0),transform);

                if(grid[x,y].wallE)
                    Instantiate(wall,pos + new Vector3(4,0,0) - new Vector3(300,0,300),Quaternion.identity,transform);
            }
    }
}

class Cell
{
    public bool visited = false;
    public bool wallN = true;
    public bool wallS = true;
    public bool wallE = true;
    public bool wallW = true;
}
