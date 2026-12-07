using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataKeeper : MonoBehaviour
{
    // player score
    public static int Score { get; private set; }
    
    // player energy
    public static float Energy { get; private set; }
    
    // max energy (starting energy)
    public static float maxEnergy { get; private set; }
    
    public static int SeedRemaining { get; private set; }
    
    // holding the text component so we don't have to call GetComponent all the time
    private static TMP_Text text;
    
    // record all collected ingredients
    public static Dictionary<IngredientType, int> Ingredients { get; private set; }
    
    public static Vector3 minCoord;
    public static Vector3 maxCoord;
    
    // statistics for final summary
    public static int IceMonsterStolenCount { get; private set; }
    public static int PlantedSeedCount { get; private set; }
    public static int FireMonsterHitTime { get; private set; }

    void Awake()
    {
        // initialize map boundaries
        maxCoord = new Vector3(44, 21, 0);
        minCoord = new Vector3(-40, -19, 0);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // initialize data
        Score = 0;
        maxEnergy = 500;
        Energy = maxEnergy;
        SeedRemaining = 0;
        Ingredients = new Dictionary<IngredientType, int>();
        text = GetComponent<TMP_Text>();
        IceMonsterStolenCount = 0;
        PlantedSeedCount = 0;
        
        // initialize dictionary entries
        Ingredients[IngredientType.Radish] = 0;
        Ingredients[IngredientType.Corn] = 0;
        Ingredients[IngredientType.Orange] = 0;
        Ingredients[IngredientType.Potato] = 0;
        Ingredients[IngredientType.Strawberry] = 0;
        
        // initialize text display
        UpdateText();
    }

    // Update is called once per frame
    void Update()
    {
        // game ends when energy is less than or equal to zero
        if (Energy <= 0)
        {
            SceneManager.LoadScene("GameEndScene", LoadSceneMode.Single);
        }
        
        if(Input.GetKeyDown(KeyCode.Escape))
            SceneManager.LoadScene("GameEndScene", LoadSceneMode.Single);
    }

    public static void CollectIngredient(IngredientType ingredient, int score, IngredientGrowthState growthState)
    {
        Ingredients[ingredient]++;
        Energy -= 5;
        
        // increment the score for collecting this ingredient
        // based on its growth state when collected
        Score += growthState switch
        {
            IngredientGrowthState.Sprout => 0,
            IngredientGrowthState.Seedling => 0,
            IngredientGrowthState.Grown => score / 2,
            IngredientGrowthState.Ripe => score,
            _ => 0
        };

        if (growthState == IngredientGrowthState.Ripe)
        {
            SeedRemaining++;
        }
        
        // update text display
        UpdateText();
    }

    public static void HitByIceMonster()
    {
        var tryHitCount = 3;
        Energy -= 10;
        
        // update text display
        UpdateText();
        
        while (tryHitCount > 0)
        {
            int type = Random.Range(0, Ingredients.Count);

            if (Ingredients[(IngredientType)type] > 0)
            {
                Ingredients[(IngredientType)type]--;
                IceMonsterStolenCount++;
                return;
            }
            
            tryHitCount--;
        }
    }

    public static void HitByFireMonster()
    {
        Energy -= 5;
        FireMonsterHitTime++;
        
        // update text display
        UpdateText();
    }

    public static void Walk()
    {
        Energy -= 0.5f;
        
        // update text display
        UpdateText();
    }

    // private helper to update text display
    private static void UpdateText()
    {
        text.text = $"<color=#FF5555>Energy: {Energy} / {maxEnergy}\n</color>" +
                    $"<color=#FFD700>Score: {Score}\n</color>" +
                    $"<color=#55FF88>Seed: {SeedRemaining}</color>";
    }

    public static void PlantIngredientSeed()
    {
        SeedRemaining--;
        Energy -= 5;

        PlantedSeedCount++;
        
        UpdateText();
    }
}
