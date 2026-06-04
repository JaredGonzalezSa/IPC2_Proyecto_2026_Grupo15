using System;
using System.Xml;

namespace OrbitNet.Core
{
    public class MotorSimulador
    {
        public bool EjecutarCargaMasiva(string xmlData)
        {
            if (string.IsNullOrWhiteSpace(xmlData))
            {
                return false;
            }

            ConfiguracionParser parser = new ConfiguracionParser();
            XmlNodeList?[] listasNodos = parser.ExtraerNodos(xmlData);

            if (listasNodos.Length < 3)
            {
                return false;
            }

            XmlNodeList? satelitesEcuatoriales = listasNodos[0];
            XmlNodeList? satelitesPolares = listasNodos[1];
            XmlNodeList? antenas = listasNodos[2];

            bool satelitesEcuatorialesValidos = ValidarSatelitesEcuatoriales(satelitesEcuatoriales);
            bool satelitesPolaresValidos = ValidarSatelitesPolares(satelitesPolares);
            bool antenasValidas = ValidarAntenas(antenas);

            if (satelitesEcuatorialesValidos == false)
            {
                return false;
            }

            if (satelitesPolaresValidos == false)
            {
                return false;
            }

            if (antenasValidas == false)
            {
                return false;
            }

            return true;
        }

        private bool ValidarSatelitesEcuatoriales(XmlNodeList? nodos)
        {
            if (nodos == null)
            {
                return false;
            }

            foreach (XmlNode nodo in nodos)
            {
                string id = nodo.Attributes?["id"]?.Value ?? "";
                string nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                string ip = nodo.SelectSingleNode("enlace_ip")?.InnerText ?? "";

                if (!RegexValidator.ValidarIdSatelite(id))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    return false;
                }

                if (!RegexValidator.ValidarIPv4(ip))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ValidarSatelitesPolares(XmlNodeList? nodos)
        {
            if (nodos == null)
            {
                return false;
            }

            foreach (XmlNode nodo in nodos)
            {
                string id = nodo.Attributes?["id"]?.Value ?? "";
                string nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                string frecuenciaTexto = nodo.SelectSingleNode("frecuencia")?.InnerText ?? "";

                if (!RegexValidator.ValidarIdSatelite(id))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    return false;
                }

                double frecuencia;

                if (!double.TryParse(frecuenciaTexto, out frecuencia))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ValidarAntenas(XmlNodeList? nodos)
        {
            if (nodos == null)
            {
                return false;
            }

            foreach (XmlNode nodo in nodos)
            {
                string id = nodo.Attributes?["id"]?.Value ?? "";
                string nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                string coordenadas = nodo.SelectSingleNode("coordenadas")?.InnerText ?? "";
                string ipNodo = nodo.SelectSingleNode("ip_nodo")?.InnerText ?? "";

                if (string.IsNullOrWhiteSpace(id))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    return false;
                }

                if (!RegexValidator.ValidarCoordenadas(coordenadas))
                {
                    return false;
                }

                if (!RegexValidator.ValidarIPv4(ipNodo))
                {
                    return false;
                }
            }

            return true;
        }
    }
}