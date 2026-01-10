using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VendingWpfV33.Models;
using VendingWpfV33.Windows;

namespace VendingWpfV33.Pages
{
    /// <summary>
    /// Логика взаимодействия для MachinesPage.xaml
    /// </summary>
    public partial class MachinesPage : Page
    {
        HttpClient client = new HttpClient();  
        public MachinesPage()
        {
            client.BaseAddress = new Uri("https://localhost:7049/api/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
                );
            InitializeComponent();
            LoadMachines();
        }

        private void LoadMachines()
        {
            this.GetMachines();
        }

        private async void GetMachines()
        {
            var response = await client.GetStringAsync("machines/get-all-machines");
            var machines = JsonConvert.DeserializeObject<List<ВендинговыйАппарат>>(response);
            DGridMachines.ItemsSource = machines;
        }
        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var machine = button.DataContext as ВендинговыйАппарат;

            AddEdit add = new AddEdit(machine);
            add.ShowDialog();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            LoadMachines();
        }

        private async void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selectedMachine = DGridMachines.SelectedItem as ВендинговыйАппарат;

            AddEdit edit = new AddEdit(selectedMachine);
            await edit.LoadComboBoxesAsync();
            edit.ShowDialog();
        }

        private async void UpdateMachine(ВендинговыйАппарат вендинговыйАппарат)
        {
            await client.PutAsJsonAsync("api/machines/" + вендинговыйАппарат.СерийныйНомер, вендинговыйАппарат);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var строка = (ВендинговыйАппарат)DGridMachines.SelectedItem; // или .CurrentItem
            DeleteMachine(строка.СерийныйНомер);
        }

        private async void DeleteMachine(long serialNumber)
        {
            var uri = $"machines/{serialNumber}";
            await client.DeleteAsync(uri);
        }
    }
}
