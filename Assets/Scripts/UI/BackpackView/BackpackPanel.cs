using System.Collections.Generic;
using TMPro;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEditor.Progress;
using Button = UnityEngine.UI.Button;

public class BackpackPanel : MonoBehaviour
{
    public GameObject view;
    public TMP_Text ItemDescription;
    public TMP_Text ItemName;
    public TMP_Text Capacity;
    public Button Close;
    public Button UseItem;
    public List<BackpackItems> itemButtonList= new  List<BackpackItems>();
    public BackpackItems itemButton;
    public BackpackItems nowItem;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DefaultItemDes();
        BackpackController.Instance.OnItemsAdd += AddButton; print("bu初始化");
        BackpackController.Instance.InitFinished();
        Close.onClick.AddListener(Onclose);
        UseItem.onClick.AddListener(OnUseItem);
        BackpackController.Instance.OnClickItemButton+= UpdateItemDescribe;


        UpdateSelf();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Onclose()
    {
        gameObject.SetActive(false);
    }
    void OnUseItem()
    {
        BackpackController.Instance.UseItem(nowItem);
        if(nowItem.count <= 0)
        {
            nowItem = null;
            DefaultItemDes();
            
        }UpdateSelf();
    }
    void DefaultItemDes()
    {
        ItemDescription.text = "";
        ItemName.text = "";
        UseItem.gameObject.SetActive(false);
        
    }
    public void UpdateSelf()
    {
        DefaultItemDes();
        int capacity = 0;
        for (int i=0;i<Mathf.Max(itemButtonList.Count, BackpackController.Instance.Backpack.Count);i++)
        {

            BackpackItems items = new BackpackItems();
            items.itemData = BackpackController.Instance.GetItemData(i).itemData;
            items.count = BackpackController.Instance.GetItemData(i).count;
            print($"{i}  cout  {items.count}       name  {items.itemData.itemName}");
            if (i >= itemButtonList.Count)
            {
                BackpackItems newitems= Instantiate(itemButton, view.transform);
                itemButtonList.Add(newitems);
            }
            //print(itemButtonList.Count.ToString() + "  " + i.ToString());
            if(items.itemData==null)
            {
                itemButtonList[i].gameObject.SetActive(false);
                continue;
            }
            if (itemButtonList[i].gameObject.activeSelf == false) itemButtonList[i].gameObject.SetActive(true);
            itemButtonList[i].itemData = items.itemData;
            itemButtonList[i].count= items.count;
            capacity += itemButtonList[i].itemData.size;
        }
        Capacity.text = "容量  " + capacity.ToString() + " / " + (BackpackController.Instance.BackpackCapacity).ToString();
    }
    void UpdateItemDescribe(BackpackItems items)
    {
        
        ItemDescription.text=items.itemData.text;
        ItemName.text= items.itemData.itemName;
        if (items.itemData.canUse) UseItem.gameObject.SetActive(false);
        else UseItem.gameObject.SetActive(true);
        nowItem = items;
    }
    void AddButton(BackpackItems items)
    {
        print("添加按钮");
        itemButtonList.Add(items);
      //  print(itemButtonList.Count);
    }
}
