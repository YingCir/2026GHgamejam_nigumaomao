using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BackpackController : MonoBehaviour
{
    public event UnityAction<BackpackItems> OnItemsAdd;
    public event UnityAction OnInitFinished;
    public event UnityAction<BackpackItems> OnClickItemButton;
    public event UnityAction OnBackpackCapacityChanged;

    public static BackpackController Instance
    {
        get; set;
    }
    PlayerModel playerModel;

    private void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void InitFinished()
    {
        
        OnInitFinished?.Invoke();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void InitPlayerModel(PlayerModel pm)
    {
        playerModel = pm;
    }       
    // Update is called once per frame
    
    public bool UseItem(BackpackItems items)
    {
        playerModel.ItemSubtract(items.itemData.itemName);
        return true;
    }
    public bool AddItem(BackpackItems items)
    {
        //print(items);
        //items.count = 1;
        var getitem = playerModel.GetItem(items.itemData.itemName);
        if (getitem != null)
        {
            getitem.count++;
        }
        else Backpack.Add(items);

        UsedCapacity += items.itemData.size;
        return false;
    }
    public BackpackItems GetItemData(int i)
    {

        return playerModel.GetItem(i);
    }
    public void AddItemButton(BackpackItems data)
    {
        print("我广播");
        OnItemsAdd?.Invoke(data);
    }


    public void ClickItemButton(BackpackItems items)
    {
        OnClickItemButton?.Invoke(items);
    }

    public List<BackpackItems> Backpack
    {
        get
        {
            return playerModel.Backpack;
        }
        set
        {
            playerModel.Backpack = value;
           // OnBackpackChanged?.Invoke();
        }
    }
    public int BackpackCapacity
    {
        get { return playerModel.BackpackCapacity; }
        set
        {
            if (playerModel.BackpackCapacity == value)
                return;
            playerModel.BackpackCapacity = value;
            OnBackpackCapacityChanged?.Invoke();
        }
    }
    public int UsedCapacity
    {
        get { return playerModel.UsedCapacity; }
        set
        {
            if (playerModel.UsedCapacity == value)
                return;
            playerModel.UsedCapacity = value;
          //  OnMoneyChanged?.Invoke(usedCapacity);
        }
    }
}
