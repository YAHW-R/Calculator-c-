using Calculadora.Model;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;


namespace Calculadora
{
    public partial class Calculator : Window
    {
        //la lista de botones para los numeros menos el cero
        List<Button> buttons = new List<Button>();
        //declaracion del ANS
        private string? ANS;

        private char LastChar;

        private Lenguage Lenguage = new();

        public Config config;

        public Calculator()
        {
            InitializeComponent();
            //cargamos los botones
            LoadButtons();
            //enfocamos el input
            Input.Focus();
            //obtenemos las configuracion
            config = JsonConfig.GetConfig();
        }

        private void CalcClick(object sender, RoutedEventArgs e)
        {
            Calculate();
        }

        private void CalcKey(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Calculate();
            }
            else if (e.Key == config.DLoadKey)
            {
                if(Input.Text != string.Empty)
                {
                    Input.Clear();
                }
                else
                {
                    LoadHistorial();
                }
            }
            else if (e.Key == config.AnsKey)
            {
                LoadANS();
            }
        }

        private void LoadANS()
        {
            if (ANS == null) return;

            string inputText;

            if (Regex.IsMatch(Input.Text, "$(\\+\\-\\*\\/)") || Input.Text == string.Empty)
            {
                inputText = Input.Text + ANS.Replace(",", ".");
                Input.Text = inputText;
            }
            else
            {
                inputText = Input.Text + "*" + ANS.Replace(",", ".");
                Input.Text = inputText;
            }
            Input.Focus();
        }

        private void Calculate()
        {
            //comprobamos si el ultimo caracter es un numero
            if (!Regex.IsMatch(LastChar.ToString(), "\\d")) return;
            //obtenemos el input del textbox 
            string inputText = Input.Text;
            if (inputText == string.Empty) return;
            //le quitamos los espacios
            inputText.Trim();

            //hacemos la comprobacion de si tiene esta estructura 
            if (Regex.IsMatch(inputText, @"^[0-9|\-][0-9\+\-*/]+"))
            {
                if (Regex.IsMatch(inputText, @"[\+|\-|\*|/][\+|\*|/]")) return;
                //iniciamos un datatable
                var dt = new DataTable();

                //obtenemos los resultados de un objeto devuelto
                var result = dt.Compute(inputText, String.Empty);

                //lo convertimos a double al mismo tiempo que string
                string inputResult = Convert.ToDouble(result).ToString();

                Input.Text = inputResult.Replace(",", ".");

                ANS = Input.Text;

                SaveCSV(inputText);
            }
            else
            {
                //si no la tiene mandamos un mensajes a travez de un cuadro de error
                MessageBox.Show("Error la operacion no es valida.");
            }
        }

        void SaveCSV(string input)
        {
            //comporbamos si existe el archivo que esta en el path de arriba
            if (!File.Exists(config.CsvPath))
            {
                var types = new string[] { "id", "operations" };
                try
                {
                    CSV.CreateCSV(config.CsvPath, 2, types);
                }
                catch(Exception)
                {
                    return;
                }
            }
            string id = CSV.GetRow(config.CsvPath).First();
            int ID;
            try { ID = int.Parse(id); }
            catch (Exception) { ID = 0; }
            ID++;

            var line = new string[] { ID.ToString(), input };

            CSV.WriteRowCSV(config.CsvPath, line);
        }

        void LoadHistorial()
        {
            try
            {
                Input.Text = CSV.GetRow(config.CsvPath)[1];
                CSV.RemoveRowCsv(config.CsvPath);
                Input.Select(Input.Text.Length, 0);
            }
            catch (Exception)
            {
                var lenguage = XML.SetLenguaje(config);
                var calculadoraxmalcs = lenguage.Calculadoraxamlcs;

                MessageBox.Show(calculadoraxmalcs[0].Text, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        void LoadButtons()
        {
            CreateButtons();
            foreach (var button in buttons)
            {
                gridRoot.Children.Add(button);
            }
        }

        void CreateButtons()
        {
            for (int i = 0; i < 9; i++)
            {
                Button button = new();
                button.Name = "_" + i.ToString();
                button.Tag = i + 1;
                button.Content = (i + 1).ToString();
                button.Style = (Style)Application.Current.Resources["buttonN"];
                button.Click += new RoutedEventHandler(AddCharacter);
                buttons.Add(button);
            }
        }

        void AddCharacter(object sender, RoutedEventArgs e)
        {
            Button buttonSender = (Button)sender;
            string? character = buttonSender.Tag.ToString();

            Input.Text += character;
        }

        void RemoveNumber(object sender, RoutedEventArgs e)
        {
            string? inputUpdate = Input.Text;
            if (inputUpdate != string.Empty)
            {
                Input.Text = inputUpdate.Remove(inputUpdate.Length - 1, 1);
            }
            else
            {
                LoadHistorial();
            }
        }

        private void textChanged(object sender, TextChangedEventArgs e)
        {
            Input.Text = Regex.Replace(Input.Text, "[a-z]", string.Empty);
            Input.Text = Regex.Replace(Input.Text, "\\s", string.Empty);

            if (Input.Text == string.Empty) return;
            LastChar = Input.Text.Last();
            Input.Select(Input.Text.Length, 0);
        }

        private void OpenSetting(object sender, RoutedEventArgs e)
        {
            Settings settings = new Settings(this, config);
            settings.Show();
        }

        public void UpdateConfig()
        {
            config = JsonConfig.GetConfig();
        }
    }
}