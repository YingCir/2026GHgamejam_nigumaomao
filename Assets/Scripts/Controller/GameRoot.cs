using UnityEngine;

public class GameRoot : MonoBehaviour
{
    PlayerModel playerModel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerModel = new PlayerModel();
        playerModel.Stock = new Stock();
    }

    void Start()
    {
        StockController.Instance.InitPlayerModel(playerModel);
        WorkController.Instance.InitPlayerModel(playerModel);
        BackpackController.Instance.InitPlayerModel(playerModel);
    }


}
