using TMPro;
using UnityEngine;

public class Vault : MonoBehaviour
{
    private int count = 0;
    [SerializeField] private TextMeshPro vaultCount;


    public void IncreaseCount()
    {
        count++;
        vaultCount.text = count.ToString();
    }
}
