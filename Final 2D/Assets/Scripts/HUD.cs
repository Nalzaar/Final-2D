using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _timerDisplay;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TMP_Text _pointsC;
    [SerializeField] private TMP_Text _pointsU;
    [SerializeField] private TMP_Text _pointsR;
    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        foreach (GameObject item in items)
        {

            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab, _checklistParent);
            Debug.Log("Pop-up");
            

            checklistItem.SetItem(item);

            _checklistItems.Add(checklistItem);

        }
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        foreach (ChecklistItemUI objI in _checklistItems)
        {
            if (objI._requiredItem == item)
            {
                objI.FoundItem();
            }
        }
        
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.
        _pointsC.text = "common: " + commonPoints.ToString();
        _pointsU.text = "uncommon: " + uncommonPoints.ToString();
        _pointsR.text = "rare: " + rarePoints.ToString();
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
       _timerDisplay.text = timeLeft.ToString();
    }
}