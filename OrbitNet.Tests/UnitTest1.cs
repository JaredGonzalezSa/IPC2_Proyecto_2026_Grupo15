using OrbitNet.Core;

namespace OrbitNet.Tests;

public class UnitTest1
{
    [Fact]
    public void ListaCabeceras_InsertarOrdenado_MantieneOrdenAscendenteSinDuplicados()
    {
        ListaCabeceras lista = new ListaCabeceras();

        lista.InsertarOrdenado(14.5);
        lista.InsertarOrdenado(-90.1);
        lista.InsertarOrdenado(10.0);
        Cabecera cabeceraDuplicada = lista.InsertarOrdenado(14.5);

        Assert.NotNull(lista.Primero);
        Assert.Equal(-90.1, lista.Primero.Valor);
        Assert.NotNull(lista.Primero.Siguiente);
        Assert.Equal(10.0, lista.Primero.Siguiente.Valor);
        Assert.NotNull(lista.Primero.Siguiente.Siguiente);
        Assert.Equal(14.5, lista.Primero.Siguiente.Siguiente.Valor);
        Assert.Null(lista.Primero.Siguiente.Siguiente.Siguiente);
        Assert.Same(cabeceraDuplicada, lista.Primero.Siguiente.Siguiente);
    }

    [Fact]
    public void MatrizDispersa_AlInstanciarse_CreaListasDeFilasYColumnas()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        Assert.NotNull(matriz.Filas);
        Assert.NotNull(matriz.Columnas);
        Assert.Null(matriz.Filas.Primero);
        Assert.Null(matriz.Columnas.Primero);
    }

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
    [Fact]
    public void MatrizDispersa_InsertarTresNodos_ConectaHorizontalYVertical()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        matriz.Insertar("A", 10, 20);
        matriz.Insertar("B", 10, -5);
        matriz.Insertar("C", 15, 20);

        Cabecera fila10 = matriz.Filas.InsertarOrdenado(10);
        NodoMatriz? primerNodoFila = fila10.AccesoInterno;

        Assert.NotNull(primerNodoFila);
        Assert.Equal("B", primerNodoFila.IdElemento);
        Assert.NotNull(primerNodoFila.Derecha);
        Assert.Equal("A", primerNodoFila.Derecha.IdElemento);

        Cabecera columna20 = matriz.Columnas.InsertarOrdenado(20);
        NodoMatriz? primerNodoColumna = columna20.AccesoInterno;

        Assert.NotNull(primerNodoColumna);
        Assert.Equal("A", primerNodoColumna.IdElemento);
        Assert.NotNull(primerNodoColumna.Abajo);
        Assert.Equal("C", primerNodoColumna.Abajo.IdElemento);
    }
}
