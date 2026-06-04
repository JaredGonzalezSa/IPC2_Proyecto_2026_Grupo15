using System;
using System.Xml;

namespace OrbitNet.Core
{
    public class MotorSimulador
    {
        //Instanciacion de objetos
        public Satelite[] SatelitesEcuatorialesCargados { get; private set; }
        public Satelite[] SatelitesPolaresCargados { get; private set; }
        public Antena[] AntenasCargadas { get; private set; }

        public MotorSimulador()
        {
            SatelitesEcuatorialesCargados = new Satelite[0];
            SatelitesPolaresCargados = new Satelite[0];
            AntenasCargadas = new Antena[0];
        }

        //Metodo principal de orquestacion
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

            // Validación atómica
            if (!ValidarSatelitesEcuatoriales(satelitesEcuatoriales) || 
                !ValidarSatelitesPolares(satelitesPolares) || 
                !ValidarAntenas(antenas))
            {
                return false;
            }

            // Instanciación
            SatelitesEcuatorialesCargados = InstanciarSatelites(satelitesEcuatoriales);
            SatelitesPolaresCargados = InstanciarSatelites(satelitesPolares);
            AntenasCargadas = InstanciarAntenas(antenas);

            return true;
        }

        //Metodos de instanciacion
        private Satelite[] InstanciarSatelites(XmlNodeList? nodos)
        {
            if (nodos == null) return new Satelite[0];

            Satelite[] arreglo = new Satelite[nodos.Count];

            for (int i = 0; i < nodos.Count; i++)
            {
                XmlNode? nodo = nodos[i];
                
                // Evitamos el warning de posible referencia nula
                if (nodo == null) continue;

                Satelite nuevoSatelite = new Satelite();

                nuevoSatelite.Id = nodo.Attributes?["id"]?.Value ?? "";
                nuevoSatelite.Nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";

                XmlNode? ipNodo = nodo.SelectSingleNode("enlace_ip");
                if (ipNodo != null) nuevoSatelite.Ip = ipNodo.InnerText;

                XmlNode? frecNodo = nodo.SelectSingleNode("frecuencia");
                if (frecNodo != null) nuevoSatelite.Frecuencia = double.Parse(frecNodo.InnerText);

                arreglo[i] = nuevoSatelite;
            }

            return arreglo;
        }

        private Antena[] InstanciarAntenas(XmlNodeList? nodos)
        {
            if (nodos == null) return new Antena[0];

            Antena[] arreglo = new Antena[nodos.Count];

            for (int i = 0; i < nodos.Count; i++)
            {
                XmlNode? nodo = nodos[i];
                
                // Evitamos el warning
                if (nodo == null) continue;

                Antena nuevaAntena = new Antena();

                nuevaAntena.Id = nodo.Attributes?["id"]?.Value ?? "";
                nuevaAntena.Nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                nuevaAntena.Coordenadas = nodo.SelectSingleNode("coordenadas")?.InnerText ?? "";
                nuevaAntena.IpNodo = nodo.SelectSingleNode("ip_nodo")?.InnerText ?? "";

                arreglo[i] = nuevaAntena;
            }

            return arreglo;
        }

        //Metodos de validacion
        private bool ValidarSatelitesEcuatoriales(XmlNodeList? nodos)
        {
            if (nodos == null) return false;

            // Agregamos XmlNode? para evitar el warning en la iteración
            foreach (XmlNode? nodo in nodos)
            {
                if (nodo == null) continue;

                string id = nodo.Attributes?["id"]?.Value ?? "";
                string nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                string ip = nodo.SelectSingleNode("enlace_ip")?.InnerText ?? "";

                if (!RegexValidator.ValidarIdSatelite(id)) return false;
                if (string.IsNullOrWhiteSpace(nombre)) return false;
                if (!RegexValidator.ValidarIPv4(ip)) return false;
            }

            return true;
        }

        private bool ValidarSatelitesPolares(XmlNodeList? nodos)
        {
            if (nodos == null) return false;

            foreach (XmlNode? nodo in nodos)
            {
                if (nodo == null) continue;

                string id = nodo.Attributes?["id"]?.Value ?? "";
                string nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                string frecuenciaTexto = nodo.SelectSingleNode("frecuencia")?.InnerText ?? "";

                if (!RegexValidator.ValidarIdSatelite(id)) return false;
                if (string.IsNullOrWhiteSpace(nombre)) return false;

                double frecuencia;
                if (!double.TryParse(frecuenciaTexto, out frecuencia)) return false;
            }

            return true;
        }

        private bool ValidarAntenas(XmlNodeList? nodos)
        {
            if (nodos == null) return false;

            foreach (XmlNode? nodo in nodos)
            {
                if (nodo == null) continue;

                string id = nodo.Attributes?["id"]?.Value ?? "";
                string nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                string coordenadas = nodo.SelectSingleNode("coordenadas")?.InnerText ?? "";
                string ipNodo = nodo.SelectSingleNode("ip_nodo")?.InnerText ?? "";

                if (string.IsNullOrWhiteSpace(id)) return false;
                if (string.IsNullOrWhiteSpace(nombre)) return false;
                if (!RegexValidator.ValidarCoordenadas(coordenadas)) return false;
                if (!RegexValidator.ValidarIPv4(ipNodo)) return false;
            }

            return true;
        }
    }
}