using System;
using UnityEngine;

// A 的支付入口；正式现金仍由 B 管理。
public class InformationPaymentGateway : MonoBehaviour
{
    // 在 Inspector 勾选后，支付时使用本地测试余额。
    [SerializeField] private bool testMode = false;
    [Min(0)][SerializeField] private int startingTestBalance = 40;
    [SerializeField] private int testBalance;
    private Func<int, bool> paymentHandler;

    private void Awake()
    {
        // 仅供独立测试，不代表真实游戏资金。
        testBalance = Mathf.Max(0, startingTestBalance);
    }

    // 联调时由 GameBridge 绑定 B 的真实扣款方法。
    public void BindPaymentHandler(Func<int, bool> handler)
    {
        paymentHandler = handler;
    }

    // 成功扣款才返回 true，文章收到成功结果后才解锁。
    public bool TryPay(int amount)
    {
        if (amount <= 0) return false;
        if (testMode)
        {
            // 余额不足时完全不修改测试余额。
            if (testBalance < amount) return false;
            testBalance -= amount;
            return true;
        }

        // 正式模式未接入 B 时拒绝支付，不假装成功。
        return paymentHandler != null && paymentHandler(amount);
    }
}