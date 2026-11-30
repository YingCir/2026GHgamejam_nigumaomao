using System.Collections.Generic;
using TMPro;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UIElements;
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
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BackpackController.Instance.OnItemsAdd += AddButton; print("bu初始化");
        BackpackController.Instance.InitFinished();
        Close.onClick.AddListener(Onclose);
        UseItem.onClick.AddListener(OnUseItem);

        
       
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

    }
    void UpdateSelf()
    {
        for (int i=0;i<Mathf.Max(itemButtonList.Count, BackpackController.Instance.Backpack.Count);i++)
        {

            BackpackItems items = BackpackController.Instance.GetItemData(i);
            print(itemButtonList.Count);
            if (i >= itemButtonList.Count)
            {
                BackpackItems newitems= Instantiate(itemButton, view.transform);
                itemButtonList.Add(newitems);
            }
            print(itemButtonList.Count.ToString() + "  " + i.ToString());
            if(items==null)
            {
                itemButtonList[i].gameObject.SetActive(false);
                continue;
            }
            if (itemButtonList[i].gameObject.activeSelf == false) itemButtonList[i].gameObject.SetActive(true);
            itemButtonList[i].itemData = items.itemData;
            itemButtonList[i].count= items.count;
        }
    }

    void AddButton(BackpackItems items)
    {
        print("添加按钮");
        itemButtonList.Add(items);
    }
}
