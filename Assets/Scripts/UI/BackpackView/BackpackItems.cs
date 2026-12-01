using TMPro;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
public class BackpackItems : MonoBehaviour
{
    public Image itemTexture;
    public ItemData itemData;
    public Button itemButton;
    public TMP_Text countText;
    public int count = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        if (itemButton == null) return;
        itemButton.onClick.AddListener(itemButtonClicked);
        BackpackController.Instance.OnInitFinished += Init;
        UpdateSelf();
        //print("11111?");

    }
    /*
             if (BackpackController.Instance != null)
        {
            BackpackController.Instance.AddItemButton(this);
        }
     
     */
    // Update is called once per frame
    public void UpdateSelf()
    {
        if (itemData != null) itemTexture.sprite = itemData.icon;
        else itemTexture.sprite = null;
        countText.text = count.ToString();
        if (count == 1) countText.text = "";

    }
    void Init()
    {
        BackpackController.Instance.AddItemButton(this);
    }
    //void 
    void itemButtonClicked()
    {
        print("我被点了QAQ");
        UpdateSelf();
        BackpackController.Instance.ClickItemButton(this);
    }

}