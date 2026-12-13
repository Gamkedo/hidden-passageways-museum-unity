using System;
using TMPro;
using UnityEngine;

public class GameManager_Pop : MonoBehaviour
{
    private int coinCount = 0;
    private int maxCoinLimit = 5;

    public static event Action<int> OnCoinCollected;
    [SerializeField] private TextMeshProUGUI coinCountText;


    private void OnEnable()
    {
        Coin.OnCoinCollected += Coin_OnCoinCollected;
        CoinDropper.OnCoinDrop += CoinDropper_OnCoinDrop;
    }

    private void CoinDropper_OnCoinDrop()
    {
        coinCount--;
        UpdateCoinCountText();
    }

    public  int GetCoinCount()
    {
        return coinCount;
    }

    public void Purchase(int amount)
    {
        if (coinCount >= amount)
        {
            coinCount -= amount;
        }
        UpdateCoinCountText();
    }

    private void Coin_OnCoinCollected(GameObject coin)
    {
        if (coinCount >= maxCoinLimit)
        {
            return;
        }
        coinCount++;
        Destroy(coin.gameObject);
        UpdateCoinCountText();
        OnCoinCollected?.Invoke(coinCount);
    }

    private void UpdateCoinCountText()
    {
        coinCountText.text = "Coin: " + coinCount.ToString();
    }

    private void OnDisable()
    {
        Coin.OnCoinCollected -= Coin_OnCoinCollected;
        CoinDropper.OnCoinDrop -= CoinDropper_OnCoinDrop;
    }
}
