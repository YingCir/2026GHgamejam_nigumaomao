using UnityEngine;
using UnityEngine.Events;

public class ShopController : MonoBehaviour
{
    int shopItemsNum = 3;
    public int ShopItemsNum { get { return shopItemsNum; } }
    public static ShopController Instance { get; set; }

    public event UnityAction<ShopItems> OnUpdateItemDes;
    public event UnityAction OnUpdateItemButton;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }
    public void UpdateItemDes(ShopItems items)
    {
        
        OnUpdateItemDes?.Invoke(items);
    }
    public void UpdateItemButton()
    {
        OnUpdateItemButton?.Invoke();
    }
    public bool BuyItem(BackpackItems items)
    {

        
        if (StockController.Instance.Money < (decimal)items.itemData.price || BackpackController.Instance.UsedCapacity+items.itemData.size>BackpackController.Instance.BackpackCapacity)
        {
            //print($"{StockController.Instance.Money} > {(decimal)items.itemData.price}");
            return false;
        }
        StockController.Instance.Money -= (decimal)items.itemData.price;
        print(StockController.Instance.Money);
        BackpackController.Instance.AddItem(items);
        return true;
    }
}
