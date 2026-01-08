using ledger.Models;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ledger
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadCosts();
            SUMincomeCosts();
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
            
            label_income.Content = $"収入： {income}";
            label_costs.Content = $"支出： {costs}";
            label_sum.Content = $"残高 { sum}";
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
    }
}