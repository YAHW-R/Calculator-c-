using Calculadora.Model;
using System;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Calculadora
{
    
    public partial class Message : Window
    {
        private Settings settings { get; set; }
        private MessageMode.Mode Mode { get; set; }
        private Key OtherKey;

        private string mode1 = "Please, press the key you want that be the ANS";
        private string mode2 = "Please, press the key you want that be the Delete and Load historial";

        public Message(Settings _settings, MessageMode.Mode mode, Key otherKey)
        {
            InitializeComponent();
            settings = _settings;
            Mode = mode;
            OtherKey = otherKey;
            SetLenguage();

            if (mode == MessageMode.Mode.ANS)
            {
                KeyTextBox.Text = mode1;
            }
            else
            {
                KeyTextBox.Text = mode2;
            }
        }

        private void KeyDownFunction(object sender, KeyEventArgs e)
        {
            switch (Mode)
            {
                case MessageMode.Mode.ANS:
                    settings.UpdateConfig(new Config()
                    {
                        CsvPath = JsonConfig.GetConfig().CsvPath,
                        AnsKey = e.Key,
                        DLoadKey = OtherKey,
                        LenguajeType = JsonConfig.GetConfig().LenguajeType
                    });
                    break;
                case MessageMode.Mode.DLoad:
                    settings.UpdateConfig(new Config()
                    {
                        CsvPath = JsonConfig.GetConfig().CsvPath,
                        AnsKey = OtherKey,
                        DLoadKey = e.Key,
                        LenguajeType = JsonConfig.GetConfig().LenguajeType
                    });
                    break;
            }
            Close();
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SetLenguage()
        {
            var lenguage = XML.SetLenguaje(settings.config);

            //messagexml

            var messagexml = lenguage.Messagexaml;
            KeyTextBox.Text = messagexml[0].Text;
            cancel.Content = messagexml[1].Text;

            //messagexmlcs

            var messagexmlcs = lenguage.Messagexamlcs;
            mode1 = messagexmlcs[0].Text;
            mode2 = messagexmlcs[1].Text;

        }
    }
}
