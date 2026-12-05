// using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private float _radiusGrowAmount = 1.0f;
    [SerializeField] private Collider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;

    [SerializeField] private List<Collectable> _katamariCollection;
    [SerializeField] private float dropLaunch = 5;

    [SerializeField] private Collision collidedObstacle = null;
    // Add a member variable to represent a LIST of all of the Collectable 
    //      objects we've collected named _katamariCollection.
    // Then, uncomment the code in SetSpherePosition().

    // ------------------------------------------------------------------------
    // There's probably a member variable you need to declare in a built-in
    //      Unity method that runs once, before Update starts...
    

    // ------------------------------------------------------------------------
    private void OnTriggerEnter(Collider otherCollider)
    {
        // Find the Collectable Component on the object we collided with.
        // Modify this if statement to ALSO check and make sure the Collectable
        //      actually exists, since we might collide with other kinds of objects too.

        if(otherCollider.gameObject.tag == "Collectable" && otherCollider.bounds.extents.magnitude <= _katamariCollider.bounds.extents.magnitude) {
            // Grow the SPHERE OBJECT, which should be a CHILD of the Katamari object,
            //      by _radiusGrowAmount.
            // AFTER growing the sphere, call SetSpherePosition() to update the sphere's position.
            _katamariCollider.gameObject.transform.localScale += Vector3.one * _radiusGrowAmount;
            SetSpherePosition();

            // Add the new Collectable to our list of hit objects.
            Collectable newCollectable = otherCollider.gameObject.GetComponent<Collectable>();
            _katamariCollection.Add(newCollectable);
            

            // Tell the Collectable that we want to collect it.
            newCollectable.Collect(gameObject);

            // If the object has an NPC Component, let it know about being collected
            //      by calling PickUp on the NPC.
            NPC npc = newCollectable.GetComponent<NPC>();
            if(npc != null)
            {
                npc.PickUp();
            }
            

            _equipAudioSource.Play();
        }


    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter (Collision collision)
    {
        // Modify this if statement to ALSO check if we have any entries in our
        //  katamari collection.
        if(collision.gameObject.tag.Equals("Obstacle") && _katamariCollection.Count > 0 && collidedObstacle == null)
        {
            collidedObstacle = collision;
            // SHRINK the katamari SPHERE by _radiusGrowAmount.
            _katamariCollider.gameObject.transform.localScale -= Vector3.one * _radiusGrowAmount;
            // AFTER changing its size, call SetSpherePosition() to fix its position.
            SetSpherePosition();
            

            // Grab a RANDOM member of our katamari collection.
            int dropIndex = Random.Range(0, _katamariCollection.Count - 1);
            // Generate a position to drop it at- preferably by launching it far above the katamari sphere.
            // Then, DROP that Collectable.
            Collectable droppedCollectable = _katamariCollection[dropIndex];
            droppedCollectable.Drop(transform.position + Vector3.up * dropLaunch);
            _katamariCollection.RemoveAt(dropIndex);

            NPC npc = droppedCollectable.GetComponent<NPC>();
            if(npc != null)
            {
                npc.enabled = true;
            }

            // Finally, remove the entry from the _katamariCollection.

            _unequipAudioSource.Play();
        }
    }


    private void OnCollisionExit(Collision collision)
    {
        if(collidedObstacle != null && collision.gameObject.tag == "Obstacle")
        {
            collidedObstacle = null;
        }
    }

    // ------------------------------------------------------------------------
    // Uncomment this method by removing the /* and */ AFTER you've added the
    //      _katamariCollection member variable.
    // You don't need to code anything else in this method :)
    // This method sets up the sphere to be in the corret position in front
    //      of the player, and ensures all of the objects inside the katamari
    //      remain in its center.
    
    private void SetSpherePosition ()
    {
        // place the sphere in front of the player
        _sphereTransform.position = transform.parent.position +
                transform.parent.up * _sphereTransform.lossyScale.x/2.0f +
                transform.parent.forward * (_sphereTransform.lossyScale.x/2.0f + 1.0f);

        // move all of the katamari objects to the new katamari center
        foreach(Collectable collectable in _katamariCollection)
        {
            if(collectable != null)
            {
                collectable.transform.position = _sphereTransform.position;   
            }
            else
            {
                Debug.LogError("null item in katamari collectables list");
            }
        }
    }
    
}
