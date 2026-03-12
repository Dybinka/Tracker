using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Tracker
{
    public class Discipline
    {
        public string Name { get; set; }
        public bool IsPassed { get; set; }

        public string StatusColor
        {
            get { return IsPassed ? "#4CAF50" : "#f44336"; }
        }
    }

    public partial class MainWindow : Window
    {
        private List<Discipline> allDisciplines = new List<Discipline>();
        private List<Discipline> filteredDisciplines = new List<Discipline>();
        private string filePath = "disciplines.txt";

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (rbAll.IsChecked == true)
            {
                filteredDisciplines = allDisciplines.ToList();
            }
            else if (rbPassed.IsChecked == true)
            {
                filteredDisciplines = allDisciplines.Where(d => d.IsPassed).ToList();
            }
            else if (rbNotPassed.IsChecked == true)
            {
                filteredDisciplines = allDisciplines.Where(d => !d.IsPassed).ToList();
            }

            lstDisciplines.ItemsSource = null;
            lstDisciplines.ItemsSource = filteredDisciplines;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = txtNewDiscipline.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название дисциплины!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedComboItem = cmbNewStatus.SelectedItem as ComboBoxItem;
            bool isPassed = selectedComboItem?.Tag?.ToString() == "True";

            allDisciplines.Add(new Discipline
            {
                Name = name,
                IsPassed = isPassed
            });

            txtNewDiscipline.Clear();
            cmbNewStatus.SelectedIndex = 0;

            UpdateDisplay();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lstDisciplines.SelectedItem is Discipline selected)
            {
                var result = MessageBox.Show($"Удалить дисциплину \"{selected.Name}\"?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    allDisciplines.Remove(selected);
                    UpdateDisplay();
                }
            }
            else
            {
                MessageBox.Show("Выберите дисциплину для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (lstDisciplines.SelectedItem is Discipline selected)
            {
                selected.IsPassed = !selected.IsPassed;
                UpdateDisplay();
            }
            else
            {
                MessageBox.Show("Выберите дисциплину!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Простое сохранение в текстовый файл
                using (StreamWriter file = new StreamWriter(filePath))
                {
                    foreach (var d in allDisciplines)
                    {
                        // Формат: Name|IsPassed
                        file.WriteLine($"{d.Name}|{d.IsPassed}");
                    }
                }
                MessageBox.Show("Данные сохранены!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnDisplay_Click(object sender, RoutedEventArgs e)
        {
            UpdateDisplay();
        }

        private void lstDisciplines_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    allDisciplines.Clear();
                    string[] lines = File.ReadAllLines(filePath);

                    foreach (var line in lines)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 2)
                        {
                            allDisciplines.Add(new Discipline
                            {
                                Name = parts[0],
                                IsPassed = bool.Parse(parts[1])
                            });
                        }
                    }
                }
            }
            catch
            {
                allDisciplines = new List<Discipline>();
            }
        }
    }
}