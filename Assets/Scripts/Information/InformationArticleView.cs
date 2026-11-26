using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 单篇文章模板：每个副本拥有自己的 UI 引用。
public class InformationArticleView : MonoBehaviour
{
    // 从同一个文章模板拖入标题和正文。
    public TMP_Text titleText;
    public TMP_Text bodyText;
    // 交易卡、说明和支付按钮随各自的文章副本生成。
    public GameObject tradePanel;
    public TMP_Text tradeText;
    public Button payButton;

    // 确认引用都属于本模板，避免修改另一篇文章的内容。
    public bool IsConfigured()
    {
        return titleText && bodyText && tradePanel && tradeText &&
            payButton &&
            titleText.transform.IsChildOf(transform) &&
            bodyText.transform.IsChildOf(transform) &&
            tradePanel.transform.IsChildOf(transform) &&
            tradeText.transform.IsChildOf(tradePanel.transform) &&
            payButton.transform.IsChildOf(tradePanel.transform);
    }
}