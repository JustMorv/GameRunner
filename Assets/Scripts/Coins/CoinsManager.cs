using TMPro;
using UnityEngine;

public class CoinsManager : MonoBehaviour
{
    int coins = 0;
    [SerializeField] private TMP_Text coinsCounter;
    private int coinsCount;
    private Coin[] allCoins;


    [SerializeField] private TMP_Text questText;
    [SerializeField] private GameObject portal;


    void Start()
    {
        allCoins = FindObjectsByType<Coin>(FindObjectsSortMode.None);
        coinsCount = allCoins.Length;

        questText.text = "Собери все манетки";
        portal.SetActive(false);
        UpdateCoins();

    }


    public void addCoins()
    {
        coins = coins + 1;
        UpdateCoins();
        if(coins >= coinsCount)
        {
            ChangeTextQuest();
        }



    }

    public void ChangeTextQuest()
    {
        questText.text = "Ты собрал все манетки, \n иди к порталу";
        portal.SetActive(true);
    }

    public void UpdateCoins()
    {
        coinsCounter.text = coins + "/" + coinsCount;
    }
}