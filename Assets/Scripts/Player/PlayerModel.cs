using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerModel
{
    public event UnityAction<decimal> OnMoneyChanged;
    public event UnityAction<Stock> OnStockChanged;
    public event UnityAction OnWorkCountChanged;

    decimal money = 0;
    Stock stock;
    public const int maxWorkCount = 3;
    int workCount = maxWorkCount;

    public decimal Money
    {
        get { return money; }
        set
        {
            if (money == value)
                return;
            money = value;
            OnMoneyChanged?.Invoke(money);
        }
    }

    public Stock Stock
    {
        get 
        {
            
            return stock; 
        }
        set
        {
            stock = value;
            OnStockChanged?.Invoke(stock);
        }
    }
    public int WorkCount
    {
        get
        {

            return workCount;
        }
        set
        {
            workCount = value;
            OnWorkCountChanged?.Invoke();
        }
    }
}
