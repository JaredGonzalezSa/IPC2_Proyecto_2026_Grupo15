using Xunit;
// Importamos clase core
using OrbitNet.Core; 

namespace OrbitNet.Tests
{
    public class RegexValidatorTests
    {
        // El atributo [Theory] y [InlineData] nos permiten probar muchos escenarios 
        // pasándole diferentes datos al mismo método sin tener que repetir código.
        [Theory]
        [InlineData("SAT-ECU-0012", true)]   // Caso de éxito del documento
        [InlineData("SAT-POL-1001", true)]   // Otro caso válido
        [InlineData("SAT-ECU-99", false)]    // Caso de error del documento (muy corto)
        [InlineData("SAT-XYZ-1234", false)]  // Caso de error (No es ECU ni POL)
        public void ValidarIdSatelite_DeberiaIdentificarFormatosCorrectos(string idPrueba, bool resultadoEsperado)
        {
            // Ejecutamos tu método con el dato de prueba
            bool resultadoReal = RegexValidator.ValidarIdSatelite(idPrueba);

            // Verificamos (Assert) que lo que respondió tu método sea igual a lo que esperábamos
            Assert.Equal(resultadoEsperado, resultadoReal);
        }

        // El atributo [Fact] se usa cuando solo vas a probar un escenario único y fijo.
        [Fact]
        public void ValidarIPv4_ConIpValida_DeberiaRetornarTrue()
        {
            string ipValida = "10.0.0.50"; // IP sacada del documento
            
            bool resultado = RegexValidator.ValidarIPv4(ipValida);
            
            // Verificamos que el resultado sea obligatoriamente True
            Assert.True(resultado); 
        }

        [Fact]
        public void ValidarIPv4_ConIpInvalida_DeberiaRetornarFalse()
        {
            string ipInvalida = "172.300.4.1"; // El segmento '300' hace que sea inválida
            
            bool resultado = RegexValidator.ValidarIPv4(ipInvalida);
            
            // Verificamos que el resultado sea obligatoriamente False
            Assert.False(resultado);
        }
    }
}