using TMPro;
using UnityEngine;

public class GameEndText : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<TMP_Text>().text = $"Game Over\n"+
                                        $"<color=#258C4A>You collected {DataKeeper.Ingredients[IngredientType.Radish]} Radishes, " +
                                        $"{DataKeeper.Ingredients[IngredientType.Corn]} Corn, {DataKeeper.Ingredients[IngredientType.Potato]} Potatoes, " +
                                        $"{DataKeeper.Ingredients[IngredientType.Orange]} Oranges, and {DataKeeper.Ingredients[IngredientType.Strawberry]} Strawberries.</color>\n" +
                                        $"<color=#76CFFF>Ice Slimes had stolen {DataKeeper.IceMonsterStolenCount} ingredients from you. Oops!</color>\n" +
                                        $"<color=#FF5722>Fire Monsters' ring spell hit you {DataKeeper.FireMonsterHitTime} times.</color>\n" +
                                        $"<color=#55FF88>You have also planted {DataKeeper.PlantedSeedCount} seeds.</color>\n" +
                                        $"<color=#FF5555>Your final score: {DataKeeper.Score}. Great Work!</color>";
    }
}
