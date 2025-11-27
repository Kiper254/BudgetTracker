using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace BudgetTracker
{
    public partial class MainWindow : Window
    {
        ObservableCollection<Transaction> Transactions;
        DataService Data;

        public MainWindow()
        {
            InitializeComponent();
            Data = new DataService("data.json");
            Transactions = new ObservableCollection<Transaction>(Data.Load());
            TransactionGrid.ItemsSource = Transactions;
            UpdateSummary();
        }

        void AddTransaction(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(AmountBox.Text, out decimal amount)) return;
            if (!DateBox.SelectedDate.HasValue) return;
            if (string.IsNullOrWhiteSpace(NameBox.Text)) return;

            var t = new Transaction
            {
                Name = NameBox.Text,
                Amount = amount,
                Date = DateBox.SelectedDate.Value
            };

            Transactions.Add(t);
            Data.Save(Transactions.ToList());
            UpdateSummary();

            NameBox.Text = "";
            AmountBox.Text = "";
            DateBox.SelectedDate = null;
        }

        void UpdateSummary()
        {
            var now = DateTime.Now;
            var sum = Transactions
                .Where(t => t.Date.Year == now.Year && t.Date.Month == now.Month)
                .Sum(t => t.Amount);

            SummaryText.Text = sum.ToString("0.00");
        }
    }
}
