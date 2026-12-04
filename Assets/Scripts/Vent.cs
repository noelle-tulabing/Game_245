using UnityEngine;

public class Vent : MonoBehaviour, IClickable
{
    public Focus VentFocus;

    public void Start()
    {
        gameObject.GetComponent<MeshRenderer>().enabled = true;
        gameObject.GetComponent<BoxCollider>().enabled = true;
    }
    
    public void OnEnable()
    {
        Collectable.OnVentCoverUnscrewed += removeCover;
    }
    public void OnDisable()
    {
        Collectable.OnVentCoverUnscrewed -= removeCover;
    }
    
    public void OnClick()
    {
        VentFocus.OnClick();
    }

    public void removeCover()
    {
        gameObject.GetComponent<MeshRenderer>().enabled = false;
        gameObject.GetComponent<BoxCollider>().enabled = false;
    }
}
