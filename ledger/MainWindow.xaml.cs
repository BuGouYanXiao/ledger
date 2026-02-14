using ledger.Models;
using System;
using ledger;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Threading;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ledger
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly HttpClient _http = new HttpClient();
        private readonly DispatcherTimer _timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            using (var db = new LedgerContext())
            {
                db.Database.EnsureCreated();
            }
            LoadCosts();
            this.Loaded += MainWindow_Loaded;
            SUMincomeCosts();
            Guest();
            _timer.Interval = TimeSpan.FromSeconds(6);
            _timer.Tick += async (s, e) => await RefreshMarket();
            _timer.Start();

            _ = RefreshMarket();

        }
        private void B_today_Click(object sender, RoutedEventArgs e)
        {
            dateSelect.SelectedDate = DateTime.Today;
            SUMincomeCosts();

        }

        private void B_yestoday_Click(object sender, RoutedEventArgs e)
        {
            dateSelect.SelectedDate = DateTime.Today.AddDays(-1);
            SUMincomeCosts();

        }

        private void B_left1_Click(object sender, RoutedEventArgs e)
        {
            if (dateSelect.SelectedDate == null)
                dateSelect.SelectedDate = DateTime.Today.AddDays(-1);
            else
                dateSelect.SelectedDate = dateSelect.SelectedDate.Value.AddDays(-1);
            SUMincomeCosts();

        }

        private void B_right1_Click(object sender, RoutedEventArgs e)
        {
            if (dateSelect.SelectedDate == null)
                dateSelect.SelectedDate = DateTime.Today.AddDays(+1);
            else
                dateSelect.SelectedDate = dateSelect.SelectedDate.Value.AddDays(+1);
            SUMincomeCosts();

        }
       
        private void B_costs_Click(object sender, RoutedEventArgs e)
        {
            if (CB_costs.Text == "支出"|| textbox_price.Text == null)
            { LoadCosts(); 
                dataoutput.Foreground = (Brush)new BrushConverter().ConvertFrom("#FF28A1D2");
                
                return; }//切换显示收入
            if (CB_costs.Text == "支出")
            {System.Windows.MessageBox.Show("失敗，支出を選んでください", "Error", MessageBoxButton.OK, MessageBoxImage.Error);return; }
            if (!int.TryParse(textbox_price.Text, out int amount))
            { System.Windows.MessageBox.Show("失敗，ただしい金額を入力してください", "Error", MessageBoxButton.OK, MessageBoxImage.Error);return; }
            
            string category = ((ComboBoxItem)CB_costs.SelectedItem).Content.ToString();//下拉框选中赋值给cate
        
            amount = int.Parse(textbox_price.Text);//价格赋值给amount
            DateTime dateis = dateSelect.SelectedDate ?? DateTime.Today;
            using var writeData = new LedgerContext();
            var cost = new Cost
            {
                Name = category,
                Much = amount,
                Dateee = dateis,
            };
            writeData.Costs.Add(cost);
            writeData.SaveChanges();
            LoadCosts();
            SUMincomeCosts();
            System.Windows.MessageBox.Show("Sucess","追加",MessageBoxButton.OK,MessageBoxImage.Information);
            textbox_price.Text = null;
        }

        private void B_income_Click(object sender, RoutedEventArgs e)
        {
            if (CB_income.Text == "収入" || textbox_price.Text == null)
            { Loadincome();
                dataoutput.Foreground = (Brush)new BrushConverter().ConvertFrom("#FFF79624");
                
                return; }//切换显示收入
            if (CB_income.Text == "収入")
            { System.Windows.MessageBox.Show("失敗,収入を選んでください", "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }
           
            if ( !int.TryParse(textbox_price.Text, out int amount))
            { System.Windows.MessageBox.Show("失敗，ただしい金額を入力してください", "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            string category = ((ComboBoxItem)CB_income.SelectedItem).Content.ToString();//下拉框选中赋值给cate
            amount = int.Parse(textbox_price.Text);//价格赋值给amount
            DateTime dateis = dateSelect.SelectedDate ?? DateTime.Today;
            using var writeData = new LedgerContext();
            var income = new Income
            {
                Name = category,
                Much = amount,
                Dateee = dateis,
            };
            writeData.Incomes.Add(income);
            writeData.SaveChanges();
            Loadincome();
            SUMincomeCosts();
            System.Windows.MessageBox.Show("Sucess", "追加", MessageBoxButton.OK, MessageBoxImage.Information);
            textbox_price.Text = null;
        }
        private void LoadCosts()
        {
            using var db = new LedgerContext();
            dataoutput.ItemsSource = db.Costs.ToList();
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadCosts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库连接失败: " + ex.Message);
            }
        }

        private void Loadincome() 
        {
            using var db =new LedgerContext();
            dataoutput.ItemsSource= db.Incomes.ToList();
        }
        private decimal sumincome() 
        {
            DateTime dateis = dateSelect.SelectedDate ?? DateTime.Today;
            using var db =new LedgerContext();
            var total =db.Incomes.Where(x=>x.Dateee.Year ==dateis.Year && x.Dateee.Month == dateis.Month).Sum(x=>x.Much);
            return total;
        }
        private decimal sumcosts() 
        {
            DateTime dateis = dateSelect.SelectedDate ?? DateTime.Today;
            using var db = new LedgerContext();
            var total = db.Costs.Where(x => x.Dateee.Year == dateis.Year && x.Dateee.Month == dateis.Month).Sum(x => x.Much);
            
            return total;
        }
        private void SUMincomeCosts()
        {
            decimal income = sumincome();
            decimal costs=sumcosts();
           decimal sum = income-costs;
            int adv = (int)costs/30;
            label_income.Content = $"収入： ￥{income}";
            label_costs.Content = $"支出： ￥{costs}";
            label_sum.Content = $"残高: ￥{ sum}";
            label_average.Content = $"日均支出：￥{adv}";
        }
        private void dateSelect_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            SUMincomeCosts();
        }


        private void CB_costs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CB_income.Text  = "収入";
        }

        private void CB_income_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CB_costs.Text = "支出";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CB_costs.Text = "支出";
            CB_income.Text = "収入";
        }

        private void But_calc_Click(object sender, RoutedEventArgs e)
        {
            try { Process.Start(new ProcessStartInfo("calc.exe") { UseShellExecute = true }); }
            catch (Exception ex)
            {
                MessageBox.Show("電卓はまだありません：" + ex.Message);
            }
        }
        private void Guest()
        {
            string realPath = @"Images\SuperLedgerGuest.jpg";
            //string viewPath = System.IO.Path.GetFullPath(realPath);
            string viewPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, realPath);

            try
            {
                Process.Start(new ProcessStartInfo { FileName = viewPath, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error：案内図のエラーです" + ex.Message);
            }
        }
        private void DataGridList_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                var memo = dataoutput.SelectedItem;
                if (memo != null)
                {
                    delectData();
                    e.Handled = true;
                }
            }

        }
        void delectData()
        {
            using var db = new LedgerContext();
            var del_Cost = dataoutput.SelectedItem as Cost;
            var del_Income= dataoutput.SelectedItem as Income;

            if (dataoutput.SelectedItem is Cost costItem)
            {
                var entity = db.Costs.FirstOrDefault(m => m.Id == del_Cost.Id);
                if (entity != null)
                {
                    db.Costs.Remove(entity);
                    db.SaveChanges();
                }
                LoadCosts();
            }
            else 
            {
                var entity = db.Incomes.FirstOrDefault(m => m.Id == del_Income.Id);
                if (entity != null)
                {
                    db.Incomes.Remove(entity);
                    db.SaveChanges();
                }
                Loadincome();
            }

                var result = MessageBox.Show("削除確認", "確認", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (result != MessageBoxResult.OK) { return; }
           
            SUMincomeCosts();
        }

        
        private async Task RefreshMarket()
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get,
                    "https://query1.finance.yahoo.com/v8/finance/chart/%5EN225");
                request.Headers.Add("User-Agent", "Mozilla/5.0");

                var nikkeiResponse = await _http.SendAsync(request);
                var nikkeiJson = await nikkeiResponse.Content.ReadAsStringAsync();

                using var nikkeiDoc = JsonDocument.Parse(nikkeiJson);

                var nikkei = nikkeiDoc.RootElement
                    .GetProperty("chart")
                    .GetProperty("result")[0]
                    .GetProperty("meta")
                    .GetProperty("regularMarketPrice")
                    .GetDecimal();

                TxtNikkei.Text = nikkei.ToString("F2");
            }
            catch
            {
                TxtNikkei.Text = "ERR";
            }

            try
            {
                var request2 = new HttpRequestMessage(HttpMethod.Get,
                    "https://query1.finance.yahoo.com/v8/finance/chart/JPY=X");
                request2.Headers.Add("User-Agent", "Mozilla/5.0");

                var usdResponse = await _http.SendAsync(request2);
                var usdJson = await usdResponse.Content.ReadAsStringAsync();

                using var usdDoc = JsonDocument.Parse(usdJson);

                var usdJpy = usdDoc.RootElement
                    .GetProperty("chart")
                    .GetProperty("result")[0]
                    .GetProperty("meta")
                    .GetProperty("regularMarketPrice")
                    .GetDecimal();

                TxtUsdJpy.Text = usdJpy.ToString("F3");
            }
            catch
            {
                TxtUsdJpy.Text = "ERR";
            }
            try
            {
                var request3 = new HttpRequestMessage(HttpMethod.Get,
                    "https://query1.finance.yahoo.com/v8/finance/chart/BTC-USD");
                request3.Headers.Add("User-Agent", "Mozilla/5.0");

                var usdResponse = await _http.SendAsync(request3);
                var usdJson = await usdResponse.Content.ReadAsStringAsync();

                using var usdDoc = JsonDocument.Parse(usdJson);

                var usdbtc = usdDoc.RootElement
                    .GetProperty("chart")
                    .GetProperty("result")[0]
                    .GetProperty("meta")
                    .GetProperty("regularMarketPrice")
                    .GetDecimal();

                BTCUSD.Text = usdbtc.ToString("F3");
            }
            catch
            {
                BTCUSD.Text = "ERR";
            }
            text225.Text = "日経225 / USDJPY/ BTCUSD   　　　　　" +DateTime.Now.ToString("yyyy/MM/dd HH:mm");
        }



        private void But_Month_Click(object sender, RoutedEventArgs e)
        {
            Window1 win = new Window1();
            win.Show();

        }
    }

}