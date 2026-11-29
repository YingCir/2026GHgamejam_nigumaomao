using System.Collections.Generic;
using UnityEngine;

public class ItemsDic 
{
    static public Dictionary<int, string> itemsIDDic = new Dictionary<int, string>
    { 
        { 1,"Assets/ScriptableObject/ShopItems/TestItem"} ,
        {2,"Assets/ScriptableObject/ShopItems/TimelyItem" },
    
    };

    static public Dictionary<string, string> itemsNameDic = new Dictionary<string, string>
    {
        { "TestItem","Assets/ScriptableObject/ShopItems/TestItem"},
        {"Timely","Assets/ScriptableObject/ShopItems/TimelyItem" },

    };




}
