using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TMP_Text _pointsC;
    [SerializeField] private TMP_Text _pointsU;
    [SerializeField] private TMP_Text _pointsR;
    //private string _pointsC = "common: ";
    //private string _pointsU = "uncommon: ";
    //private string _pointsR = "rare: ";
    [SerializeField] private TMP_Text _pointsFinal;
    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _pointsC.text = "common: " + commonPoints.ToString();
        _pointsU.text = "uncommon: " + uncommonPoints.ToString();
        _pointsR.text = "rare: " + rarePoints.ToString();
        _pointsFinal.text = "Final score: " + finalPoints.ToString();

    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
