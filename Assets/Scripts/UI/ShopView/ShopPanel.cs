using System.Collections.Generic;
using TMPro;
using Unity.AppUI.UI;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.UI.Image;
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
    public ShopItems nowItem=null;
    public BackpackItems toBuyItems=new BackpackItems();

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
        StockController.Instance.OnMoneyChanged += UpdateSelf;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void UpdateItemDes(ShopItems items)
    {
        if (items.itemData != null)
        {
            nowItem = items;
            itemDescribe.text = items.itemData.text;
            buyButton.gameObject.SetActive(true);
            itemName.text = items.itemData.itemName;
            price.text = items.itemData.price.ToString("F2");
        }
        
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
            for (int i = 0; i < ShopController.Instance.ShopItemsNum; i++)
            {
                int rad = Random.Range(0, 2);

                ShopItemsList[i].itemData = ItemsDic.Instance.itemsList[rad];
            }
            ShopController.Instance.UpdateItemButton();
        }
        else
        {
            for (int i = 0; i < ShopController.Instance.ShopItemsNum; i++)
            {
                int rad = Random.Range(0, 2);
                
                ShopItemsList[i].itemData= ItemsDic.Instance.itemsList[rad]; 
            }
            ShopController.Instance.UpdateItemButton();
        }
        
    }
    public void UpdateSelf(decimal no=0)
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
        toBuyItems = Instantiate(gameObject).AddComponent<BackpackItems>();
        var t = BackpackController.Instance.Backpack;
        ItemData newitemdata = (ItemData)(nowItem.itemData).Clone(); ;
        toBuyItems.itemData = newitemdata;
        //BackpackItems itm=(BackpackItems)
        if (toBuyItems.count == 0) toBuyItems.count = 1;
        if (ShopController.Instance.BuyItem(toBuyItems))
        {
            nowItem.itemTexture.sprite = null;
            nowItem.itemData = null;
            nowItem = null;
            DefaultText();
            ShopController.Instance.UpdateItemButton();
        }
        
    }
}
