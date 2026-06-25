using OrbitNet.Core;

namespace OrbitNet.Tests;

public class UnitTest1
{
    [Fact]
    public void ArbolAVLSatelites_ObtenerSatelitesOrdenados_RetornaIdsEnOrdenAlfabetico()
    {
        ArbolAVLSatelites arbol = new ArbolAVLSatelites();

        arbol.Insertar(new Satelite { Id = "SAT-POL-1002", Nombre = "B" });
        arbol.Insertar(new Satelite { Id = "SAT-ECU-0001", Nombre = "A" });
        arbol.Insertar(new Satelite { Id = "SAT-POL-1001", Nombre = "C" });

        Satelite[] satelitesOrdenados = arbol.ObtenerSatelitesOrdenados();

        Assert.Equal(3, satelitesOrdenados.Length);
        Assert.Equal("SAT-ECU-0001", satelitesOrdenados[0].Id);
        Assert.Equal("SAT-POL-1001", satelitesOrdenados[1].Id);
        Assert.Equal("SAT-POL-1002", satelitesOrdenados[2].Id);
    }

    [Fact]
    public void MatrizDispersa_ObtenerTodosLosNodos_RetornaTodosLosNodosInsertados()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        matriz.Insertar(0, 1, "ANT-1", "Antena 1", "10.0.0.1");
        matriz.Insertar(0, 2, "ANT-2", "Antena 2", "10.0.0.2");
        matriz.Insertar(1, 1, "ANT-3", "Antena 3", "10.0.0.3");

        NodoMatriz[] nodos = matriz.ObtenerTodosLosNodos();

        Assert.Equal(3, nodos.Length);
        Assert.Equal(3, matriz.Count);
    }

    [Fact]
    public void ListaCabeceras_InsertarOrdenado_MantieneOrdenAscendenteSinDuplicados()
    {
        ListaCabeceras lista = new ListaCabeceras();

        lista.InsertarOrdenado(15);
        lista.InsertarOrdenado(-90);
        lista.InsertarOrdenado(10);
        Cabecera cabeceraDuplicada = lista.InsertarOrdenado(15);

        Assert.NotNull(lista.Primero);
        Assert.Equal(-90, lista.Primero.Index);
        Assert.NotNull(lista.Primero.Siguiente);
        Assert.Equal(10, lista.Primero.Siguiente.Index);
        Assert.NotNull(lista.Primero.Siguiente.Siguiente);
        Assert.Equal(15, lista.Primero.Siguiente.Siguiente.Index);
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
        Assert.Equal(0, matriz.Count);
        Assert.True(matriz.IsEmpty);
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

        matriz.Insertar(10, 20, "A", "Nodo A", "10.0.0.1");
        matriz.Insertar(10, -5, "B", "Nodo B", "10.0.0.2");
        matriz.Insertar(15, 20, "C", "Nodo C", "10.0.0.3");

        Cabecera fila10 = matriz.Filas.InsertarOrdenado(10);
        NodoMatriz? primerNodoFila = fila10.AccesoInterno;

        Assert.NotNull(primerNodoFila);
        Assert.Equal("B", primerNodoFila.Id);
        Assert.NotNull(primerNodoFila.Derecha);
        Assert.Equal("A", primerNodoFila.Derecha.Id);

        Cabecera columna20 = matriz.Columnas.InsertarOrdenado(20);
        NodoMatriz? primerNodoColumna = columna20.AccesoInterno;

        Assert.NotNull(primerNodoColumna);
        Assert.Equal("A", primerNodoColumna.Id);
        Assert.NotNull(primerNodoColumna.Abajo);
        Assert.Equal("C", primerNodoColumna.Abajo.Id);
    }

    [Fact]
    public void MatrizDispersa_Search_EncuentraNodoPorCoordenadas()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        matriz.Insertar(5, 10, "SAT-1", "Satélite 1", "192.168.0.1");
        matriz.Insertar(5, 20, "SAT-2", "Satélite 2", "192.168.0.2");

        NodoMatriz? encontrado = matriz.Search(5, 10);
        NodoMatriz? noEncontrado = matriz.Search(99, 99);

        Assert.NotNull(encontrado);
        Assert.Equal("SAT-1", encontrado.Id);
        Assert.Null(noEncontrado);
    }

    [Fact]
    public void MatrizDispersa_Delete_EliminaYReconectaPunteros()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        matriz.Insertar(0, 1, "A", "Nodo A", "10.0.0.1");
        matriz.Insertar(0, 2, "B", "Nodo B", "10.0.0.2");
        matriz.Insertar(0, 3, "C", "Nodo C", "10.0.0.3");

        Assert.Equal(3, matriz.Count);

        // Eliminar el nodo del medio
        matriz.Delete(0, 2);

        Assert.Equal(2, matriz.Count);
        Assert.Null(matriz.Search(0, 2));

        // Verificar que A y C siguen conectados
        NodoMatriz? nodoA = matriz.Search(0, 1);
        Assert.NotNull(nodoA);
        Assert.NotNull(nodoA.Derecha);
        Assert.Equal("C", nodoA.Derecha.Id);
    }

    [Fact]
    public void MatrizDispersa_Clear_LimpiaCompletamente()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        matriz.Insertar(0, 1, "A", "Nodo A", "10.0.0.1");
        matriz.Insertar(1, 2, "B", "Nodo B", "10.0.0.2");

        Assert.Equal(2, matriz.Count);

        matriz.Clear();

        Assert.Equal(0, matriz.Count);
        Assert.True(matriz.IsEmpty);
        Assert.Null(matriz.Filas.Primero);
        Assert.Null(matriz.Columnas.Primero);
    }
}
