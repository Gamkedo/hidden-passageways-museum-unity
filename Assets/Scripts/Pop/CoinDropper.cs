using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CoinDropper : MonoBehaviour
{
    [SerializeField] private InputActionReference interact;
    [SerializeField] private GameManager_Pop gameManager_Pop;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject dropPoint;
    public static event Action OnCoinDrop;


    private void OnEnable()
    {
        interact.action.started += Action_started;
    }

    private void Action_started(InputAction.CallbackContext context)
    {
        if(gameManager_Pop.GetCoinCount()>0)
        {

        SpawnCoin();
        OnCoinDrop?.Invoke();
        }
    }

    private void SpawnCoin()
    {
        Rigidbody rb = Instantiate(coinPrefab, dropPoint. transform.position, Quaternion.identity).GetComponent<Rigidbody>();
        rb.AddForce(dropPoint.transform.forward * 5, ForceMode.Impulse);
        rb.AddTorque(new Vector3(UnityEngine.Random.Range(0, 2), UnityEngine.Random.Range(0, 2), UnityEngine.Random.Range(0, 2)) * 0.25f, ForceMode.Impulse);
    }
    private void OnDisable()
    {
        interact.action.started -= Action_started;
    }
}
