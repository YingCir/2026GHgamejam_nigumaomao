using System;
using UnityEngine;

public class TimeController : MonoBehaviour
{
    // 每天的初始时间，可在 Unity Inspector 中修改
    [Header("Test Settings")]
    [SerializeField] private int startingDayTime = 6;

    // 当前剩余时间
    public int Remaining { get; private set; }

    // 当天的总时间
    public int DailyMax { get; private set; }

    // 时间变化事件，用于通知 UI 更新
    public event Action<int> TimeChanged;

    // 游戏对象初始化时执行
    private void Awake()
    {
        // 确保每天至少有 1 格时间
        DailyMax = Mathf.Max(1, startingDayTime);
        Remaining = DailyMax;
    }

    // 尝试消耗指定数量的时间
    public bool TrySpend(int cost)
    {
        // 消耗值无效或时间不足时，拒绝操作
        if (cost <= 0 || Remaining < cost) return false;

        // 扣除时间
        Remaining -= cost;

        // 通知其他系统时间已改变
        TimeChanged?.Invoke(Remaining);

        return true;
    }

    // 进入新的一天时重置时间
    public void ResetDay(int maxTime)
    {
        // 更新每日总时间，并恢复剩余时间
        DailyMax = Mathf.Max(1, maxTime);
        Remaining = DailyMax;

        // 通知 UI 刷新时间显示
        TimeChanged?.Invoke(Remaining);
    }
}