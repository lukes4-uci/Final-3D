using Unity.VisualScripting;
using UnityEngine;

// Add an enum to represent an item's rarity.

public enum CollectableRarity
{
    common, 
    uncommon, 
    rare
}

public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.

    private Collider[] _colliders = new Collider[2];
    private Rigidbody _rigidbody;
    private GameController _gameController;

    [SerializeField] private CollectableRarity rarity = CollectableRarity.common;

    // ------------------------------------------------------------------------
    private void Start ()
    {
        _gameController = FindFirstObjectByType<GameController>();
        _colliders[0] = gameObject.GetComponent<BoxCollider>();
        _colliders[1] = gameObject.GetComponent<CapsuleCollider>();
        _rigidbody = gameObject.GetComponent<Rigidbody>();
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Collect (GameObject parent)
    {
        // Set the new parent and position of the Collectable.
        gameObject.transform.SetParent(parent.transform);
        gameObject.transform.position = parent.transform.position;
        // Disable all of this object's colliders.
        foreach(Collider collider in _colliders)
        {
            collider.enabled = false;
        }

        // This line sets the rigidbody to kinematic so it'll stop using physics.
        // (You don't need to change this.)
        _rigidbody.isKinematic = true;

        // Tell the GameController that we collected this item.
        _gameController.CollectItem(rarity);
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop (Vector3 newPos)
    {
        // Reset this object's parent so it's no longer attached to the Katamari,
        gameObject.transform.SetParent(null);
        //  and give it a new position ABOVE the Katamari sphere.
        gameObject.transform.position = newPos;
        

        // Enable all of this object's colliders.
        foreach(Collider collider in _colliders)
        {
            collider.enabled = true;
        }
        

        // This line sets the rigidbody to kinematic so it'll start using physics again.
        // (You don't need to change this.)
        _rigidbody.isKinematic = false;

        // Add a force to the rigidbody to make it fly upwards.
        _rigidbody.AddForce(Vector3.up);

        // Tell the UI that we removed this item.
        _gameController.RemoveItem(rarity);
        
    }
}