using System.Collections.Generic;
using UnityEngine;

public class IngredientGenerator : MonoBehaviour
{
    
    // map boundaries
    private Vector3 maxCoord;
    private Vector3 minCoord;
    
    // total number of ingredients generated in this map
    private int totalCountRemaining;
    
    // prefabs
    private GameObject radish;
    private GameObject corn;
    private GameObject orange;
    private GameObject potato;
    private GameObject strawberry;
    
    // store the location of all generated ingredients
    // this prevents ingredients overlapping
    private List<Vector3> IngredientCoords;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totalCountRemaining = 150;
        IngredientCoords = new List<Vector3>(); 

        // initialize map boundaries
        // initialize map boundaries
        maxCoord = DataKeeper.maxCoord;
        minCoord = DataKeeper.minCoord;
        
        // load prefab files
        radish = Resources.Load("RadishPrefab") as GameObject;
        corn = Resources.Load("CornPrefab") as GameObject;
        orange = Resources.Load("OrangePrefab") as GameObject;
        potato = Resources.Load("PotatoPrefab") as GameObject;
        strawberry = Resources.Load("StrawberryPrefab") as GameObject;

        while (totalCountRemaining > 0)
        {
            GenerateRandom();
        }
    }

    void Update()
    {
        while(totalCountRemaining > 0)
            GenerateRandom();
    }

    // randomly generate ingredients in the map
    void GenerateRandom()
    {
        // random position
        int randomX = (int)Random.Range(minCoord.x, maxCoord.x);
        int randomY = (int)Random.Range(minCoord.y, maxCoord.y);
        var position = new Vector3(randomX, randomY, -1.2f);
        
        // random type of a new ingredient
        int type = (int)Random.Range(0, 5);

        bool generateSuccess = TryGenerate(position, type);
        if (generateSuccess)
            totalCountRemaining--;
    }
    
    // generate new ingredient at the given position
    // does not allow for overlap with existing ingredients
    public bool GenerateAt(Vector3 position)
    {
        // random type of a new ingredient
        int type = (int)Random.Range(0, 5);
        
        // reset z axis to be uniform
        position = new Vector3(position.x, position.y, -1.2f);
        
        return TryGenerate(position, type);
    }

    bool TryGenerate(Vector3 position, int type)
    {
        // this position isn't already occupied by another ingredient
        if (!IngredientCoords.Contains(position))
        {
            IngredientCoords.Add(position); // store the position of this ingredient
            switch (type)
            {
                case 0:
                    var newRadish = Instantiate(radish, position, Quaternion.identity);
                    newRadish.GetComponent<Ingredient>().SetData(IngredientType.Radish, 5);
                    break;
                case 1:
                    var newCorn = Instantiate(corn, position, Quaternion.identity);
                    newCorn.GetComponent<Ingredient>().SetData(IngredientType.Corn, 10);
                    break;
                case 2:
                    var newOrange = Instantiate(orange, position, Quaternion.identity);
                    newOrange.GetComponent<Ingredient>().SetData(IngredientType.Orange, 20);
                    break;
                case 3:
                    var newPotato = Instantiate(potato, position, Quaternion.identity);
                    newPotato.GetComponent<Ingredient>().SetData(IngredientType.Potato, 10);
                    break;
                case 4:
                    var newStrawberry = Instantiate(strawberry, position, Quaternion.identity);
                    newStrawberry.GetComponent<Ingredient>().SetData(IngredientType.Strawberry, 30);
                    break;
            }
            return true;
        }
        
        return false;
    }

    public void RemoveCoord(Vector3 position)
    {
        IngredientCoords.Remove(position);
        totalCountRemaining++;
    }
}
