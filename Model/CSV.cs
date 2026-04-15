using System.IO;
using System.Windows;

namespace Calculadora.Model
{
    public class CSV
    {
        //funcion estatica que devuelve el csv organizada en columnas
        public static List<List<string>> ReadCSVC(string path)
        {
            if (!File.Exists(path))
            {
                try
                {
                    CreateCSV(path, 2, new string[] { "id", "operations" });
                }
                catch (Exception)
                {
                    throw new Exception();
                }

            }



            //creamos una lista qeu contiene listas de strings algo asi [[a,b,c],[c,d,g]]
            var csv = new List<List<string>>();
            //llemos el path que nos manda y guardamos las lineas como elementos de una lista
            var Rows = File.ReadAllLines(path).ToList();

            var list = new List<string>();
            //hacemos un for con la cantidad de elementos que contiene el csv en la primera row (en este caso 2)
            for (int i = 0; i < Rows[0].Split(",").Length; i++)
            {
                //hacemos un foreach en donde cada filase va a ir agregando a la lista con
                //el elemento en el que vaya el for
                Rows.ForEach(row => { list.Add(row.Split(",")[i]); });
                csv.Add(list);
                //limpiamos la lista
                list.Clear();
            }

            return csv;
        }

        //la misma funcion colo que esta la devuelve en filas
        private static List<List<string>> ReadCSVR(string path)
        {
            if (!File.Exists(path))
            {
                try
                {
                    CreateCSV(path, 2, new string[] { "id", "operations" });
                }
                catch (Exception)
                {
                    throw new Exception();
                }

            }


            var csv = new List<List<string>>();
            var Rows = File.ReadAllLines(path).ToList();


            for (int i = 0; i < Rows.Count; i++)
            {
                var list = Rows[i].Split(",").ToList();
                csv.Add(list);
            }
            return csv;
        }

        //crea un CSV
        public static void CreateCSV(string path, int columnsLength, string[] columnTypes)
        {
            if (path == null) throw new ArgumentNullException("the path can`t to be null");
            if (columnsLength != columnTypes.Length)
            {
                throw new ArgumentException();
            }
            string line1 = string.Empty;
            foreach (var type in columnTypes)
            {
                line1 += type + ",";
            }
            line1 = line1.Remove(line1.Length - 1);
            if (File.Exists(path)) File.Delete(path);
            try
            {
                File.WriteAllText(path, line1);
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }

        public static void WriteRowCSV(string path, string[] data)
        {
            if (!File.Exists(path))
            {
                try
                {
                    CreateCSV(path, 2, new string[] { "id", "operations" });
                }
                catch (Exception)
                {
                    throw new Exception();
                }

            }

            var csv = ReadCSVR(path);
            if (csv.First().Count != data.Length) throw new ArgumentException();

            csv.Add(data.ToList());

            var lines = new List<string>();
            for (int i = 0; i < csv.Count; i++)
            {
                var line = string.Empty;
                csv[i].ForEach(col => { line += col + ","; });
                line = line.Remove(line.Length - 1);
                lines.Add(line);
            }
            File.WriteAllLines(path, lines);
        }

        public static void RemoveRowCsv(string path, int row = 0)
        {
            if (!File.Exists(path))
            {
                try
                {
                    CreateCSV(path, 2, new string[] { "id", "operations" });
                }
                catch (Exception)
                {
                    throw new Exception();
                }

            }

            var csv = File.ReadAllLines(path).ToList();
            if (row > csv.Count || row < 0) throw new ArgumentException();
            if (csv.Count <= 1) return;

            if (row == 0)
            {
                csv.RemoveAt(csv.Count - 1);
            }
            else
            {
                csv.RemoveAt(row);
            }

            File.WriteAllLines(path, csv);
        }

        public static List<string> GetRow(string path, int row)
        {
            if (!File.Exists(path))
            {
                try
                {
                    CreateCSV(path, 2, new string[] { "id", "operations" });
                }
                catch (Exception)
                {
                    throw new Exception();
                }

            } 

            var csv = ReadCSVR(path);
            if (row > csv.Count || row <= 0) throw new ArgumentException();
            if (csv.Count <= 0) throw new Exception();
            return csv[row];
        }

        public static List<string> GetRow(string path)
        {
            if (!File.Exists(path))
            {
                try
                {
                    CreateCSV(path, 2, new string[] { "id", "operations" });
                }
                catch (Exception)
                {
                    throw new Exception();
                }

            }

            var csv = ReadCSVR(path);
            if (csv.Count <= 0) throw new Exception();
            if (csv.Count <= 1) return new List<string>([string.Empty, string.Empty]);
            return csv.Last();
        }
    }
}
