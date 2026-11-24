using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.AppUI.UI;
using Button = UnityEngine.UI.Button;
using UnityEngine.UIElements;
public class StockDebug : MonoBehaviour
{
    public Button addButton;
    public Button priceButton;

    public int money = 100;
    public float p = 1.1f;
    public StockController s;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        s = StockController.Instance;
        addButton.onClick.AddListener(mon);
        priceButton.onClick.AddListener(pre);
    }

    // Update is called once per frame
    void mon()
    {
        s.Money += money;
    }
    void pre()
    {
        s.TheStock.ApplyPriceChangePercent(p);
        s.TheStock=s.TheStock;
    }
}
