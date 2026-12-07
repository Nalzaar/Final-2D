using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity
{
    Common, Uncommon, Rare
}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    // Add a member variable to represent this item's rarity.
    [SerializeField] private Rarity _rarity;
    private bool _wasKicked;

    //kick test
    private int _timesKicked = 0;
    //kick test

    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Set the 'was kicked' flag.
        _wasKicked = true;
        _timesKicked += 1;
        // Add the input force to the rigidbody to make the item fly.
        if (_timesKicked == 1)
        {
            _rigidbody.AddForce(force, ForceMode2D.Impulse);
            Debug.Log("force");
            // Let the GameController know this object was kicked.
            _gameController.Kicked(gameObject, _rarity);
        }
       
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If this object was kicked, explode.
        if (_wasKicked == true)
        {
            Explode();
        }
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.
        GameObject remains = Instantiate(_explosionVfxPrefab);
        remains.transform.position = transform.position;
        // Destroy this item.
        Destroy(gameObject);
    }
}
