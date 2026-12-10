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
    public NPC _npc;
    public Collectable _collectable;


    // Add a member variable to represent a LIST of all of the Collectable 
    //      objects we've collected named _katamariCollection.
    // Then, uncomment the code in SetSpherePosition().
    private List<Collectable> _katamariCollection = new List<Collectable>();

    // ------------------------------------------------------------------------
    // There's probably a member variable you need to declare in a built-in
    //      Unity method that runs once, before Update starts...
    void Start() {
        //create ref var for list?
        //ref var for npc class?
        

    }


    // ------------------------------------------------------------------------
    private void OnTriggerEnter(Collider otherCollider)
    {
        // Find the Collectable Component on the object we collided with.
        Collectable _collectable = otherCollider.GetComponent<Collectable>();
        //Debug.Log("collision method" + gameObject.name);

        // Modify this if statement to ALSO check and make sure the Collectable
        //      actually exists, since we might collide with other kinds of objects too.

        if (otherCollider.bounds.extents.magnitude <= 
            _katamariCollider.bounds.extents.magnitude && _collectable != null) {
            // Grow the SPHERE OBJECT, which should be a CHILD of the Katamari object,
            //      by _radiusGrowAmount.
            _sphereTransform.localScale += new Vector3(_radiusGrowAmount, 
                _radiusGrowAmount, _radiusGrowAmount);
            // AFTER growing the sphere, call SetSpherePosition() to update the sphere's position.
            SetSpherePosition();

            // Add the new Collectable to our list of hit objects.
            _katamariCollection.Add(_collectable);
            Debug.Log("Collection: " + _katamariCollection.Count);//working

            // Tell the Collectable that we want to collect it.

            //Call collect method
            _collectable.Collect(_sphereTransform);
            //methods can be called with periods too**

            // If the object has an NPC Component, let it know about being collected
            //      by calling PickUp on the NPC.
        if (_collectable.GetComponent<NPC>() != null && gameObject.tag.Equals("NPC")) {
            //var NPC = new NPC(); //unity doc: Compiler Error CS0120, had to create reference var
            //to use class (? why does this apply here and not anywhere else?)
            _collectable.Collect(_sphereTransform);
            _npc.PickUp();
            Debug.Log("collected gecko"); //+ gameObject.name);
            //wasn't picking up bc isTrigger wasn't checked

        }


            _equipAudioSource.Play();
        }
        
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter(Collision collision)
        //trouble with getting katamari to collide w/ obstacles
    {
        //Debug.Log(_katamariCollider.gameObject.name);
        //Collectable _collectable2 = _katamariCollider.GetComponent<Collectable>();
        //didn't work bc this reffed the collectable game obj, which didn't
        //exist in this code (returned null)
        //if (_katamariCollection.Count > 0) { 
            
            //Debug.Log(_collectable2 == null);
            
      //  }
        //Debug.Log("collided with " + gameObject.name);
        // Modify this if statement to ALSO check if we have any entries in our
        //  katamari collection.
        if (collision.gameObject.tag.Equals("Obstacle") && _katamariCollection.Count > 0)
            //check if list is empty
            //arrays = .Length
            //lists = .Count
        {
            Debug.Log("Collided with obstacle");
            // SHRINK the katamari SPHERE by _radiusGrowAmount.
            _sphereTransform.localScale -= new Vector3(_radiusGrowAmount,
            _radiusGrowAmount, _radiusGrowAmount);
            // AFTER changing its size, call SetSpherePosition() to fix its position.
            SetSpherePosition();

            // Grab a RANDOM member of our katamari collection.
            Random.Range(0, _katamariCollection.Count);

            // Generate a position to drop it at- preferably by launching it far above the katamari sphere.

            // Then, DROP that Collectable.
            //Debug.Log(_collectable2 == null);
            //Debug.Log("Sphere: " + _sphereTransform == null);
            Collectable _collectable2 = _katamariCollection[0];//issue was: wasn't detecting _collectable2
            //collectable was alr stored in list, so only had to directly ref list
            
            _collectable2.Drop(_sphereTransform);

            // Finally, remove the entry from the _katamariCollection.
            _katamariCollection.RemoveAt(0);
            Debug.Log("Dropped item");
            _unequipAudioSource.Play();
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

