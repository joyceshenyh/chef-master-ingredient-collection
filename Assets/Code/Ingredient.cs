using System;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public enum IngredientType
{
    Radish,
    Corn,
    Potato,
    Orange,
    Strawberry
}

public enum IngredientGrowthState
{
    Sprout,
    Seedling,
    Grown,
    Ripe
}

public class Ingredient : MonoBehaviour
{
    // the score collecting a Ripe ingredient of this type will give
    public int Score { get; private set; }
    
    // the type of this ingredient
    public IngredientType Type { get; private set;}
    
    // the current growth state of this ingredient
    // collecting a fully grown ingredient gives the full score
    // if player try to collect it early, it will give them fewer score points
    public IngredientGrowthState GrowthState { get; private set; }
    
    // array to contain the four growth state sprites
    // ingredient apperance will change as it grows
    [SerializeField] private Sprite[] GrowthStateSprites;

    // the growth rate of this particular ingredient
    // larger values gives faster growth
    // it should be a threshold value between 0.2 and 0.5
    private float growthRate;
    
    // the last time this ingredient has attempted to grow
    // so they don't instantly become ripe
    private float lastAttemptedGrowthTime;
    
    // is the player currently standing on top of this ingredient?
    // player can only collect the ingredient on their current grid
    private bool isPlayerInside;

    public void SetData(IngredientType type, int score) // initializing fields
    {
        Type = type;
        Score = score;
        GrowthState = IngredientGrowthState.Sprout; // every ingredient start as a sprout
        RenderGrowthState(); // render sprout sprite
        
        // generate a random growth rate threshold based on the type of this ingredient
        // some types grow slower than others...
        growthRate = Type switch
        {
            IngredientType.Radish => Random.Range(0.7f, 1f),
            IngredientType.Corn => Random.Range(0.4f, 0.7f),
            IngredientType.Potato => Random.Range(0.4f, 0.7f),
            IngredientType.Orange => Random.Range(0.3f, 0.5f),
            IngredientType.Strawberry => Random.Range(0.15f, 0.25f),
            _ => Random.Range(0,1)
        };
        
        lastAttemptedGrowthTime = Time.time + Random.Range(0f, 3f); // initial growth time
        isPlayerInside = false;
    }
    
    // when player enter the trigger collider of this ingredient
    // they are standing right on top of it
    // update the boolean field for this information (allows for attempting collection)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            isPlayerInside = true;
    }
    
    // the player has left the block of this ingredient
    // update the boolean field, they can no longer collect this ingredient now
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            isPlayerInside = false;
    }

    void Update()
    {
        if (isPlayerInside)
            TryCollect();
        
        TryGrow();
    }
    
    // attempt to collect this ingredient
    // conditions: remaining energy >= 5, and the player must press E
    private void TryCollect()
    {
        if (DataKeeper.Energy < 5) return; // not enough energy, can't collect
        
        if (Input.GetKeyDown(KeyCode.E))
        {
            //Debug.Log($"Collecting {Type}");
            DataKeeper.CollectIngredient(Type, Score, GrowthState);
            FindAnyObjectByType<IngredientGenerator>().RemoveCoord(transform.position);
            
            // play an ingredient collection sound
            var ingredientCollectSound = Resources.Load<AudioClip>("toggle_002");
            Camera.main.GetComponent<AudioSource>().PlayOneShot(ingredientCollectSound, 5);
            
            // destroy this game object
            Destroy(gameObject);
        }
    }

    private void TryGrow()
    {
        // this ingredient is already fully grown
        if (GrowthState == IngredientGrowthState.Ripe) return;
        
        // if it is not yet fully grown,
        // attempt to grow this ingredient every 3 seconds
        if (Time.time > lastAttemptedGrowthTime + 3)
        {
            lastAttemptedGrowthTime = Time.time;
            
            // random number between zero and one
            float randomGrowthFactor = Random.Range(0f, 1f);
            
            // random number is smaller than our threshold!
            // this ingredient can grow one stage
            if (randomGrowthFactor <= growthRate)
            {
                GrowthState++;
                RenderGrowthState();
            }
        }
    }

    private void RenderGrowthState()
    {
        // find the correct sprite based on the current growth state
        Sprite sprite = GrowthStateSprites[(int)GrowthState];
        
        // render this growth state sprite
        GetComponentInChildren<SpriteRenderer>().sprite = sprite;
    }
}    
