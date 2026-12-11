using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Text.Json;
using System;


namespace Diakok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diak = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
            load();
        }
        private void load()
        {
            try
            {
                string Diakaokstring = File.ReadAllText("diakok.json");
                diak = JsonSerializer.Deserialize<List<Diak>>(Diakaokstring);
                Datagrid.ItemsSource = diak;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Hiba történt a diákok betöltésekor: " + ex.Message);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Diak newDiak = new Diak(
                new Nev(Vezeteknev.Text, Keresztnev.Text),
                Telefonszam.Text,
                Email.Text,
                int.Parse(zsebpenz.Text),
                ComboBox.Text
            );
            diak.Add(newDiak);
            Datagrid.Items.Refresh();
            var options = new JsonSerializerOptions { 
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping

            };
            string jsonString = JsonSerializer.Serialize(diak);
            File.WriteAllText("diakok.json", jsonString);

        }

        private void DeleteButton_click(object sender, RoutedEventArgs e)
        {
            if (Datagrid.SelectedItem is Diak selectedDiak)
            {
                diak.Remove(selectedDiak);
                Datagrid.Items.Refresh();
                var options = new JsonSerializerOptions { 
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string jsonString = JsonSerializer.Serialize(diak, options);
                File.WriteAllText("diakok.json", jsonString);
            }
        }
    }
}
