using UnityEngine;

public class BackpackController : MonoBehaviour
{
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void InitPlayerModel(PlayerModel pm)
    {
        playerModel = pm;
    }       
    // Update is called once per frame
    void Update()
    {
        
    }
    public bool UseItem()
    {
        return false;
    }
    public bool AddItem()
    {
        return false;
    }
}
