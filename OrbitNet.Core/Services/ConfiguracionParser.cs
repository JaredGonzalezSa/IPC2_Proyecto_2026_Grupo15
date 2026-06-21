using System;
using System.IO;
using System.Xml;
using OrbitNet.Core.Models;
using OrbitNet.Core.DataStructures;

namespace OrbitNet.Core.Services;

public class ConfiguracionParser
{
    public XmlNodeList?[] ExtraerNodos(string contenidoXml)
    {
        if (string.IsNullOrWhiteSpace(contenidoXml))
        {
            throw new ArgumentException("El contenido XML no puede estar vacío.");
        }

        XmlDocument doc = new XmlDocument();

        
        doc.XmlResolver = null;

        
        doc.LoadXml(contenidoXml);

        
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
