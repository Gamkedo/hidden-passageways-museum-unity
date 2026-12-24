using UnityEngine;

public class VaultCollider : MonoBehaviour
{
    [SerializeField] private Vault vault;


    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Coin coin))
        {
            vault.IncreaseCount();
        }
    }
}
