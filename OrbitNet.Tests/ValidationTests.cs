using OrbitNet.Core;
using OrbitNet.Web.Models;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Xunit;

namespace OrbitNet.Tests
{
    public class ValidationTests
    {
        // ============================================
        // Core RegexValidator Tests
        // ============================================

        [Theory]
        [InlineData("SAT-ECU-0001", true)]
        [InlineData("SAT-POL-9999", true)]
        [InlineData("SAT-ECU-12", false)] // Muy corto
        [InlineData("SAT-XYZ-1234", false)] // Tipo inválido
        [InlineData("ANT-GTM-4010", false)] // Es antena, no satelite
        public void RegexValidator_ValidarIdSatelite_FuncionaCorrectamente(string id, bool esperado)
        {
            Assert.Equal(esperado, RegexValidator.ValidarIdSatelite(id));
        }

        [Theory]
        [InlineData("ANT-GTM-4010", true)]
        [InlineData("ANT-ABC-9999", true)]
        [InlineData("ANT-GT-4010", false)] // Solo 2 letras
        [InlineData("SAT-ECU-0001", false)] // Es satélite
        [InlineData("ANT-GTM-401", false)] // Solo 3 numeros
        public void RegexValidator_ValidarIdAntena_FuncionaCorrectamente(string id, bool esperado)
        {
            Assert.Equal(esperado, RegexValidator.ValidarIdAntena(id));
        }

        [Theory]
        [InlineData("192.168.1.1", true)]
        [InlineData("10.0.0.50", true)]
        [InlineData("255.255.255.255", true)]
        [InlineData("256.0.0.1", false)] // 256 no es válido
        [InlineData("10.0.0", false)] // Incompleto
        [InlineData("10.0.0.a", false)] // Letras
        public void RegexValidator_ValidarIPv4_FuncionaCorrectamente(string ip, bool esperado)
        {
            Assert.Equal(esperado, RegexValidator.ValidarIPv4(ip));
        }

        [Theory]
        [InlineData("0xFF", true)]
        [InlineData("0x1A2B", true)]
        [InlineData("0Xff", true)]
        [InlineData("1A2B", false)] // Sin 0x
        [InlineData("0xGHI", false)] // Letras inválidas
        [InlineData("0x", false)] // Vacío después de 0x
        public void RegexValidator_ValidarCodigoHex_FuncionaCorrectamente(string hex, bool esperado)
        {
            Assert.Equal(esperado, RegexValidator.ValidarCodigoHex(hex));
        }

        // ============================================
        // API DTO Validation Tests (DataAnnotations)
        // ============================================

        private IList<ValidationResult> ValidateModel(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void MatrixNodeInsertRequest_ValidData_NoErrors()
        {
            var model = new MatrixNodeInsertRequest
            {
                Row = 10,
                Col = 20,
                Id = "ANT-GTM-1234",
                Nombre = "Estacion",
                Ip = "10.0.0.1"
            };

            var errors = ValidateModel(model);
            Assert.Empty(errors);
        }

        [Fact]
        public void MatrixNodeInsertRequest_InvalidIdAndIp_ReturnsErrors()
        {
            var model = new MatrixNodeInsertRequest
            {
                Row = 10,
                Col = 20,
                Id = "INVALID-ID",
                Nombre = "Estacion",
                Ip = "10.0.0.256"
            };

            var errors = ValidateModel(model);
            Assert.Equal(2, errors.Count); // Ambos deberían fallar
        }

        [Fact]
        public void RelayMessageRequest_ValidData_NoErrors()
        {
            var model = new RelayMessageRequest
            {
                CodigoHex = "0xFF",
                EmisorId = "SAT-ECU-0001",
                DestinoIp = "192.168.0.1",
                Prioridad = 3,
                Contenido = "Mensaje",
                SateliteDestinoId = "SAT-ECU-0002"
            };

            var errors = ValidateModel(model);
            Assert.Empty(errors);
        }

        [Fact]
        public void RelayMessageRequest_InvalidHexAndEmisor_ReturnsErrors()
        {
            var model = new RelayMessageRequest
            {
                CodigoHex = "FF", // Missing 0x
                EmisorId = "SATELLITE-1", // Invalid format
                DestinoIp = "192.168.0.1",
                Prioridad = 3,
                Contenido = "Mensaje",
                SateliteDestinoId = ""
            };

            var errors = ValidateModel(model);
            Assert.Equal(2, errors.Count);
        }
        [Fact]
        public void CargaMasiva_Falla_Si_Hay_Colision_En_Matriz()
        {
            // Arrange
            MotorSimulador motor = new MotorSimulador();
            string xmlData = @"
                <configuracion>
                  <satelites_ecuatoriales></satelites_ecuatoriales>
                  <satelites_polares></satelites_polares>
                  <antenas_terrestres>
                    <antena id='ANT-GTM-4010'>
                      <nombre>Estación Norte</nombre>
                      <coordenadas>15.5555,-90.5555</coordenadas>
                      <ip_nodo>10.0.0.1</ip_nodo>
                    </antena>
                    <antena id='ANT-GTM-4011'>
                      <nombre>Estación Sur (Mismas coords redondedadas)</nombre>
                      <coordenadas>16.4444,-91.4444</coordenadas>
                      <ip_nodo>10.0.0.2</ip_nodo>
                    </antena>
                  </antenas_terrestres>
                </configuracion>";

            // Act
            bool result = motor.EjecutarCargaMasiva(xmlData);

            // Assert
            Assert.False(result); // Debe fallar atomicamente
            Assert.Equal("MATRIX_COLLISION", motor.UltimoCodigoError);
            Assert.Contains("Colisión detectada", motor.UltimoDetalleError);
        }
    }
}
