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
                List<Diak> diak = JsonSerializer.Deserialize<List<Diak>>(Diakaokstring);
                Datagrid.ItemsSource = diak;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Hiba történt a diákok betöltésekor: " + ex.Message);
            }
        }
    }
}
