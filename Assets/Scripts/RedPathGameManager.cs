using UnityEngine;
using UnityEngine.InputSystem;

public class RedPathGameManager : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    private void Start()
    {
        Time.timeScale = 0;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Return))
        {
            panel.gameObject.SetActive(false);
            Time.timeScale = 1;
        }
    }
}
