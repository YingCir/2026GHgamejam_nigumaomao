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
    public int count=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        itemButton.onClick.AddListener(itemButtonClicked);
        BackpackController.Instance.OnInitFinished += Init;
       
    }

    // Update is called once per frame
    public void UpdateSelf()
    {
        if(itemData!=null) itemTexture.sprite = itemData.icon;
        else itemTexture.sprite = null;

    }
    void Init()
    {
        BackpackController.Instance.AddItemButton(this);
    }
    //void 
    void itemButtonClicked()
    {
        UpdateSelf();
    }

}
