using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Calculadora.Model
{
    public class Config
    {
        public string? CsvPath { get; set; }
        public Key AnsKey { get; set; }
        public Key DLoadKey { get; set; }
        public LenguageType LenguajeType { get; set; }
    }
}
