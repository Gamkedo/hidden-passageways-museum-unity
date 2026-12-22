using System;
using System.Runtime.InteropServices;
using System.Reflection.PortableExecutable;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour , IInteractable
{
    public bool sameFrame = false;

    private bool allowInteraction = true; 
    [SerializeField] private GameObject highlightObject;
    [SerializeField] private Transform teleportHereInstead;

    public string sceneOrURL;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SameFrameOpen(string url);
#endif

    private void Start()
    {
        Clear();
    }

    public void Clear()
    {
        highlightObject.gameObject.SetActive(false);
        allowInteraction = true;
    }

    public void Highlight()
    {
        if(allowInteraction)
        highlightObject.gameObject.SetActive(true);
    }

    public void Interact()
    {

        if (!allowInteraction)
            return;

        Clear();
        allowInteraction = false;
        if(teleportHereInstead != null)
        {
            PlayerMovement.instance.teleportMeHere(teleportHereInstead);
        } else if(sceneOrURL.Contains("https"))
        {
            Debug.Log("opening URL: " + sceneOrURL);
            OpenLink(sceneOrURL);
        } else
        {
            SceneManager.LoadScene(sceneOrURL);        
        }
    }

	public void OpenLink(string URL) {
#if UNITY_WEBGL && !UNITY_EDITOR
        if(sameFrame) {
            // may as well force it, will only ever be for this
            URL = "https://html.itch.zone/html/21735953/index.html?v="+DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            SameFrameOpen(URL);
        } else {
            Application.OpenURL(URL);
        }
#else
		Application.OpenURL(URL);
#endif
	}  
}
