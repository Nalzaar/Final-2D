using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;

    public GameObject _requiredItem;

    // ------------------------------------------------------------------------
    public void SetItem(GameObject itemObject)
    {
        // Store the required itemObject in _requiredItem.
        _requiredItem = itemObject;
        // Change our item sprite to the itemObject's SpriteRenderer's sprite.
        if (itemObject == null)
        {
            Debug.Log("Item is null");
        }
        else
        {
            Debug.Log("Item exists");
        }
        _itemImage.sprite = itemObject.GetComponent<SpriteRenderer>().sprite;
    }
    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        // Change our checkbox sprite to the filled checkbox version.
        Debug.Log("Item has been found");
        _checkImage.sprite = _filledCheckSprite;
    }

}