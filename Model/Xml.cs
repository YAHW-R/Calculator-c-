using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents.Serialization;

namespace Calculadora.Model
{
    public static class XML
    {
        public static bool Desarializer(ref Lenguage lenguage, string XmlPath)
        {
            try
            {
                using (var sr = new StreamReader(XmlPath))
                {
                    var xml = new System.Xml.Serialization.XmlSerializer(lenguage.GetType());
                    lenguage = (Lenguage)xml.Deserialize(sr);
                    sr.Close();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        public static bool Serializer(Lenguage lenguage, string DestinyPath)
        {
            try
            {
                using ( var sr = new StreamWriter(DestinyPath, false ,Encoding.GetEncoding("UTF-8")))
                {
                    var xml = new System.Xml.Serialization.XmlSerializer(lenguage.GetType());
                    xml.Serialize(sr, lenguage);
                    sr.Close();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        public static Lenguage SetLenguaje(Config config)
        {
            Lenguage lenguage = new();
            switch (config.LenguajeType)
            {
                case LenguageType.English:
                    XML.Desarializer(ref lenguage, "Lenguaje/English.lt.xml");
                    break;
                case LenguageType.Spanish:
                    XML.Desarializer(ref lenguage, "Lenguaje/Spanish.lt.xml");
                    break;
            }

            return lenguage;
        }
    }
}
