using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static UnityEditor.Progress;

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
    public const int DefaultCapacity = 64;
    int workCount = maxWorkCount;
    int backpackCapacity= DefaultCapacity;
    int usedCapacity = 0;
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
    public int UsedCapacity
    {
        get { return usedCapacity; }
        set
        {
            if (usedCapacity == value)
                return;
            usedCapacity = value;
            OnMoneyChanged?.Invoke(usedCapacity);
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
        if (i < backpack.Count) return backpack[i];
        return null; 
    }
    public BackpackItems GetItem(string id)
    {
        for(int i = 0; i < backpack.Count; i++)
        {
            Debug.Log($" 现在是 {backpack[i].itemData.itemName}    我要找 {id}");
            if (id== backpack[i].itemData.itemName)
            {
                Debug.Log("找到了 "+ id);
                return backpack[i];
            }
        }
        Debug.Log("没有找到 " + id);
        return null;
    }
    public void ItemSubtract(string id)
    {
        BackpackItems dicItem = GetItem(id);
       // Debug.Log($"使用之前的 {dicItem.itemData.itemName} ,的数量为 {dicItem.count}");
        if (dicItem == null || dicItem.count <= 0)
        {
            backpack.Remove(dicItem);
            return ;
        }
        dicItem.count--;
        usedCapacity -= dicItem.itemData.size;
        //BackpackCapacity -= dicItem.itemData.size;
        Debug.Log($"使用之后的 {dicItem.itemData.itemName} ,的数量为 {dicItem.count}");
        if (dicItem.count <= 0)
        {
            backpack.Remove(dicItem);
            Debug.Log($"移除了 {dicItem.itemData.itemName} ,的数量为 {dicItem.count}");
        }
        return ;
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
