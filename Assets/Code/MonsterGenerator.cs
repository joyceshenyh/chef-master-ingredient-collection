using UnityEngine;
using System.Collections.Generic;

public class MonsterGenerator : MonoBehaviour
{
    private Vector3 minCoord;
    private Vector3 maxCoord;
    
    public int IceMonsterCountRemaining { get; private set; }
    public int FireMonsterCountRemaining { get; private set; }
    
    private List<Vector3> MonsterCoords;
    
    private GameObject IceMonsterPrefab;
    private GameObject FireMonsterPrefab;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // initialize map boundaries
        // initialize map boundaries
        maxCoord = DataKeeper.maxCoord;
        minCoord = DataKeeper.minCoord;
        
        IceMonsterPrefab = Resources.Load("IceMonsterPrefab") as GameObject;
        FireMonsterPrefab = Resources.Load("FireMonsterPrefab") as GameObject;
        
        IceMonsterCountRemaining = 5;
        FireMonsterCountRemaining = 5;
        
        MonsterCoords = new List<Vector3>();

        while (IceMonsterCountRemaining > 0)
        {
            GenerateIceMonster();
        }

        while (FireMonsterCountRemaining > 0)
        {
            GenerateFireMonster();
        }
    }

    void GenerateIceMonster()
    {
        int randomX = (int)Random.Range(minCoord.x, maxCoord.x);
        int randomY = (int)Random.Range(-10, 10);
        
        var position = new Vector3(randomX, randomY, -0.1f);
        if (!MonsterCoords.Contains(position))
        {
            MonsterCoords.Add(position);
            Instantiate(IceMonsterPrefab, position, Quaternion.identity);
            IceMonsterCountRemaining--;
        }
    }

    void GenerateFireMonster()
    {
        int randomX = (int)Random.Range(-15, 15);
        int randomY = (int)Random.Range(minCoord.y, maxCoord.y);
        
        var position = new Vector3(randomX, randomY, -0.1f);
        if (!MonsterCoords.Contains(position))
        {
            MonsterCoords.Add(position);
            Instantiate(FireMonsterPrefab, position, Quaternion.identity);
            FireMonsterCountRemaining--;
        }
    }
}
