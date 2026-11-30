using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BackpackController : MonoBehaviour
{
    public event UnityAction<BackpackItems> OnItemsAdd;
    public event UnityAction OnInitFinished;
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
        AddItem();
        AddItem();
        AddItem();
        AddItem();
        AddItem();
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
    
    public bool UseItem()
    {
        return false;
    }
    public bool AddItem()
    {
        
        
        Backpack.Add(item);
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
}
