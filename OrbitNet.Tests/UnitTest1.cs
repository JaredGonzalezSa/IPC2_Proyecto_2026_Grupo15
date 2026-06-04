using OrbitNet.Core;

namespace OrbitNet.Tests;

public class UnitTest1
{
    [Fact]
    public void EjecutarCargaMasiva_ConXmlValido_RetornaTrue()
    {
        string xmlValido = """
        <?xml version="1.0" encoding="utf-8"?>
        <orbitnet>
            <constelaciones_ecuatoriales>
                <satelite id="SAT-ECU-0001">
                    <nombre>Starlink-Norte-A</nombre>
                    <enlace_ip>127.0.0.1</enlace_ip>
                </satelite>
            </constelaciones_ecuatoriales>

            <orbitas_polares>
                <polar id="POLAR-NORTE-S">
                    <satelite id="SAT-POL-1001">
                        <nombre>Polar-Norte-1</nombre>
                        <frecuencia>450.15</frecuencia>
                    </satelite>
                </polar>
            </orbitas_polares>

            <antenas_terrestres>
                <antena id="ANT-GTM-401">
                    <nombre>Estación Central USAC</nombre>
                    <coordenadas>14.5891,-90.5514</coordenadas>
                    <ip_nodo>10.0.0.50</ip_nodo>
                </antena>
            </antenas_terrestres>
        </orbitnet>
        """;

        MotorSimulador motor = new MotorSimulador();

        bool resultado = motor.EjecutarCargaMasiva(xmlValido);

        Assert.True(resultado);
    }

    [Fact]
    public void EjecutarCargaMasiva_ConIdSateliteInvalido_RetornaFalse()
    {
        string xmlInvalido = """
        <?xml version="1.0" encoding="utf-8"?>
        <orbitnet>
            <constelaciones_ecuatoriales>
                <satelite id="SAT-ECU-99">
                    <nombre>Satélite Defectuoso</nombre>
                    <enlace_ip>127.0.0.1</enlace_ip>
                </satelite>
            </constelaciones_ecuatoriales>

            <orbitas_polares>
                <polar id="POLAR-NORTE-S">
                    <satelite id="SAT-POL-1001">
                        <nombre>Polar-Norte-1</nombre>
                        <frecuencia>450.15</frecuencia>
                    </satelite>
                </polar>
            </orbitas_polares>

            <antenas_terrestres>
                <antena id="ANT-GTM-401">
                    <nombre>Estación Central USAC</nombre>
                    <coordenadas>14.5891,-90.5514</coordenadas>
                    <ip_nodo>10.0.0.50</ip_nodo>
                </antena>
            </antenas_terrestres>
        </orbitnet>
        """;

        MotorSimulador motor = new MotorSimulador();

        bool resultado = motor.EjecutarCargaMasiva(xmlInvalido);

        Assert.False(resultado);
    }

    [Fact]
    public void EjecutarCargaMasiva_ConIpInvalida_RetornaFalse()
    {
        string xmlInvalido = """
        <?xml version="1.0" encoding="utf-8"?>
        <orbitnet>
            <constelaciones_ecuatoriales>
                <satelite id="SAT-ECU-0001">
                    <nombre>Satélite Defectuoso IP</nombre>
                    <enlace_ip>172.300.4.1</enlace_ip>
                </satelite>
            </constelaciones_ecuatoriales>

            <orbitas_polares>
                <polar id="POLAR-NORTE-S">
                    <satelite id="SAT-POL-1001">
                        <nombre>Polar-Norte-1</nombre>
                        <frecuencia>450.15</frecuencia>
                    </satelite>
                </polar>
            </orbitas_polares>

            <antenas_terrestres>
                <antena id="ANT-GTM-401">
                    <nombre>Estación Central USAC</nombre>
                    <coordenadas>14.5891,-90.5514</coordenadas>
                    <ip_nodo>10.0.0.50</ip_nodo>
                </antena>
            </antenas_terrestres>
        </orbitnet>
        """;

        MotorSimulador motor = new MotorSimulador();

        bool resultado = motor.EjecutarCargaMasiva(xmlInvalido);

        Assert.False(resultado);
    }

    [Fact]
    public void EjecutarCargaMasiva_ConCoordenadasInvalidas_RetornaFalse()
    {
        string xmlInvalido = """
        <?xml version="1.0" encoding="utf-8"?>
        <orbitnet>
            <constelaciones_ecuatoriales>
                <satelite id="SAT-ECU-0001">
                    <nombre>Starlink-Norte-A</nombre>
                    <enlace_ip>127.0.0.1</enlace_ip>
                </satelite>
            </constelaciones_ecuatoriales>

            <orbitas_polares>
                <polar id="POLAR-NORTE-S">
                    <satelite id="SAT-POL-1001">
                        <nombre>Polar-Norte-1</nombre>
                        <frecuencia>450.15</frecuencia>
                    </satelite>
                </polar>
            </orbitas_polares>

            <antenas_terrestres>
                <antena id="ANT-GTM-401">
                    <nombre>Antena Falla Coordenadas</nombre>
                    <coordenadas>14.5891,-90.XYZ55</coordenadas>
                    <ip_nodo>10.0.0.50</ip_nodo>
                </antena>
            </antenas_terrestres>
        </orbitnet>
        """;

        MotorSimulador motor = new MotorSimulador();

        bool resultado = motor.EjecutarCargaMasiva(xmlInvalido);

        Assert.False(resultado);
    }
}
