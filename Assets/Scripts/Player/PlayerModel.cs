using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class PlayerModel
{
    public event UnityAction<decimal> OnMoneyChanged;
    public event UnityAction<Stock> OnStockChanged;
    public event UnityAction OnWorkCountChanged;
    public event UnityAction OnBackpackCapacityChanged;
    public event UnityAction OnBackpackChanged;

    decimal money = 0;
    Stock stock;
    public const int maxWorkCount = 3;
    public const int DefaultCapacity = 10;
    int workCount = maxWorkCount;
    int backpackCapacity= DefaultCapacity;
    List<BackpackItems> backpack = new List<BackpackItems>();
    public int BackpackCapacity
    {
        get { return backpackCapacity; }
        set
        {
            if (backpackCapacity == value)
                return;
            backpackCapacity = value;
            OnBackpackCapacityChanged?.Invoke();
        }
    }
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
    public BackpackItems GetItem(int i)
    {
        if (i < backpack.Capacity) return backpack[i];
        return null; 
    }
    public List<BackpackItems> Backpack
    {
        get
        {
            return backpack;
        }
        set
        {
            backpack = value;
            OnBackpackChanged?.Invoke();
        }
    }
}
