using UnityEngine;

public class PortalURLOverride : MonoBehaviour
{
    public string URLOverride = "";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(URLOverride != "")
        {
            Portal childPortal = GetComponentInChildren<Portal>();
            childPortal.sceneOrURL = URLOverride;
        }
    }
}
