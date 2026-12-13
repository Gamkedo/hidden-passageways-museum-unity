using UnityEngine;
using UnityEngine.Video;

public class Videoplay : MonoBehaviour
{
    public string filename = "error.mp4";

    void Start()
    {
        VideoPlayer player = gameObject.GetComponent<VideoPlayer>();
        player.url = System.IO.Path.Combine(Application.streamingAssetsPath, filename);
        player.Play();        
    }
}
