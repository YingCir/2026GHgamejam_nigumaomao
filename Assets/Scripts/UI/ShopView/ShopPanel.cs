using System.Collections.Generic;
using TMPro;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

public class ShopPanel : MonoBehaviour
{
    public Button closeButton;
    public Button buyButton;
    public TMP_Text itemDescribe;
    public TMP_Text itemName;
    public TMP_Text money;
    public TMP_Text price;
    public ShopItems itemButton;
    public Transform view;
    public List<ShopItems> ShopItemsList = new List<ShopItems>();
    public ShopItems nowItem=new ShopItems();
    public BackpackItems toBuyItems = new BackpackItems();

    void DefaultText()
    {
        itemDescribe.text = "";
        buyButton.gameObject.SetActive(false);
        itemName.text = "";
        price.text = "";
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        closeButton.onClick.AddListener(Close);
        buyButton.onClick.AddListener(Buy);
        ShopController.Instance.OnUpdateItemDes += UpdateItemDes;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void UpdateItemDes(ShopItems items)
    {
        nowItem = items;
        itemDescribe.text = items.itemData.text;
        buyButton.gameObject.SetActive(true);
        itemName.text = items.itemData.itemName;
        price.text = items.itemData.price.ToString("F2");
    }
    public void Init()
    {
        if (ShopItemsList.Count<=0)
        {
            for (int i = 0; i < ShopController.Instance.ShopItemsNum; i++)
            {
                ShopItems newitems = Instantiate(itemButton, view);
                ShopItemsList.Add(newitems);
            }
        }
        
    }
    public void UpdateSelf()
    {
        DefaultText();
        money.text = "余额  ¥ "+StockController.Instance.Money.ToString();
    }
    void Close()
    {
        gameObject.SetActive(false);
    }
    void Buy()
    {
        if (nowItem == null) return;

        toBuyItems.itemData = nowItem.itemData;
        if (ShopController.Instance.BuyItem(toBuyItems))
        {
            nowItem = null;
            DefaultText();
        }
        
    }
}
