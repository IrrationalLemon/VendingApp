using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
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
using VendingWpfV33.Models;

namespace VendingWpfV33.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddEdit.xaml
    /// </summary>
    public partial class AddEdit : Window
    {
        HttpClient client = new HttpClient();
        ВендинговыйАппарат machine;
        bool isAdd = false;
        public AddEdit(ВендинговыйАппарат machine)
        {
            client.BaseAddress = new Uri("https://localhost:7049/api/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
                );
            InitializeComponent();

            if(machine == null)
            {
                machine = new ВендинговыйАппарат();
                isAdd = true;
                this.machine = machine;
            }
            else
            {
                Location_txt.Text = machine.Местоположение;
                Model_txt.Text = machine.Модель;
                Finance_txt.Text = machine.Доход.ToString();
                SerialNumber_txt.Text = machine.СерийныйНомер.ToString();
                StockNumber_txt.Text = machine.ИнвентарныйНомер.ToString();

            }
            this.machine = machine;
        }

        public async Task LoadComboBoxesAsync()
        {
            var prod = await client.GetFromJsonAsync<List<Изготовитель>>("producers");
            ProducerBox.ItemsSource = prod;

            var stat = await client.GetFromJsonAsync<List<Статус>>("status");
            StatusBox.ItemsSource = stat;

            var types = await client.GetFromJsonAsync<List<ТипАппарата>>("type");
            TypeBox.ItemsSource = types;

            var cal = await client.GetFromJsonAsync<List<Календарь>>("calendar");
            CalendarBox.ItemsSource = cal;

            var res = await client.GetFromJsonAsync<List<Ресурс>>("resource");
            ResourceBox.ItemsSource = res;

            var cnt = await client.GetFromJsonAsync<List<СтранаПроизводства>>("country");
            CountryBox.ItemsSource = cnt;

            if(!isAdd)
            {
                ProducerBox.SelectedValue = machine.КодИзготовитель;
                StatusBox.SelectedValue = machine.КодСтатус;
                TypeBox.SelectedValue = machine.КодТипАппарата;
                CalendarBox.SelectedValue = machine.КодКалендарь;
                ResourceBox.SelectedValue = machine.КодРесурс;
                CountryBox.SelectedValue = machine.КодСтранаПроизводства;
            }
        }
        private async void LoadComboBoxes()
        {
            this.GetInfo();
        }

        private async void GetInfo()
        {
            var response_1 = await client.GetStringAsync("producers");
            var producers = JsonConvert.DeserializeObject<List<Изготовитель>>(response_1); // изготовитель
            ProducerBox.ItemsSource = producers;

            var response_2 = await client.GetStringAsync("machines/status");
            var status = JsonConvert.DeserializeObject<List<Статус>>(response_2); // статус
            StatusBox.ItemsSource = status;

            var response_3 = await client.GetStringAsync("machines/type");
            var type = JsonConvert.DeserializeObject<List<ТипАппарата>>(response_3); // тип та
            TypeBox.ItemsSource = type;

            var response_4 = await client.GetStringAsync("machines/calendar");
            var calendar = JsonConvert.DeserializeObject<List<Календарь>>(response_4); // календарь
            CalendarBox.ItemsSource = calendar;

            var response_5 = await client.GetStringAsync("machines/resource");
            var resource = JsonConvert.DeserializeObject<List<Ресурс>>(response_5); // ресурс
            ResourceBox.ItemsSource = resource;

            var response_6 = await client.GetStringAsync("machines/country");
            var country = JsonConvert.DeserializeObject<List<СтранаПроизводства>>(response_6);
            CountryBox.ItemsSource = country;
        }


        private async void btn_save_Click(object sender, RoutedEventArgs e)
        {
            if(!double.TryParse(Finance_txt.Text, out var доход))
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

            if (ProducedDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату изготовления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (ExplDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату начала эксплуатации!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            this.machine.Местоположение = Location_txt.Text;
            this.machine.Модель = Model_txt.Text;
            this.machine.Доход = доход;
            this.machine.СерийныйНомер = серийныйНомер;
            this.machine.ИнвентарныйНомер = инвентарныйНомер;
            this.machine.ДатаИзготовления = DateOnly.FromDateTime(ProducedDate.SelectedDate.Value);
            this.machine.ДатаНачалаЭксплуатации = DateOnly.FromDateTime(ExplDate.SelectedDate.Value);
            this.machine.КодИзготовитель = (int)ProducerBox.SelectedValue;
            this.machine.КодКалендарь = (int)CalendarBox.SelectedValue;
            this.machine.КодРесурс = (int)ResourceBox.SelectedValue;
            this.machine.КодСтатус = (int)StatusBox.SelectedValue;
            this.machine.КодТипАппарата = (int)TypeBox.SelectedValue;
            this.machine.КодСтранаПроизводства = (int)CountryBox.SelectedValue;
            this.machine.КодСотрудник = null;
            this.machine.КодПользователь = null;

            if (isAdd)
            {
                var response = await client.PostAsJsonAsync("machines", machine);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("ТА успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка сервера: {error}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                var response = await client.PutAsJsonAsync("api/machines/" + machine.СерийныйНомер, machine);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("ТА успешно изменен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка сервера: {error}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
