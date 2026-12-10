using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity { 
    common, uncommon, rare
}
public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.
    public Rarity _rarity;
    //[SerializeField] private Rarity common;
    //[SerializeField] private Rarity uncommon;
    //[SerializeField] private Rarity rare;


    public Collider[] _colliders;
    public Rigidbody _rigidbody;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    private void Start()
    {
        _gameController = FindFirstObjectByType<GameController>();
        //_gameController = FindAnyObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Collect(Transform _katamariTransform)
    {
        Debug.Log("collect " + gameObject.name);//working
        // Set the new parent and position of the Collectable.
        // Disable all of this object's colliders.
        transform.SetParent(_katamariTransform);
        transform.position = _katamariTransform.position;
        //Debug.Log("Object parent is: " + transform.parent);//working

        GetComponent<Collider>().enabled = false;

        // This line sets the rigidbody to kinematic so it'll stop using physics.
        // (You don't need to change this.)
        _rigidbody.isKinematic = true;
        //make sure the rigidbody(and other variables) are always hooked up to unity in the inspector 

        // Tell the GameController that we collected this item.
        

        if (GetComponent<Collider>().enabled == false) {
            //set item to katamari's position 
            _gameController.CollectItem(_rarity);
            Debug.Log("Katamari collected item");//working

        }
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop (Transform _katamariTransform)//GameObject collectableD, Rarity rarityD)
    {
        // Reset this object's parent so it's no longer attached to the Katamari,
        //  and give it a new position ABOVE the Katamari sphere.
        //transform.DetachChildren();//might not work, this detaches the children of the
        //collectable class, not the katamari
        transform.parent = null;
        transform.position += (_katamariTransform.position*2);//check height

        // Enable all of this object's colliders.
        GetComponent<Collider>().enabled = true;

        // This line sets the rigidbody to kinematic so it'll start using physics again.
        // (You don't need to change this.)
        _rigidbody.isKinematic = false;

        // Add a force to the rigidbody to make it fly upwards.
        _rigidbody.AddForce(Vector3.up);
        //linear velocity
        // Tell the UI that we removed this item.
        _gameController.UpdatePointsText();
        if (GetComponent<Collider>().enabled == true)
        {
            //set item to katamari's position 
            _gameController.RemoveItem(_rarity);
            Debug.Log("Katamari dropped item");//working

        }

    }
}