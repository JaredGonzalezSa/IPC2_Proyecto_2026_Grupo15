using System.Xml;

namespace OrbitNet.Core;

public class ConfiguracionParser
{
    public XmlNodeList?[] ExtraerNodos(string contenidoXml)
    {
        if (string.IsNullOrWhiteSpace(contenidoXml))
        {
            throw new ArgumentException("El contenido XML no puede estar vacío.");
        }

        XmlDocument doc = new XmlDocument();

        // Seguridad OWASP: desactiva resolución de entidades externas XXE.
        doc.XmlResolver = null;

        // Carga el XML completo en memoria.
        doc.LoadXml(contenidoXml);

        // Consultas XPath solicitadas en la Issue.
        XmlNodeList? satelitesEcuatoriales =
            doc.SelectNodes("//constelaciones_ecuatoriales/satelite");

        XmlNodeList? satelitesPolares =
            doc.SelectNodes("//orbitas_polares/polar/satelite");

        XmlNodeList? antenas =
            doc.SelectNodes("//antenas_terrestres/antena");

        return new XmlNodeList?[]
        {
            satelitesEcuatoriales,
            satelitesPolares,
            antenas
        };
    }
}