using System;
using UnityEngine;

namespace Kurumi.Integration
{
    [DefaultExecutionOrder(200)]
    public sealed class IntegrationPaymentAdapter : MonoBehaviour
    {
        [SerializeField] private InformationPaymentGateway gateway;
        [SerializeField] private StockController economy;
        [SerializeField] private TimeController clock;
        [SerializeField] private GameBridge bridge;
        private bool bound;
        private bool paying;

        private void OnEnable()
        {
            if (!gateway || !economy || !clock || !bridge)
            {
                Debug.LogError("[Integration] Payment adapter has invalid scene references.", this);
                enabled = false;
                return;
            }
            gateway.BindPaymentHandler(TryPay);
            bound = true;
        }

        private void OnDisable()
        {
            if (bound && gateway) gateway.BindPaymentHandler(null);
            bound = false;
        }

        public bool TryPay(int amount)
        {
            if (!isActiveAndEnabled || paying || amount <= 0 || !bridge.CanAct ||
                clock.Remaining <= 0 || economy.Money < amount) return false;
            decimal before = economy.Money;
            decimal after = before - amount;
            paying = true;
            try
            {
                // The public B property also broadcasts the existing money/UI event.
                economy.Money = after;
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
                // Legacy property writes before notifying observers. A throwing observer
                // must not make an already committed debit look like a failed purchase.
                return economy.Money == after;
            }
            finally { paying = false; }
        }
    }
}
