using UnityEngine;
using System.Collections;

public class Item : MonoBehaviour
{
    public Color originalColor;
    public Color mouseOverColorGood = Color.green;
    public Color mouseOverColorBad = Color.red;
    public float grabDistance = 2f;
    public string debugSelectItemText = "";
    
    public Renderer meshRenderer;

	// Use this for initialization
	void Start ()
	{
        meshRenderer = GetComponentInChildren<MeshRenderer>();
	    originalColor = meshRenderer.material.color;	    
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    void OnMouseOver()
    {   
       /* RaycastHit hit;
        Ray ray= Camera.main.ScreenPointToRay (Input.mousePosition);
        * */
        
        if (IsWithinGrabDistance)
        {
            meshRenderer.material.SetColor("_Color",mouseOverColorGood);
            debugSelectItemText = "Can grab!";            
            return;
        }
        meshRenderer.material.SetColor("_Color",mouseOverColorBad);
        debugSelectItemText = "Too far";
    }

    void OnMouseExit()
    {
                
        meshRenderer.material.SetColor("_Color",originalColor);
        debugSelectItemText = "Nothing selected";
    }

    private bool IsWithinGrabDistance
    {
        get
        {
            if (Vector3.Distance(Camera.main.transform.position, transform.position) <= grabDistance)
            {
                return true;
            }
            return false;
        }
    }

    void OnMouseUpAsButton()
    {        
        if (IsWithinGrabDistance)        
            PickMeUp();        
    }


    void PickMeUp()
    {
        GameObject currentPlayer = Camera.main.transform.parent.gameObject;
        Inventory currentPlayerInventory = currentPlayer.GetComponent<Inventory>();
        currentPlayerInventory.AddItem(this);
    }
}
