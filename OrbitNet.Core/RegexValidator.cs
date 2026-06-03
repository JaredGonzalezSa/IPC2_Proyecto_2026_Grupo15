//Librería d expresiones regulares ¿
using System.Text.RegularExpressions;

namespace OrbitNet.Core
{  
    //clase que valida los formatos de los datos
    public static class RegexValidator
    {
        //Validar el id de un satelite
        public static bool ValidarIdSatelite(string id)
        {
            //Si viente vacío se rechaza
            if (string.IsNullOrEmpty(id)) return false;

            //expresion regular: patrón que debe cumplirse
            string patron = @"^SAT-(ECU|POL)-\d{4}$";
            
            return Regex.IsMatch(id, patron); //devuelve verdadero si el id cumple el patrón
        }


        public static bool ValidarIPv4(string ip)
        {
            if (string.IsNullOrEmpty(ip)) return false;

            //expresion regular para validar ip
            string patron = @"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";
            
            return Regex.IsMatch(ip, patron);//devuelve verdadero si la ip cumple el patrón
        }



        public static bool ValidarCoordenadas(string coordenadas)
        {
            if (string.IsNullOrEmpty(coordenadas)) return false;

            //Expresión regular para validar cordenadas
            string patron = @"^-?\d{1,2}\.\d{4,6},-?\d{1,3}\.\d{4,6}$";
            
            return Regex.IsMatch(coordenadas, patron);
        }

    }
}