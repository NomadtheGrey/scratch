using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Inventory : MonoBehaviour
{
    public List<Item> items = new List<Item>();
    public int currentItemIndex;
    public GameObject myPlayer;

	// Use this for initialization
	void Start ()
	{
	    myPlayer = gameObject;
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    public void AddItem(Item itemToAdd)
    {
        items.Add(itemToAdd);
        itemToAdd.gameObject.transform.parent = myPlayer.transform;
        itemToAdd.gameObject.GetComponent<Rigidbody>().useGravity = false;
        itemToAdd.gameObject.GetComponent<Collider>().enabled = false;
        //itemToAdd.gameObject.SetActive(false);
    }

    public void RemoveItem()
    {
        if (items.Count == 0) return;
        RemoveItem(currentItemIndex);
    }

    public void RemoveItem(int itemIndex)
    {
        Item i = items[itemIndex];
        RemoveItem(i);

    }

    public void RemoveItem(Item itemToRemove)
    {
        items.Remove(itemToRemove);
        itemToRemove.gameObject.SetActive(true);
        itemToRemove.gameObject.transform.parent = null;
        itemToRemove.gameObject.transform.position = myPlayer.transform.position + myPlayer.transform.forward;
    }
    
    public bool ContainsItem(Item whatItem)
    {
        return (items.Contains(whatItem));
    }
}
