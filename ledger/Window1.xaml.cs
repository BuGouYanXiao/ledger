using ledger.Models;
using System;
using System.Linq;
using System.Windows;

namespace ledger
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
            LoadYearMonth();
        }

        private void LoadYearMonth()
        {
            int currentYear = DateTime.Now.Year;

            // 年リスト
            for (int y = 2020; y <= currentYear + 1; y++)
                YearSelector.Items.Add(y);

            YearSelector.SelectedItem = currentYear;

            // 月リスト
            for (int m = 1; m <= 12; m++)
                MonthSelector.Items.Add(m);

            MonthSelector.SelectedItem = DateTime.Now.Month;
        }

        // 年 or 月が変更されたら呼ばれるイベント（XAML と一致）
        private void YearOrMonth_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (YearSelector.SelectedItem is int year &&
                MonthSelector.SelectedItem is int month)
            {
                LoadSummary(year, month);
            }
        }

        private void LoadSummary(int year, int month)
        {
            using var db = new LedgerContext();

            // 支出
            var costQuery = db.Costs
                .Where(c => c.Dateee.Year == year && c.Dateee.Month == month)
                .GroupBy(c => c.Name)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Much));

            var costResult = Categories.CostCategories
                .Select(cat => new MonthlySummary
                {
                    Category = cat,
                    Total = costQuery.ContainsKey(cat) ? costQuery[cat] : 0
                })
                .ToList();

            CostGrid.ItemsSource = costResult;

            // 収入
            var incomeQuery = db.Incomes
                .Where(c => c.Dateee.Year == year && c.Dateee.Month == month)
                .GroupBy(c => c.Name)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Much));

            var incomeResult = Categories.IncomeCategories
                .Select(cat => new MonthlySummary
                {
                    Category = cat,
                    Total = incomeQuery.ContainsKey(cat) ? incomeQuery[cat] : 0
                })
                .ToList();

            IncomeGrid.ItemsSource = incomeResult;
        }
    }
}