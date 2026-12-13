using TMPro;
using UnityEngine;

public class GoalManager : MonoBehaviour
{
    [SerializeField] private GameObject ballonCollector;
    [SerializeField] private GameManager_Pop textManager;
    [SerializeField] private int ballonCollectorCost = 10;
    [SerializeField] private GameObject goalUI;
    private bool ballonCollectorPurchased = false;


    private void OnEnable()
    {
        GameManager_Pop.OnCoinCollected += TextManager_OnCoinCollected;
    }

    private void OnDisable()
    {
        GameManager_Pop.OnCoinCollected += TextManager_OnCoinCollected;
    }

    private void TextManager_OnCoinCollected(int count)
    {
        if(count>=ballonCollectorCost && !ballonCollectorPurchased)
        {
            ballonCollectorPurchased = true;
        textManager.Purchase(ballonCollectorCost);

        ballonCollector.SetActive(true);
            goalUI.gameObject.SetActive(false);
        }
    }
}
