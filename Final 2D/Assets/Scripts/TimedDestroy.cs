using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    private float _lifetimeEx = 0.833f;

    private void Update()
    {
        _lifetimeEx -= Time.deltaTime;
        if (_lifetimeEx < 0.0f)
        {
            Destroy(gameObject);
        }
    }



}
