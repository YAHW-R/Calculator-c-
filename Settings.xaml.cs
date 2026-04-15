using Calculadora.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.IO;
using Microsoft.Win32;

namespace Calculadora
{
    /// <summary>
    /// Lógica de interacción para Settings.xaml
    /// </summary>
    public partial class Settings : Window
    {
        public Config config;
        Calculator Calculator;
        string lenSpanish = "Spanish";
        string lenEnglish = "English";

        public Settings(Calculator calculator,Config _config)
        {
            InitializeComponent();
            config = _config;
            Calculator = calculator;

            SetLenguage();
            GetKeyANS.Content = config.AnsKey;
            GetKeyDLoad.Content = config.DLoadKey;

            var LenguagesList = new List<Lenguajes>();
            LenguagesList.Add(new Lenguajes(){ LenguageName = lenEnglish});
            LenguagesList.Add(new Lenguajes(){ LenguageName = lenSpanish});

            Lenguages.ItemsSource = LenguagesList;
        }

        private void GotFocusPath(object sender, RoutedEventArgs e)
        {
            PathInput.Foreground = (SolidColorBrush)Application.Current.Resources["BlackBrush"];
            PathInput.Text = string.Empty;
        }

        private void GetAns(object sender, RoutedEventArgs e)
        {
            Message message = new(this, MessageMode.Mode.ANS, config.DLoadKey);
            message.ShowDialog();
            GetKeyANS.Content = config.AnsKey;
        }

        private void GetDLoad(object sender, RoutedEventArgs e)
        {
            Message message = new(this, MessageMode.Mode.DLoad, config.AnsKey);
            message.ShowDialog();
            GetKeyDLoad.Content = config.DLoadKey;
        }

        public void UpdateConfig(Config _config)
        {
            config = _config;
        }

        private void Save(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.S) return;
            if (File.Exists(PathInput.Text)) config.CsvPath = PathInput.Text;
            if (Lenguages.SelectedItem != null) config.LenguajeType = ((Lenguajes)Lenguages.SelectedItem).LenguageName == lenSpanish ? LenguageType.Spanish : LenguageType.English;
            JsonConfig.SetConfig(config);
            Calculator.UpdateConfig();
            Close();
        }

        private void GetPathFunction(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog Ofd = new OpenFolderDialog();
            Ofd.DefaultDirectory = "C:\\";
            Ofd.ShowDialog();
            var types = new string[] { "id", "operations" };
            CSV.CreateCSV(Ofd.FolderName+"\\Calculadora.Data", 2, types);
            PathInput.Text = Ofd.FolderName + "\\Calculadora.Data";
        }

        private void SetLenguage()
        {
            var lenguage = XML.SetLenguaje(config);

            var settings =  lenguage.Settingsxaml;

            TitleTB.Text = settings[0].Text;
            GetKeyLabel .Content = settings[1].Text;
            GetKeyDLoadLabel.Content = settings[2].Text;
            LenguageLabel.Content = settings[3].Text;
            lenEnglish = settings[4].Text;
            lenSpanish = settings[5].Text;
            PathToSaveLabel.Content = settings[6].Text;
            PathInput.Text = settings[7].Text;
        }
    }

    public class Lenguajes
    {
        public string LenguageName { get; set; }
    }
}
