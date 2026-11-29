using UnityEngine;
using UnityEngine.Events;

public class WorkController : MonoBehaviour
{
    public static WorkController Instance { get; set; }
    PlayerModel playerModel;
    public event UnityAction OnWorkCountChanged;

    public int WorkCount
    {
        get
        {

            return playerModel.WorkCount;
        }
        set
        {
            playerModel.WorkCount = value;
            OnWorkCountChanged?.Invoke();
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        print("work初始化成功");
    }
    public void InitPlayerModel(PlayerModel model)
    {
        playerModel = model;
     

    }
    // Update is called once per frame
    void Start()
    {
        
    }

    public bool Work()
    {
        if (WorkCount > 0 && TimeController.Instance.TrySpend(1))
        {
            playerModel.Money += 10000;
            WorkCount--;
            return true;
        }
        return false;
    }
}
