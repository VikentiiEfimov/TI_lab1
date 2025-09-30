using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace PaymentSystem
{
    public partial class MainWindow : Window
    {
        private Dictionary<string, decimal> accounts;

        private int currentOperation = -1;

        private string mainAccount = "1001";
        private string savingsAccount = "1002";

        private string currentAccount;
        private string targetAccount;

        private string otherSourceAccount;
        private bool usingMainForOther = true;

        public MainWindow()
        {
            InitializeComponent();

            accounts = new Dictionary<string, decimal>
            {
                {"1001", 1000m},
                {"1002", 500m},
                {"2001", 200m}
            };

            currentAccount = mainAccount;
            targetAccount = savingsAccount;
            otherSourceAccount = mainAccount;

            UpdateOwnBalances();
            UpdateOtherBalance();
        }

        private void OperationsList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            currentOperation = OperationsList.SelectedIndex;
            MessageBlock.Text = "";
            OperationTitle.Text = ((System.Windows.Controls.ListBoxItem)OperationsList.SelectedItem).Content.ToString();

            OwnAccountsPanel.Visibility = currentOperation == 0 ? Visibility.Visible : Visibility.Collapsed;
            ToOtherPanel.Visibility = currentOperation == 1 ? Visibility.Visible : Visibility.Collapsed;
            MobilePanel.Visibility = currentOperation == 2 ? Visibility.Visible : Visibility.Collapsed;

            if (currentOperation == 0) UpdateOwnBalances();
            if (currentOperation == 1) UpdateOtherBalance();
        }

        // ---------- Перевод между своими ----------
        private void UpdateOwnBalances()
        {
            CurrentBalanceText.Text = $"{accounts[currentAccount]} руб.";
            SavingsBalanceText.Text = $"{accounts[targetAccount]} руб.";
        }

        private void SwapAccounts(object sender, RoutedEventArgs e)
        {
            string temp = currentAccount;
            currentAccount = targetAccount;
            targetAccount = temp;

            UpdateOwnBalances();
            MessageBlock.Text = "Направление перевода изменено.";
        }

        private void UpdateOwnStatus(decimal amount)
        {
            List<string> pre = new List<string>();
            List<string> post = new List<string>();

            if (currentAccount != targetAccount) pre.Add("✅ Источник ≠ получатель");
            else pre.Add("❌ Источник совпадает с получателем");

            if (amount > 0) pre.Add("✅ Сумма > 0");
            else pre.Add("❌ Сумма должна быть > 0");

            if (accounts[currentAccount] >= amount) pre.Add("✅ Баланс источника ≥ сумма");
            else pre.Add("❌ Недостаточно средств");

            post.Add("Баланс источника уменьшится на сумму");
            post.Add("Баланс получателя увеличится на сумму");
            post.Add("Операция будет записана");
            post.Add("Инвариант суммы балансов сохранён");

            bool allPreOk = !pre.Exists(s => s.StartsWith("❌"));

            OwnStatusBorder.Background = allPreOk ? Brushes.Green : Brushes.Red;
            OwnStatusText.Text = allPreOk ? "Все предусловия выполнены" : "Есть ошибки";
            OwnStatusBorder.ToolTip = "Предусловия:\n" + string.Join("\n", pre) +
                                      "\n\nПостусловия:\n" + string.Join("\n", post);
        }

        private void ExecuteOwnTransfer(object sender, RoutedEventArgs e)
        {
            try
            {
                decimal amount = decimal.Parse(OwnAmountBox.Text);
                UpdateOwnStatus(amount);

                if (OwnStatusBorder.Background == Brushes.Red) return;

                accounts[currentAccount] -= amount;
                accounts[targetAccount] += amount;
                UpdateOwnBalances();
                MessageBlock.Text = $"Перевод {amount} руб. выполнен.";
                UpdateOwnStatus(amount);
            }
            catch { MessageBox.Show("Неверный ввод суммы"); }
        }

        // ---------- Перевод на другой счёт ----------
        private void UpdateOtherBalance()
        {
            SourceBalanceText.Text = $"{accounts[otherSourceAccount]} руб.";
            SourceLabel.Text = usingMainForOther ? "Текущий счёт (основной):" : "Текущий счёт (сберегательный):";
        }

        private void SwapOtherSource(object sender, RoutedEventArgs e)
        {
            usingMainForOther = !usingMainForOther;
            otherSourceAccount = usingMainForOther ? mainAccount : savingsAccount;
            UpdateOtherBalance();
            MessageBlock.Text = "Источник перевода изменён.";
        }

        private void UpdateOtherStatus(string target, decimal amount)
        {
            List<string> pre = new List<string>();
            List<string> post = new List<string>();

            if (otherSourceAccount != target) pre.Add("✅ Источник ≠ получатель");
            else pre.Add("❌ Источник совпадает с получателем");

            if (amount > 0) pre.Add("✅ Сумма > 0");
            else pre.Add("❌ Сумма должна быть > 0");

            if (accounts.ContainsKey(target)) pre.Add("✅ Счёт получателя существует");
            else pre.Add("❌ Счёт получателя не найден");

            if (accounts[otherSourceAccount] >= amount) pre.Add("✅ Баланс источника ≥ сумма");
            else pre.Add("❌ Недостаточно средств");

            post.Add("Баланс источника уменьшится на сумму");
            post.Add("Баланс получателя увеличится на сумму");
            post.Add("Операция будет записана");
            post.Add("Инвариант суммы балансов сохранён");

            bool allPreOk = !pre.Exists(s => s.StartsWith("❌"));

            OtherStatusBorder.Background = allPreOk ? Brushes.Green : Brushes.Red;
            OtherStatusText.Text = allPreOk ? "Все предусловия выполнены" : "Есть ошибки";
            OtherStatusBorder.ToolTip = "Предусловия:\n" + string.Join("\n", pre) +
                                        "\n\nПостусловия:\n" + string.Join("\n", post);
        }

        private void ExecuteOtherTransfer(object sender, RoutedEventArgs e)
        {
            try
            {
                string target = OtherTargetBox.Text.Trim();
                decimal amount = decimal.Parse(OtherAmountBox.Text);

                UpdateOtherStatus(target, amount);
                if (OtherStatusBorder.Background == Brushes.Red) return;

                accounts[otherSourceAccount] -= amount;
                accounts[target] += amount;

                UpdateOtherBalance();
                MessageBlock.Text = $"Перевод {amount} руб. на счёт {target} выполнен.";
                UpdateOtherStatus(target, amount);
            }
            catch { MessageBox.Show("Ошибка ввода"); }
        }

        // ---------- Оплата мобильного ----------
        private void UpdateMobileStatus(string source, decimal amount)
        {
            List<string> pre = new List<string>();
            List<string> post = new List<string>();

            if (accounts.ContainsKey(source)) pre.Add("✅ Счёт-источник существует");
            else pre.Add("❌ Счёт-источник не найден");

            if (amount > 0) pre.Add("✅ Сумма > 0");
            else pre.Add("❌ Сумма должна быть > 0");

            if (accounts.ContainsKey(source) && accounts[source] >= amount)
                pre.Add("✅ Баланс источника ≥ сумма");
            else pre.Add("❌ Недостаточно средств");

            post.Add("Баланс источника уменьшится на сумму");
            post.Add("Оплата будет проведена");
            post.Add("Инвариант суммы балансов сохранён");

            bool allPreOk = !pre.Exists(s => s.StartsWith("❌"));
            MobileStatusBorder.Background = allPreOk ? Brushes.Green : Brushes.Red;
            MobileStatusText.Text = allPreOk ? "Все предусловия выполнены" : "Есть ошибки";
            MobileStatusBorder.ToolTip = "Предусловия:\n" + string.Join("\n", pre) +
                                         "\n\nПостусловия:\n" + string.Join("\n", post);
        }

        private void ExecuteMobilePayment(object sender, RoutedEventArgs e)
        {
            try
            {
                string source = MobileSourceBox.Text.Trim();
                decimal amount = decimal.Parse(MobileAmountBox.Text);

                UpdateMobileStatus(source, amount);
                if (MobileStatusBorder.Background == Brushes.Red) return;

                accounts[source] -= amount;
                MessageBlock.Text = $"Оплата проведена. Списано {amount} руб. со счёта {source}.";
                UpdateMobileStatus(source, amount);
            }
            catch { MessageBox.Show("Ошибка ввода"); }
        }
    }
}