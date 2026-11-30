using UnityEngine;
using UnityEngine.Events;

public class ShopController : MonoBehaviour
{
    int shopItemsNum = 3;
    public int ShopItemsNum { get { return shopItemsNum; } }
    public static ShopController Instance { get; set; }

    public event UnityAction<ShopItems> OnUpdateItemDes;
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

    public bool BuyItem(BackpackItems items)
    {

        return true;
    }
}
