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
using System.Windows.Navigation;
using System.Windows.Shapes;
using VendingWPFv2.Models;
using VendingWPFv2.Windows;
using Microsoft.EntityFrameworkCore;

namespace VendingWPFv2.Pages
{
    /// <summary>
    /// Логика взаимодействия для VendingMachines.xaml
    /// </summary>
    public partial class VendingMachines : Page
    {
        private readonly VendingMachines11Context _context;
        public VendingMachines()
        {
            InitializeComponent();
            _context = new VendingMachines11Context();
            LoadMachines();
        }

        private void LoadMachines()
        {
            DGridMachines.ItemsSource = _context.ВендинговыйАппаратs
                .Include(v => v.КодИзготовительNavigation)
                .ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var addMachine = button.DataContext as ВендинговыйАппарат;

            AddEdit add = new AddEdit(_context, addMachine);
            add.ShowDialog();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selectedMachine = DGridMachines.SelectedItem as ВендинговыйАппарат;

            AddEdit add = new AddEdit(_context, selectedMachine);
            add.ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var deleteMachine = DGridMachines.SelectedItem as ВендинговыйАппарат;
            if (MessageBox.Show("Вы точно хотите удалить ТА из базы данных?", "Удалить ТА", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Remove(deleteMachine);
                MessageBox.Show("ТА удален успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            _context.SaveChanges();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            LoadMachines();
        }
    }
}
