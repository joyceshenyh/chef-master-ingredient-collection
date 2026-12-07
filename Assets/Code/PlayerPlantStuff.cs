using System;
using UnityEngine;

public class PlayerPlantStuff : MonoBehaviour
{
    void Update()
    {
        TryPlantStuff();
    }

    private void TryPlantStuff()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            // has remaining seeds
            if (DataKeeper.SeedRemaining > 0)
            {
                // try plant
                bool generateSuccess = FindAnyObjectByType<IngredientGenerator>().GenerateAt(transform.position);
                
                // the player's current position isnt planted yet, plant a new ingredient
                if (generateSuccess)
                {
                    // decrement seed count
                    DataKeeper.PlantIngredientSeed();
                    
                    // play a plant stuff sound
                    var plantStuffSound =  Resources.Load<AudioClip>("confirmation_001");
                    Camera.main.GetComponent<AudioSource>().PlayOneShot(plantStuffSound, 5);
                }
            } 
        }
    }
}
