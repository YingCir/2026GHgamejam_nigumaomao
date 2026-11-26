using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 四个独立窗口共用一个控制器，每次打开生成连续文章列表。
public class InformationWindowController : MonoBehaviour
{
    [Header("Shared")]
    [SerializeField] private TimeController timeController;
    [SerializeField] private CardBoardController cardBoard;
    [SerializeField] private CanvasGroup desktopGroup;
    [SerializeField] private InformationPaymentGateway paymentGateway;
    [Header("Channels")]
    [SerializeField] private InformationReaderView news, chat, mail, dm;

    private InformationReaderView[] views;
    private InformationReaderView active;
    private int day = 1;
    private bool dayEnded, ready, bound;
    // 每一条生成的文章独立保存数据引用和支付提示。
    private class Row
    {
        public InformationPage data;
        public InformationArticleView ui;
        public string paymentMessage = "";
    }
    private readonly List<Row> rows = new List<Row>();
    // 结算界面通过此属性判断玩家是否还在阅读。
    public bool IsReading => active != null;
    public event System.Action ReadingClosed;

    // 保留事件发布接口。新文章在下次进入窗口时显示。
    public void Publish(int date, string id, string headline,
                        string[] messages)
    {
        if (!ready || messages == null || messages.Length != 4) return;
        for (int i = 0; i < views.Length; i++)
        {
            string body = messages[i];
            if (string.IsNullOrWhiteSpace(body) || body.Trim() == "0" ||
                body.Trim() == "—") continue;
            var page = new InformationPage
            {
                eventId = id,
                firstDay = date,
                title = headline,
                body = body
            };
            var view = views[i];
            int count = view.pages.Length;
            System.Array.Resize(ref view.pages, count + 1);
            view.pages[count] = page;
        }
    }

    // 检查四个渠道各自的引用，随后隐藏窗口和模板。
    private void Awake()
    {
        views = new[] { news, chat, mail, dm };
        if (!timeController || !cardBoard || !desktopGroup ||
            !paymentGateway || !news || !chat || !mail || !dm ||
            news == chat || news == mail || news == dm ||
            chat == mail || chat == dm || mail == dm)
        {
            Debug.LogError("Information: invalid shared references.", this);
            enabled = false;
            return;
        }
        foreach (var v in views)
        {
            if (!v.IsConfigured() ||
                v.gameObject == desktopGroup.gameObject ||
                v.transform.IsChildOf(desktopGroup.transform))
            {
                Debug.LogError("Information: invalid reader view.", v);
                enabled = false;
                return;
            }
        }
        foreach (var v in views)
        {
            foreach (var item in v.pages) item.ResetRuntime();
            v.articleTemplate.gameObject.SetActive(false);
            v.gameObject.SetActive(false);
        }
        ready = true;
    }

    // 启用时绑定入口、退出和时间事件。
    private void OnEnable()
    {
        if (!ready || bound) return;
        news.entryButton.onClick.AddListener(OpenNews);
        chat.entryButton.onClick.AddListener(OpenChat);
        mail.entryButton.onClick.AddListener(OpenMail);
        dm.entryButton.onClick.AddListener(OpenDM);
        foreach (var v in views)
            v.returnButton.onClick.AddListener(CloseWindow);
        timeController.TimeChanged += OnTimeChanged;
        timeController.DayStarted += BeginDay;
        cardBoard.DayEndRequested += OnDayEnded;
        bound = true;
    }
    // 首帧根据剩余时间决定各入口能否点击。
    private void Start()
    {
        RefreshEntries();
    }
    private void OpenNews() { Open(news); }
    private void OpenChat() { Open(chat); }
    private void OpenMail() { Open(mail); }
    private void OpenDM() { Open(dm); }

    private void Open(InformationReaderView view)
    {
        // 只有进入渠道消耗 1 格，滚动所有文章不再扣时。
        if (dayEnded || active || !desktopGroup.interactable ||
            !timeController.TrySpend(1)) return;
        active = view;
        desktopGroup.interactable = false;
        desktopGroup.blocksRaycasts = false;
        view.gameObject.SetActive(true);
        // 只生成已经到达显示日期的文章。
        foreach (var item in view.pages)
            if (item.firstDay <= day) AddRow(item);
        if (rows.Count == 0) AddRow(null);
        RefreshRows(true);
        view.returnButton.Select();
        MarkVisible();
        EndIfEmpty();
    }

    private void AddRow(InformationPage item)
    {
        // 从隐藏的模板复制一篇独立文章，引用随副本重映射。
        var ui = Instantiate(active.articleTemplate,
                             active.scrollRect.content, false);
        var row = new Row { data = item, ui = ui };
        rows.Add(row);
        ui.gameObject.SetActive(true);
        ui.payButton.onClick.AddListener(() => Pay(row));
        RenderRow(row);
    }

    // 把文章数据显示到当前副本中。
    private void RenderRow(Row row)
    {
        var ui = row.ui;
        var item = row.data;
        if (item == null)
        {
            ui.titleText.text = active.channelTitle;
            ui.bodyText.text = "暂无消息";
            ui.tradePanel.SetActive(false);
            return;
        }
        ui.titleText.text = active.channelTitle + "｜" + item.title;
        ui.bodyText.text = item.body;
        // 只有已购买的文章才在正文后追加解锁内容。
        if (item.hasOffer && item.purchased)
            ui.bodyText.text += "\n\n已解锁情报：\n" + item.unlockedText;
        bool canAct = !dayEnded && timeController.Remaining > 0;
        ui.tradePanel.SetActive(item.hasOffer);
        if (item.hasOffer)
        {
            ui.tradeText.text = item.purchased ? "交易提示：已支付" :
                $"交易提示：{item.offerText}\n价格：{item.price} 元";
            if (!string.IsNullOrEmpty(row.paymentMessage))
                ui.tradeText.text += "\n" + row.paymentMessage;
            ui.payButton.gameObject.SetActive(!item.purchased);
            ui.payButton.interactable = canAct && !item.purchased &&
                                        item.price > 0;
        }
    }

    private void RefreshRows(bool resetScroll = false)
    {
        if (!active) return;
        var scroll = active.scrollRect;
        // 更新内容时尽量保持阅读位置，只有重新进入才回到顶部。
        float y = scroll.content.anchoredPosition.y;
        foreach (var row in rows) RenderRow(row);
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
        Canvas.ForceUpdateCanvases();
        scroll.StopMovement();
        if (resetScroll) scroll.verticalNormalizedPosition = 1f;
        else
        {
            float maxY = Mathf.Max(0, scroll.content.rect.height -
                                     scroll.viewport.rect.height);
            Vector2 pos = scroll.content.anchoredPosition;
            pos.y = Mathf.Clamp(y, 0, maxY);
            scroll.content.anchoredPosition = pos;
        }
    }

    // 已读定义为文章首次有一部分进入视口，不等于实际读完。
    private void LateUpdate() { MarkVisible(); }
    private void MarkVisible()
    {
        if (!active) return;
        RectTransform viewport = active.scrollRect.viewport;
        Rect rect = viewport.rect;
        foreach (var row in rows)
        {
            if (row.data == null || row.data.isRead || !row.ui) continue;
            Bounds b = RectTransformUtility.CalculateRelativeRectTransformBounds(
                viewport, row.ui.transform);
            if (b.size.y > 0 && b.max.y > rect.yMin &&
                b.min.y < rect.yMax && b.max.x > rect.xMin &&
                b.min.x < rect.xMax)
            {
                row.data.isRead = true;
                Debug.Log($"Read {active.channelTitle}/{row.data.title}");
            }
        }
    }

    // 先检查价格和已购状态，避免同一篇文章重复扣款。
    private void Pay(Row row)
    {
        if (!active || !rows.Contains(row) || row.data == null ||
            dayEnded || timeController.Remaining <= 0) return;
        var item = row.data;
        if (!item.hasOffer || item.purchased || item.price <= 0) return;
        if (paymentGateway.TryPay(item.price))
        {
            item.purchased = true;
            row.paymentMessage = "";
        }
        else row.paymentMessage = "支付失败：余额不足或接口未接入";
        RefreshRows();
    }

    // 进入渠道恰好用完时间时，通知牌桌结束当天。
    private void EndIfEmpty()
    {
        if (timeController.Remaining == 0) cardBoard.RequestEndDay();
    }
    // 时间变化时刷新入口和支付按钮的可用状态。
    private void OnTimeChanged(int remaining)
    {
        RefreshEntries();
        RefreshRows();
    }
    // 进入次日后关闭旧窗口，重新开放可用入口。
    private void BeginDay()
    {
        day++;
        dayEnded = false;
        CloseWindow();
        RefreshEntries();
    }
    // 日终时锁定操作，当前窗口仍可继续阅读。
    private void OnDayEnded()
    {
        dayEnded = true;
        RefreshEntries();
        RefreshRows();
    }
    private void RefreshEntries()
    {
        bool canEnter = !dayEnded && timeController.Remaining > 0;
        foreach (var v in views) v.entryButton.interactable = canEnter;
    }
    private void CloseWindow()
    {
        if (!active) return;
        Button opener = active.entryButton;
        // 先隐藏再销毁副本；原模板和原文章数据保留。
        foreach (var row in rows)
        {
            row.ui.gameObject.SetActive(false);
            Destroy(row.ui.gameObject);
        }
        rows.Clear();
        active.gameObject.SetActive(false);
        active = null;
        desktopGroup.interactable = true;
        desktopGroup.blocksRaycasts = true;
        RefreshEntries();
        if (opener.interactable) opener.Select();
        ReadingClosed?.Invoke();
    }
    // 停用时解除监听，避免再次启用时重复响应点击。
    private void OnDisable()
    {
        if (!bound) return;
        news.entryButton.onClick.RemoveListener(OpenNews);
        chat.entryButton.onClick.RemoveListener(OpenChat);
        mail.entryButton.onClick.RemoveListener(OpenMail);
        dm.entryButton.onClick.RemoveListener(OpenDM);
        foreach (var v in views)
            v.returnButton.onClick.RemoveListener(CloseWindow);
        timeController.TimeChanged -= OnTimeChanged;
        timeController.DayStarted -= BeginDay;
        cardBoard.DayEndRequested -= OnDayEnded;
        bound = false;
        CloseWindow();
    }
}