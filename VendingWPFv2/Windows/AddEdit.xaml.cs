using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VendingWPFv2.Models;

namespace VendingWPFv2.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddEdit.xaml
    /// </summary>
    public partial class AddEdit : Window
    {
        private readonly VendingMachines11Context _context;
        ВендинговыйАппарат machine;
        bool isAdd = false;
        public AddEdit(VendingMachines11Context context, ВендинговыйАппарат machine)
        {
            InitializeComponent();
            _context = context;
            if (machine == null)
            {
                machine = new ВендинговыйАппарат();
                this.machine = machine;
                isAdd = true;
            }
            else
            {
                Location_txt.Text = machine.Местоположение;
                Model_txt.Text = machine.Модель;
                Finance_txt.Text = machine.Доход.ToString();
                SerialNumber_txt.Text = machine.СерийныйНомер.ToString();
                StockNumber_txt.Text = machine.ИнвентарныйНомер.ToString();

                ProducerBox.SelectedIndex = (int)machine.КодИзготовитель - 1;
                StatusBox.SelectedIndex = (int)machine.КодСтатус - 1;
                TypeBox.SelectedIndex = (int)machine.КодТипАппарата - 1;
                CalendarBox.SelectedIndex = (int)machine.КодКалендарь - 1;
                ResourceBox.SelectedIndex = (int)machine.КодРесурс - 1;
                CountryBox.SelectedIndex = (int)machine.КодСтранаПроизводства - 1;
            }
            this.machine = machine;
        }

        private void btn_save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(Finance_txt.Text, out var доход))
                {
                    MessageBox.Show("Введите числовое значение!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                if (!long.TryParse(SerialNumber_txt.Text, out var серийныйНомер))
                {
                    MessageBox.Show("Введите числовое значение!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                if (!long.TryParse(StockNumber_txt.Text, out var инвентарныйНомер))
                {
                    MessageBox.Show("Введите числовое значение!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                this.machine.Местоположение = Location_txt.Text;
                this.machine.Модель = Model_txt.Text;
                this.machine.Доход = доход;
                this.machine.СерийныйНомер = серийныйНомер;
                this.machine.ИнвентарныйНомер = инвентарныйНомер;
                this.machine.КодИзготовитель = ProducerBox.SelectedIndex + 1;
                this.machine.КодСтатус = StatusBox.SelectedIndex + 1;
                this.machine.КодТипАппарата = TypeBox.SelectedIndex + 1;
                this.machine.КодКалендарь = CalendarBox.SelectedIndex + 1;
                this.machine.КодРесурс = ResourceBox.SelectedIndex + 1;
                this.machine.КодСтранаПроизводства = CountryBox.SelectedIndex + 1;

                if (isAdd)
                {
                    _context.Add(machine);
                }
                _context.SaveChanges();
                MessageBox.Show("Сохранено успешно", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при сохранении: {ex.Message}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
