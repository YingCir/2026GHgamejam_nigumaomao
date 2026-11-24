using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Stock
{
    //股票类型（枚举类还没有实现
    const int mnPrice=100;
    const int mxPrice =300;
    public string id = ""; //名字
    public decimal price = Random.Range(mnPrice, mxPrice); //每股的价格
    public int has = 0; //持有的股票
    public decimal initial = 0; //投入的本金
    public List<decimal> history= new List<decimal>();//股票的历史数据
    public void ApplyPriceChangePercent(float percent)
    {
        history.Add(price);
        price *= (decimal)percent;
    }
    public void StartNewDay()
    {
        price = Random.Range(mnPrice, mxPrice);
        has = 0;
        initial = 0;
        List<decimal> history = new List<decimal>();
    }
}
