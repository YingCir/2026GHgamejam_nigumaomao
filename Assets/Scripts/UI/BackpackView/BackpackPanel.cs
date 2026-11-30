using TMPro;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class BackpackPanel : MonoBehaviour
{
    public ScrollView scrollView;
    public TMP_Text ItemDescription;
    public TMP_Text ItemName;
    public TMP_Text Capacity;
    public Button Close;
    public Button UseItem;
   
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print("!!??!");
        Close.onClick.AddListener(Onclose);
        UseItem.onClick.AddListener(OnUseItem);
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
}
