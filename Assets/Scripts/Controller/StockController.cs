using Unity.AppUI.Redux;
using UnityEngine;
using UnityEngine.Events;

public class StockController : MonoBehaviour
{
    public static StockController Instance { get; set; }

    // ========== 转发广播（对外暴露，UI订阅这一组） ==========
    public static event UnityAction OnInit;
    public event UnityAction<decimal> OnMoneyChanged;
    public event UnityAction<Stock> OnStockChanged;
    //public event UnityAction<int> OnStockSetted;

    // ========== 转发变量/属性 ==========
    public decimal Money
    {
        get => playerModel.Money;
        set => playerModel.Money = value;
    }
    public Stock Stock
    {
        get => playerModel.Stock;
        set => playerModel.Stock = value;
    }

    private PlayerModel playerModel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        

        // 绑定：Model的事件触发时，调用Controller的转发广播
        
    }

    void Start()
    {
        
    }
    public void InitPlayerModel(PlayerModel model)
    {
        playerModel = model;
        playerModel.OnMoneyChanged += OnModelMoneyChanged;
        playerModel.OnStockChanged += OnModelStockChanged;
        OnInit?.Invoke();
        print("我已初始化");
    }

    private void OnDestroy()
    {
        // 解绑，防止内存泄漏
        if (playerModel != null)
        {
            playerModel.OnMoneyChanged -= OnModelMoneyChanged;
            playerModel.OnStockChanged -= OnModelStockChanged;
        }
    }

    // Model回调，向外广播
    private void OnModelMoneyChanged(decimal val)
    {
        OnMoneyChanged?.Invoke(val);
    }
    private void OnModelStockChanged(Stock s)
    {
        OnStockChanged?.Invoke(s);
    }

    void Update()
    {

    }
    public void BuyStock(decimal money)
    {
        Stock stock = playerModel.Stock;
        if (money < stock.price)
        {
            Debug.Log("你给的钱不够买入一股 ");
            return;
        }
        int buy= (int)(money / playerModel.Stock.price); //可以买多少股
        stock.has += buy;
        stock.initial+= buy * stock.price;
        playerModel.Money -= buy * stock.price;
        OnModelStockChanged(stock);
        return;

    }
    public void SellStock(int n)
    {
        Stock stock = playerModel.Stock;
        if (stock.has < n)
        {
            Debug.Log("你没有这么多股票   >:(");
            return;
        }
        playerModel.Money += n * stock.price;
        stock.has -= n;
        stock.initial -= n * stock.price;
        if (stock.initial < 0) stock.initial = 0;
        OnModelStockChanged(stock);
        return;
    }
    public void ApplyPriceChangePercent(float percent)
    {
        Stock.ApplyPriceChangePercent(percent);
        OnModelStockChanged(playerModel.Stock);
    }
    public void SettleDay(decimal money)
    {
        SellStock(playerModel.Stock.has);
        playerModel.Money -= money;
        OnModelStockChanged(playerModel.Stock);
    }
    public void StartNewDay()
    {
        Stock.StartNewDay();
        playerModel.WorkCount = PlayerModel.maxWorkCount;
        OnModelStockChanged(playerModel.Stock);
    }
}
