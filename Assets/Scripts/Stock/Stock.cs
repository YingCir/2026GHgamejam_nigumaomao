using NUnit.Framework;
using UnityEngine;

public class Stock
{
    //股票类型（还没有实现枚举类
    public string id = ""; //名字
    public long price = 0; //每股的价格
    public long has = 0; //持有的股票
    public List history= new List();//股票的历史数据

}
