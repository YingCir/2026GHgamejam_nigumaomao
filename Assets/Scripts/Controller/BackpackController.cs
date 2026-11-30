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
    public BackpackItems item ;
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
        playerModel.ItemSubtract(item.itemData.itemName);
        return true;
    }
    public bool AddItem(BackpackItems items)
    {
        //print(items);
        item.count = 1;
        Backpack.Add(items);
        for(int i = 0;i<Backpack.Count;i++)
        {
            //BackpackItems item = ;
            print($"{i}  cout  {Backpack[i].count}       name  {Backpack[i].itemData.itemName}");
        }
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
}
