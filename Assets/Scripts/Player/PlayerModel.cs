using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerModel
{
    public event UnityAction<decimal> OnMoneyChanged;
    public event UnityAction<Stock> OnStockChanged;

    decimal money = 0;
    Stock stock;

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

    public Stock TheStock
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
}
