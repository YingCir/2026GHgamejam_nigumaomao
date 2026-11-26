using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 确保该对象上存在时间和翻牌控制器
[RequireComponent(typeof(TimeController),
                  typeof(CardBoardController))]
public class CardTestUI : MonoBehaviour
{
    // 顶部时间显示
    [Header("Top Time Bar")]

    // 显示剩余时间的文字
    [SerializeField] private TMP_Text timeText;

    // 显示时间进度的滑动条
    [SerializeField] private Slider timeSlider;

    // 翻牌结果与状态显示
    [Header("Board Feedback")]

    // 显示最近一次翻牌的涨跌百分比
    [SerializeField] private TMP_Text resultText;

    // 显示当前游戏状态
    [SerializeField] private TMP_Text statusText;

    // 结束当天按钮
    [SerializeField] private Button endDayButton;

    // 时间控制器
    private TimeController timeController;

    // 翻牌控制器
    private CardBoardController cardBoard;

    // 记录当天是否已经结束
    private bool dayEnded;

    // 初始化时获取其他控制器
    private void Awake()
    {
        timeController = GetComponent<TimeController>();
        cardBoard = GetComponent<CardBoardController>();
    }

    // 启用脚本时订阅相关事件
    private void OnEnable()
    {
        // 监听时间变化
        timeController.TimeChanged += HandleTimeChanged;

        // 监听翻牌结果
        cardBoard.CardRevealed += HandleCardRevealed;

        // 监听结束当天事件
        cardBoard.DayEndRequested += HandleDayEnded;
    }

    // 禁用脚本时取消事件订阅
    private void OnDisable()
    {
        timeController.TimeChanged -= HandleTimeChanged;

        cardBoard.CardRevealed -= HandleCardRevealed;

        cardBoard.DayEndRequested -= HandleDayEnded;
    }

    // 游戏开始时初始化 UI
    private void Start()
    {
        RefreshForNewDay();
    }

    // 时间变化时刷新显示
    private void HandleTimeChanged(int remaining)
    {
        RefreshTime();
    }

    // 翻牌成功后显示涨跌百分比
    private void HandleCardRevealed(float percent)
    {
        // 正数添加 + 号，负数自带 - 号
        string sign = percent > 0 ? "+" : "";

        if (resultText != null)
            resultText.text = $"本次涨跌：{sign}{percent:0.#}%";
    }

    // 当天结束时更新 UI 状态
    private void HandleDayEnded()
    {
        dayEnded = true;

        // 显示当天结束提示
        if (statusText != null)
            statusText.text = "当天已结束";

        // 禁止再次点击结束当天按钮
        if (endDayButton != null)
            endDayButton.interactable = false;
    }

    // 根据时间系统的数据刷新顶部 UI
    private void RefreshTime()
    {
        // 更新剩余时间文字
        if (timeText != null)
            timeText.text = $"剩余时间：{timeController.Remaining}/" +
                $"{timeController.DailyMax}";

        // 更新时间进度条
        if (timeSlider != null)
        {
            timeSlider.minValue = 0;
            timeSlider.maxValue = timeController.DailyMax;
            timeSlider.value = timeController.Remaining;
        }
    }

    // 进入新的一天时恢复 UI 显示
    public void RefreshForNewDay()
    {
        // 恢复当天状态
        dayEnded = false;

        // 刷新时间显示
        RefreshTime();

        // 清除上一天的翻牌结果
        if (resultText != null)
            resultText.text = "本次涨跌：无";

        // 恢复状态提示
        if (statusText != null)
            statusText.text = "等待翻牌";

        // 重新启用结束当天按钮
        if (endDayButton != null)
            endDayButton.interactable = true;
    }

    // 仅供 CardTest 独立测试使用
    // 正式主场景由 GameBridge 负责进入次日
    public void TestNextDay()
    {
        // 只有当天结束后才能进入次日
        if (!dayEnded) return;

        // 重置当天时间
        timeController.ResetDay(timeController.DailyMax);

        // 重新生成卡牌
        cardBoard.ResetBoard();

        // 恢复界面显示
        RefreshForNewDay();
    }
}