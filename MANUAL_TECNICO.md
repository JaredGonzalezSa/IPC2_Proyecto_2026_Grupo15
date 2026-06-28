### Manual Técnico - OrbitNet 
# 1. `ArbolAVLSatelites.cs`

## Descripción

La clase `ArbolAVLSatelites` implementa un árbol AVL para almacenar satélites ordenados por su ID. Permite insertar, eliminar, obtener los satélites en orden y generar código DOT para visualizar el árbol con Graphviz.

## Código

```csharp
using System;
using System.Text;

namespace OrbitNet.Core;

public class ArbolAVLSatelites
{
    // Puntero inicial del árbol
    public NodoAVL? Raiz { get; private set; }

    public ArbolAVLSatelites()
    {
        Raiz = null;
    }

    // Método público de exposición
    public void Insertar(Satelite nuevoSatelite)
    {
        // Iniciamos la navegación recursiva partiendo desde la raíz
        Raiz = InsertarRecursivo(Raiz, nuevoSatelite);
    }

    public Satelite[] ObtenerSatelitesOrdenados()
    {
        int cantidad = ContarNodos(Raiz);
        Satelite[] satelites = new Satelite[cantidad];
        int indice = 0;

        LlenarInOrden(Raiz, satelites, ref indice);

        return satelites;
    }

    private int ObtenerAltura(NodoAVL? nodo)
    {
        if (nodo == null)
        {
            return 0;
        }

        return nodo.Altura;
    }

    private int ObtenerFactorEquilibrio(NodoAVL? nodo)
    {
        if (nodo == null)
        {
            return 0;
        }

        return ObtenerAltura(nodo.Derecho) - ObtenerAltura(nodo.Izquierdo);
    }

    private void ActualizarDatosBalanceo(NodoAVL nodo)
    {
        nodo.Altura = 1 + Math.Max(ObtenerAltura(nodo.Izquierdo), ObtenerAltura(nodo.Derecho));
        nodo.FactorEquilibrio = ObtenerFactorEquilibrio(nodo);
    }

    private NodoAVL RotacionDerecha(NodoAVL nodoDesbalanceado)
    {
        NodoAVL nuevaRaiz = nodoDesbalanceado.Izquierdo!;
        NodoAVL? subArbolTemporal = nuevaRaiz.Derecho;

        nuevaRaiz.Derecho = nodoDesbalanceado;
        nodoDesbalanceado.Izquierdo = subArbolTemporal;

        ActualizarDatosBalanceo(nodoDesbalanceado);
        ActualizarDatosBalanceo(nuevaRaiz);

        return nuevaRaiz;
    }

    private NodoAVL RotacionIzquierda(NodoAVL nodoDesbalanceado)
    {
        NodoAVL nuevaRaiz = nodoDesbalanceado.Derecho!;
        NodoAVL? subArbolTemporal = nuevaRaiz.Izquierdo;

        nuevaRaiz.Izquierdo = nodoDesbalanceado;
        nodoDesbalanceado.Derecho = subArbolTemporal;

        ActualizarDatosBalanceo(nodoDesbalanceado);
        ActualizarDatosBalanceo(nuevaRaiz);

        return nuevaRaiz;
    }

    private NodoAVL InsertarRecursivo(NodoAVL? nodoActual, Satelite nuevoSatelite)
    {
        if (nodoActual == null)
        {
            return new NodoAVL(nuevoSatelite);
        }

        int comparacion = string.Compare(
            nuevoSatelite.Id,
            nodoActual.Datos.Id,
            StringComparison.OrdinalIgnoreCase
        );

        if (comparacion < 0)
        {
            nodoActual.Izquierdo = InsertarRecursivo(nodoActual.Izquierdo, nuevoSatelite);
        }
        else if (comparacion > 0)
        {
            nodoActual.Derecho = InsertarRecursivo(nodoActual.Derecho, nuevoSatelite);
        }
        else
        {
            return nodoActual;
        }

        ActualizarDatosBalanceo(nodoActual);

        if (nodoActual.FactorEquilibrio > 1 &&
            string.Compare(nuevoSatelite.Id, nodoActual.Derecho!.Datos.Id, StringComparison.OrdinalIgnoreCase) > 0)
        {
            return RotacionIzquierda(nodoActual);
        }

        if (nodoActual.FactorEquilibrio < -1 &&
            string.Compare(nuevoSatelite.Id, nodoActual.Izquierdo!.Datos.Id, StringComparison.OrdinalIgnoreCase) > 0)
        {
            nodoActual.Izquierdo = RotacionIzquierda(nodoActual.Izquierdo!);
            return RotacionDerecha(nodoActual);
        }

        if (nodoActual.FactorEquilibrio > 1 &&
            string.Compare(nuevoSatelite.Id, nodoActual.Derecho!.Datos.Id, StringComparison.OrdinalIgnoreCase) < 0)
        {
            nodoActual.Derecho = RotacionDerecha(nodoActual.Derecho!);
            return RotacionIzquierda(nodoActual);
        }

        return nodoActual;
    }

    private int ContarNodos(NodoAVL? nodoActual)
    {
        if (nodoActual == null)
        {
            return 0;
        }

        return 1 + ContarNodos(nodoActual.Izquierdo) + ContarNodos(nodoActual.Derecho);
    }

    private void LlenarInOrden(NodoAVL? nodoActual, Satelite[] satelites, ref int indice)
    {
        if (nodoActual == null)
        {
            return;
        }

        LlenarInOrden(nodoActual.Izquierdo, satelites, ref indice);
        satelites[indice] = nodoActual.Datos;
        indice++;
        LlenarInOrden(nodoActual.Derecho, satelites, ref indice);
    }

    public bool Eliminar(string idSatelite)
    {
        bool eliminado = false;
        Raiz = EliminarRecursivo(Raiz, idSatelite, ref eliminado);
        return eliminado;
    }

    private NodoAVL? EliminarRecursivo(NodoAVL? nodo, string id, ref bool eliminado)
    {
        if (nodo == null)
        {
            return null;
        }

        int comparacion = string.Compare(
            id,
            nodo.Datos.Id,
            StringComparison.OrdinalIgnoreCase
        );

        if (comparacion < 0)
        {
            nodo.Izquierdo = EliminarRecursivo(nodo.Izquierdo, id, ref eliminado);
        }
        else if (comparacion > 0)
        {
            nodo.Derecho = EliminarRecursivo(nodo.Derecho, id, ref eliminado);
        }
        else
        {
            eliminado = true;

            if (nodo.Izquierdo == null && nodo.Derecho == null)
            {
                return null;
            }

            if (nodo.Izquierdo == null)
            {
                return nodo.Derecho;
            }

            if (nodo.Derecho == null)
            {
                return nodo.Izquierdo;
            }

            NodoAVL sucesor = BuscarMinimo(nodo.Derecho);
            nodo.Datos = sucesor.Datos;

            bool eliminadoSucesor = false;
            nodo.Derecho = EliminarRecursivo(
                nodo.Derecho,
                sucesor.Datos.Id,
                ref eliminadoSucesor
            );
        }

        ActualizarDatosBalanceo(nodo);

        if (nodo.FactorEquilibrio < -1)
        {
            if (ObtenerFactorEquilibrio(nodo.Izquierdo) <= 0)
            {
                return RotacionDerecha(nodo);
            }

            nodo.Izquierdo = RotacionIzquierda(nodo.Izquierdo!);
            return RotacionDerecha(nodo);
        }

        if (nodo.FactorEquilibrio > 1)
        {
            if (ObtenerFactorEquilibrio(nodo.Derecho) >= 0)
            {
                return RotacionIzquierda(nodo);
            }

            nodo.Derecho = RotacionDerecha(nodo.Derecho!);
            return RotacionIzquierda(nodo);
        }

        return nodo;
    }

    private NodoAVL BuscarMinimo(NodoAVL nodo)
    {
        NodoAVL actual = nodo;

        while (actual.Izquierdo != null)
        {
            actual = actual.Izquierdo;
        }

        return actual;
    }

    public string GenerarCodigoDot_MapaBuffers()
    {
        if (Raiz == null)
            return "digraph G { empty [label=\"Árbol Vacío\"]; }";

        StringBuilder dot = new StringBuilder();
        dot.AppendLine("digraph G {");
        dot.AppendLine("    node [fontname=\"Courier New\", shape=record, style=filled, fillcolor=\"#D5F5E3\"];");

        GenerarNodosDot(Raiz, dot);
        GenerarConexionesDot(Raiz, dot);

        dot.AppendLine("}");
        return dot.ToString();
    }

    private void GenerarNodosDot(NodoAVL? nodo, StringBuilder dot)
    {
        if (nodo == null) return;

        string safeId = nodo.Datos.Id.Replace("-", "_").Replace(".", "_");
        int mensajesEncolados = nodo.Datos.Buffer != null ? nodo.Datos.Buffer.Count : 0;

        dot.AppendLine($"    node_{safeId} [label=<");
        dot.AppendLine($"        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#D5F5E3\">");
        dot.AppendLine($"            <TR><TD COLSPAN=\"2\"><B>ID: {nodo.Datos.Id}</B></TD></TR>");
        dot.AppendLine($"            <TR><TD>IP</TD><TD>{nodo.Datos.Ip}</TD></TR>");
        dot.AppendLine($"            <TR><TD>Freq</TD><TD>{nodo.Datos.Frecuencia}</TD></TR>");
        dot.AppendLine($"            <TR><TD BGCOLOR=\"#F5B7B1\">Buffer</TD><TD BGCOLOR=\"#F5B7B1\"><B>{mensajesEncolados} msn</B></TD></TR>");
        dot.AppendLine($"            <TR><TD PORT=\"f0\">Izq</TD><TD PORT=\"f2\">Der</TD></TR>");
        dot.AppendLine($"        </TABLE>");
        dot.AppendLine($"    >, shape=none];");

        GenerarNodosDot(nodo.Izquierdo, dot);
        GenerarNodosDot(nodo.Derecho, dot);
    }

    private void GenerarConexionesDot(NodoAVL? nodo, StringBuilder dot)
    {
        if (nodo == null) return;
        string safeId = nodo.Datos.Id.Replace("-", "_").Replace(".", "_");

        if (nodo.Izquierdo != null)
        {
            string leftId = nodo.Izquierdo.Datos.Id.Replace("-", "_").Replace(".", "_");
            dot.AppendLine($"    node_{safeId}:f0 -> node_{leftId}:f1;");
            GenerarConexionesDot(nodo.Izquierdo, dot);
        }

        if (nodo.Derecho != null)
        {
            string rightId = nodo.Derecho.Datos.Id.Replace("-", "_").Replace(".", "_");
            dot.AppendLine($"    node_{safeId}:f2 -> node_{rightId}:f1;");
            GenerarConexionesDot(nodo.Derecho, dot);
        }
    }
}
```

---

# 2. `BufferMensajesAbb.cs`

## Descripción

La clase `BufferMensajesAbb` implementa un Árbol Binario de Búsqueda usado como cola de prioridad. Almacena mensajes y permite despachar primero los de mayor prioridad.

## Código

```csharp
using System;

namespace OrbitNet.Core
{
    public class BufferMensajesAbb
    {
        // Raíz física del árbol binario en el Heap
        private AbbNode? root;

        public BufferMensajesAbb()
        {
            root = null;
        }

        public int Count
        {
            get { return ContarNodos(root); }
        }

        public bool IsEmpty
        {
            get { return root == null; }
        }

        public void Enqueue(AbbNode packet)
        {
            if (packet == null) return;
            root = Insertar(root, packet);
        }

        private AbbNode Insertar(AbbNode? actual, AbbNode nuevo)
        {
            if (actual == null)
            {
                return nuevo;
            }

            if (nuevo.Priority >= actual.Priority)
            {
                actual.Right = Insertar(actual.Right, nuevo);
            }
            else
            {
                actual.Left = Insertar(actual.Left, nuevo);
            }

            return actual;
        }

        public AbbNode? Dequeue()
        {
            if (root == null)
            {
                return null;
            }

            if (root.Right == null)
            {
                AbbNode maxNode = root;
                root = root.Left;

                maxNode.Left = null;
                maxNode.Right = null;
                return maxNode;
            }

            AbbNode parent = root;
            AbbNode current = root.Right;

            while (current.Right != null)
            {
                parent = current;
                current = current.Right;
            }

            parent.Right = current.Left;

            current.Left = null;
            current.Right = null;

            return current;
        }

        private int ContarNodos(AbbNode? nodo)
        {
            if (nodo == null) return 0;
            return 1 + ContarNodos(nodo.Left) + ContarNodos(nodo.Right);
        }

        public AbbNode[] ObtenerMensajesOrdenados()
        {
            int conteo = Count;
            AbbNode[] arr = new AbbNode[conteo];
            int index = 0;

            LlenarArregloInOrderInverso(root, arr, ref index);
            return arr;
        }

        private void LlenarArregloInOrderInverso(AbbNode? nodo, AbbNode[] arr, ref int index)
        {
            if (nodo == null) return;

            LlenarArregloInOrderInverso(nodo.Right, arr, ref index);

            if (index < arr.Length)
            {
                arr[index++] = nodo;
            }

            LlenarArregloInOrderInverso(nodo.Left, arr, ref index);
        }
    }
}
```

---

# 3. `Cabecera.cs`

## Descripción

La clase `Cabecera` representa una fila o columna dentro de la matriz dispersa. Guarda su índice y referencias hacia otras cabeceras y al primer nodo interno asociado.

## Código

```csharp
namespace OrbitNet.Core;

public class Cabecera
{
    public int Index { get; set; }

    public Cabecera? Siguiente { get; set; }

    public Cabecera? Anterior { get; set; }

    public NodoMatriz? AccesoInterno { get; set; }

    public Cabecera(int index)
    {
        Index = index;
    }
}
```
# 4. `ConfiguracionParser.cs`

## Descripción

La clase `ConfiguracionParser` se encarga de leer el contenido XML del sistema y extraer las secciones principales: satélites ecuatoriales, satélites polares y antenas terrestres.

## Código

```csharp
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
```

---

# 5. `EnrutadorOrtogonal.cs`

## Descripción

La clase `EnrutadorOrtogonal` calcula rutas entre nodos de la matriz dispersa usando los punteros ortogonales. Utiliza arreglos manuales para visitar nodos y reconstruir la ruta desde el origen hasta el destino.

## Código

```csharp
namespace OrbitNet.Core;

public class EnrutadorOrtogonal
{
    private const int MAX_NODOS = 500;

    private bool YaVisitado(NodoMatriz nodo, NodoMatriz[] visitados, int conteo)
    {
        for (int i = 0; i < conteo; i++)
        {
            if (visitados[i] == nodo) return true;
        }
        return false;
    }

    private int IndiceDeVisitado(NodoMatriz nodo, NodoMatriz[] visitados, int conteo)
    {
        for (int i = 0; i < conteo; i++)
        {
            if (visitados[i] == nodo) return i;
        }
        return -1;
    }

    public NodoMatriz[] CalcularRuta(NodoMatriz origen, NodoMatriz destino)
    {
        NodoMatriz[] visitados = new NodoMatriz[MAX_NODOS];
        int[] padreIdx = new int[MAX_NODOS];
        int conteoVisitados = 0;

        NodoMatriz[] cola = new NodoMatriz[MAX_NODOS];
        int[] colaPadreIdx = new int[MAX_NODOS];
        int frente = 0;
        int final = 0;

        cola[final] = origen;
        colaPadreIdx[final] = -1;
        final++;

        bool encontrado = false;

        while (frente < final && !encontrado)
        {
            NodoMatriz actual = cola[frente];
            int padreIdxActual = colaPadreIdx[frente];
            frente++;

            if (YaVisitado(actual, visitados, conteoVisitados)) continue;

            visitados[conteoVisitados] = actual;
            padreIdx[conteoVisitados] = padreIdxActual;
            int miIdx = conteoVisitados;
            conteoVisitados++;

            if (actual == destino)
            {
                encontrado = true;
                break;
            }

            NodoMatriz?[] vecinos = new NodoMatriz?[4];
            vecinos[0] = actual.Derecha;
            vecinos[1] = actual.Abajo;
            vecinos[2] = actual.Izquierda;
            vecinos[3] = actual.Arriba;

            for (int i = 0; i < 4; i++)
            {
                if (vecinos[i] != null &&
                    !YaVisitado(vecinos[i]!, visitados, conteoVisitados) &&
                    final < MAX_NODOS)
                {
                    cola[final] = vecinos[i]!;
                    colaPadreIdx[final] = miIdx;
                    final++;
                }
            }
        }

        if (!encontrado)
        {
            return new NodoMatriz[0];
        }

        int destinoIdx = IndiceDeVisitado(destino, visitados, conteoVisitados);

        int longitud = 0;
        int cursor = destinoIdx;
        while (cursor != -1)
        {
            longitud++;
            cursor = padreIdx[cursor];
        }

        NodoMatriz[] ruta = new NodoMatriz[longitud];
        cursor = destinoIdx;
        for (int i = longitud - 1; i >= 0; i--)
        {
            ruta[i] = visitados[cursor];
            cursor = padreIdx[cursor];
        }

        return ruta;
    }

    public NodoMatriz[] CalcularRuta(MatrizDispersa matriz, string origenId, string destinoId)
    {
        NodoMatriz? origen = matriz.BuscarPorId(origenId);
        NodoMatriz? destino = matriz.BuscarPorId(destinoId);

        if (origen == null || destino == null)
        {
            return new NodoMatriz[0];
        }

        return CalcularRuta(origen, destino);
    }
}
```

---

# 6. `GraphvizCompilador.cs`

## Descripción

La clase `GraphvizCompilador` convierte código DOT en SVG utilizando Graphviz. Se usa para generar visualizaciones gráficas de las estructuras de datos del sistema, como el árbol AVL y la matriz dispersa.

## Código

```csharp
using System;
using System.Diagnostics;
using System.IO;

namespace OrbitNet.Core
{
    public static class GraphvizCompilador
    {
        public static string CompilarDotASvg(string dotSourceCode)
        {
            try
            {
                using (Process process = new Process())
                {
                    process.StartInfo.FileName = ObtenerRutaDot();
                    process.StartInfo.Arguments = "-Tsvg";
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.RedirectStandardInput = true;
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true;
                    process.StartInfo.CreateNoWindow = true;

                    process.Start();

                    using (StreamWriter writer = process.StandardInput)
                    {
                        writer.Write(dotSourceCode);
                        writer.Flush();
                    }

                    string svgOutput = process.StandardOutput.ReadToEnd();
                    string errorOutput = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        throw new Exception($"Graphviz falló con código de salida {process.ExitCode}. Detalle: {errorOutput}");
                    }

                    int svgStartIdx = svgOutput.IndexOf("<svg");
                    if (svgStartIdx >= 0)
                    {
                        return svgOutput.Substring(svgStartIdx);
                    }

                    return svgOutput;
                }
            }
            catch (Exception ex)
            {
                return $@"<svg width=""500"" height=""80"" xmlns=""http://www.w3.org/2000/svg"">
                            <rect width=""100%"" height=""100%"" fill=""#FADBD8"" rx=""10""/>
                            <text x=""20"" y=""45"" font-family=""monospace"" font-size=""12"" fill=""#78281F"">
                                Error al renderizar: {ex.Message}
                            </text>
                        </svg>";
            }
        }

        private static string ObtenerRutaDot()
        {
            string path1 = @"C:\Program Files\Graphviz\bin\dot.exe";
            if (File.Exists(path1)) return path1;

            string path2 = @"C:\Program Files (x86)\Graphviz\bin\dot.exe";
            if (File.Exists(path2)) return path2;

            return "dot";
        }
    }
}
```

---

# 7. `ListaAntenas.cs`

## Descripción

La clase `ListaAntenas` implementa una lista enlazada simple para almacenar antenas terrestres cargadas desde el XML. Utiliza nodos manuales y mantiene un contador de elementos.

## Código

```csharp
namespace OrbitNet.Core;

public class NodoAntena
{
    public Antena Datos { get; set; }
    public NodoAntena? Siguiente { get; set; }

    public NodoAntena(Antena datos)
    {
        Datos = datos;
        Siguiente = null;
    }
}

public class ListaAntenas
{
    public NodoAntena? Primero { get; private set; }
    public int Cuenta { get; private set; }

    public ListaAntenas()
    {
        Primero = null;
        Cuenta = 0;
    }

    public void InsertarAlFinal(Antena antena)
    {
        NodoAntena nuevo = new NodoAntena(antena);
        if (Primero == null)
        {
            Primero = nuevo;
        }
        else
        {
            NodoAntena actual = Primero;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }
        Cuenta++;
    }
}
```

---

# 8. `ListaCabeceras.cs`

## Descripción

La clase `ListaCabeceras` administra las cabeceras de filas y columnas de la matriz dispersa. Permite insertar cabeceras en orden, buscar por índice y eliminar cabeceras vacías.

## Código

```csharp
namespace OrbitNet.Core;

public class ListaCabeceras
{
    public Cabecera? Primero { get; private set; }

    public Cabecera InsertarOrdenado(int index)
    {
        Cabecera nuevaCabecera = new Cabecera(index);

        if (Primero == null)
        {
            Primero = nuevaCabecera;
            return nuevaCabecera;
        }

        if (index == Primero.Index)
        {
            return Primero;
        }

        if (index < Primero.Index)
        {
            nuevaCabecera.Siguiente = Primero;
            Primero.Anterior = nuevaCabecera;
            Primero = nuevaCabecera;
            return nuevaCabecera;
        }

        Cabecera actual = Primero;

        while (actual.Siguiente != null && actual.Siguiente.Index < index)
        {
            actual = actual.Siguiente;
        }

        if (actual.Siguiente != null && actual.Siguiente.Index == index)
        {
            return actual.Siguiente;
        }

        nuevaCabecera.Siguiente = actual.Siguiente;
        nuevaCabecera.Anterior = actual;

        if (actual.Siguiente != null)
        {
            actual.Siguiente.Anterior = nuevaCabecera;
        }

        actual.Siguiente = nuevaCabecera;

        return nuevaCabecera;
    }

    public Cabecera? Buscar(int index)
    {
        Cabecera? actual = Primero;
        while (actual != null)
        {
            if (actual.Index == index) return actual;
            actual = actual.Siguiente;
        }
        return null;
    }

    public void Eliminar(Cabecera cabecera)
    {
        if (cabecera == Primero)
        {
            Primero = cabecera.Siguiente;
            if (Primero != null) Primero.Anterior = null;
            return;
        }

        if (cabecera.Anterior != null)
        {
            cabecera.Anterior.Siguiente = cabecera.Siguiente;
        }
        if (cabecera.Siguiente != null)
        {
            cabecera.Siguiente.Anterior = cabecera.Anterior;
        }
    }
}
```
# 9. `HomeController.cs`

## Descripción

Controlador principal de la aplicación MVC. Se encarga de mostrar la página inicial, la vista de privacidad y la vista de error del sistema.

## Código

```csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrbitNet.Web.Models;

namespace OrbitNet.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
```

---

# 10. `SimulacionController.cs`

## Descripción

Controlador MVC encargado de mostrar la vista de simulación del sistema OrbitNet.

## Código

```csharp
using Microsoft.AspNetCore.Mvc;

namespace OrbitNet.Web.Controllers;

public class SimulacionController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
```

---

# 11. `SpaceController.cs`

## Descripción

Controlador API principal del sistema. Maneja la carga XML, consulta de satélites, matriz dispersa, rutas, mensajes relay, simulación por ticks, logs y reportes SVG.

## Código resumido

```csharp
using Microsoft.AspNetCore.Mvc;
using OrbitNet.Core;
using OrbitNet.Web.Models;
using OrbitNet.Web.Security;
using OrbitNet.Web.Services;

namespace OrbitNet.Web.Controllers;

[ApiController]
[Route("api/v1/space")]
public class SpaceController : ControllerBase
{
    private readonly ILogger<SpaceController> _logger;
    private readonly MotorSimulador _motor;
    private readonly RelayClientService _relayClient;

    public SpaceController(
        MotorSimulador motor,
        ILogger<SpaceController> logger,
        RelayClientService relayClient)
    {
        _motor = motor;
        _logger = logger;
        _relayClient = relayClient;
    }

    [HttpPost("config")]
    public IActionResult CargarConfiguracion([FromBody] SpaceConfigRequest? request)
    {
        if (request is null)
        {
            return BadRequest(new
            {
                status = "Error",
                error_code = "INVALID_REQUEST",
                details = "La solicitud no contiene un cuerpo JSON válido."
            });
        }

        var exito = _motor.EjecutarCargaMasiva(request.XmlData);

        if (exito)
        {
            int totalNodos = _motor.SatelitesEcuatorialesCargados.Cuenta +
                             _motor.SatelitesPolaresCargados.Cuenta +
                             _motor.AntenasCargadas.Cuenta;

            return Ok(new
            {
                status = "Success",
                message = $"Configuración cargada exitosamente en RAM. Nodos procesados: {totalNodos}.",
                timestamp = DateTime.UtcNow.ToString("o")
            });
        }

        return BadRequest(new
        {
            status = "Error",
            error_code = _motor.UltimoCodigoError,
            details = _motor.UltimoDetalleError
        });
    }

    [HttpGet("satellites")]
    public IActionResult ObtenerSatelites()
    {
        return Ok(_motor.CatalogoSatelites.ObtenerSatelitesOrdenados());
    }

    [HttpDelete("satellite/{id}")]
    public IActionResult EliminarSatelite(string id)
    {
        bool eliminado = _motor.CatalogoSatelites.Eliminar(id);

        if (eliminado)
        {
            return Ok(new
            {
                status = "Deleted",
                message = $"El satélite {id} fue eliminado correctamente del árbol AVL."
            });
        }

        return NotFound(new
        {
            status = "NotFound",
            message = $"No se encontró un satélite con el ID {id}."
        });
    }

    [HttpGet("map")]
    public IActionResult ObtenerMapa()
    {
        NodoMatriz[] nodos = _motor.EspacioFisico.ObtenerTodosLosNodos();
        MapNodeResponse[] respuesta = new MapNodeResponse[nodos.Length];

        for (int i = 0; i < nodos.Length; i++)
        {
            respuesta[i] = new MapNodeResponse
            {
                Id = nodos[i].Id,
                Nombre = nodos[i].Nombre,
                IpAddress = nodos[i].IpAddress,
                Row = nodos[i].Row,
                Col = nodos[i].Col
            };
        }

        return Ok(respuesta);
    }

    [HttpPost("matrix/node")]
    public IActionResult InsertarNodoMatriz([FromBody] MatrixNodeInsertRequest? request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Id))
        {
            return BadRequest(new { status = "Error", message = "Datos inválidos." });
        }

        _motor.EspacioFisico.Insertar(request.Row, request.Col, request.Id, request.Nombre, request.Ip);

        return Ok(new
        {
            status = "Success",
            message = $"Nodo {request.Id} insertado correctamente."
        });
    }

    [HttpDelete("matrix/node")]
    public IActionResult EliminarNodoMatriz([FromBody] MatrixNodeDeleteRequest? request)
    {
        if (request == null)
        {
            return BadRequest(new { status = "Error", message = "Datos inválidos." });
        }

        _motor.EspacioFisico.Delete(request.Row, request.Col);

        return Ok(new
        {
            status = "Deleted",
            message = $"Nodo eliminado correctamente."
        });
    }

    [HttpPost("relay")]
    [BasicAuthorize]
    public IActionResult RecibirRelay([FromBody] RelayMessageRequest? request)
    {
        if (request == null)
        {
            return BadRequest(new { status = "Error", details = "Mensaje vacío." });
        }

        bool recibido = _motor.RecibirMensajeRelay(
            request.CodigoHex,
            request.EmisorId,
            request.DestinoIp,
            request.Prioridad,
            request.Contenido
        );

        if (!recibido)
        {
            return BadRequest(new { status = "Error", details = "Datos inválidos." });
        }

        return Created("/api/v1/space/relay", new
        {
            status = "Routed",
            message = "Mensaje recibido y encolado correctamente.",
            buffer_count = _motor.BufferRelay.Count
        });
    }

    [HttpPost("relay/send")]
    public async Task<IActionResult> EnviarRelay([FromBody] RelayMessageRequest? request)
    {
        int puertoActual = HttpContext.Connection.LocalPort;
        bool enviado = await _relayClient.EnviarRelayAsync(request!, puertoActual);

        if (!enviado)
        {
            return BadRequest(new { status = "Error", details = "No se pudo enviar el mensaje." });
        }

        return Ok(new { status = "Sent", message = "Mensaje relay enviado correctamente." });
    }

    [HttpPost("simulation/step")]
    public IActionResult AvanzarSimulacion([FromBody] SimulationStepRequest? request)
    {
        if (request == null || request.Ticks <= 0)
        {
            return BadRequest(new { status = "Error", details = "Ticks inválidos." });
        }

        AbbNode[] despachados = _motor.AvanzarSimulacion(request.Ticks);

        return Ok(new
        {
            status = "Success",
            tick_actual = _motor.TickActual,
            mensajes_despachados = despachados.Length,
            buffer_pendiente = _motor.BufferRelay.Count
        });
    }

    [HttpPost("route/trace")]
    public IActionResult TrazarRuta([FromBody] RouteTraceRequest? request)
    {
        NodoMatriz[] ruta = _motor.TrazarRuta(request!.OrigenId, request.DestinoId);

        if (ruta.Length == 0)
        {
            return NotFound(new { status = "NoRoute", message = "No se encontró ruta." });
        }

        return Ok(new
        {
            status = "RouteFound",
            total_saltos = ruta.Length,
            ruta = ruta
        });
    }

    [HttpGet("reports/matrix-svg")]
    public IActionResult ObtenerSvgMatriz()
    {
        string codigoDot = _motor.EspacioFisico.GenerarCodigoDot_MemoriaFisica(_motor.RutaActiva);
        string svg = GraphvizCompilador.CompilarDotASvg(codigoDot);

        return Ok(new { svg = svg });
    }

    [HttpGet("reports/avl-svg")]
    public IActionResult ObtenerSvgAvl()
    {
        string codigoDot = _motor.CatalogoSatelites.GenerarCodigoDot_MapaBuffers();
        string svg = GraphvizCompilador.CompilarDotASvg(codigoDot);

        return Ok(new { svg = svg });
    }

    [HttpGet("logs")]
    public IActionResult ObtenerLogs()
    {
        return Ok(_motor.ConsolaAuditoria.ObtenerTodos());
    }

    [HttpGet("buffer")]
    public IActionResult ObtenerBuffer()
    {
        return Ok(_motor.BufferRelay.ObtenerMensajesOrdenados());
    }

    [HttpDelete("route")]
    public IActionResult LimpiarRuta()
    {
        _motor.LimpiarRuta();

        return Ok(new
        {
            status = "Cleared",
            message = "Ruta activa limpiada."
        });
    }
}
```

---

# 12. `MapNodeResponse.cs`

## Descripción

Modelo utilizado para devolver la información de los nodos almacenados en la matriz dispersa.

## Código

```csharp
namespace OrbitNet.Web.Models;

public class MapNodeResponse
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public int Row { get; set; }
    public int Col { get; set; }
}
```

---

# 13. `MatrixNodeDeleteRequest.cs`

## Descripción

Modelo usado para recibir las coordenadas de un nodo que será eliminado de la matriz dispersa.

## Código

```csharp
using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class MatrixNodeDeleteRequest
{
    [JsonPropertyName("row")]
    public int Row { get; set; }

    [JsonPropertyName("col")]
    public int Col { get; set; }
}
```

---

# 14. `MatrixNodeInsertRequest.cs`

## Descripción

Modelo usado para insertar manualmente nodos dentro de la matriz dispersa. Incluye validaciones para el ID y la dirección IPv4.

## Código

```csharp
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace OrbitNet.Web.Models;

public class MatrixNodeInsertRequest
{
    [JsonPropertyName("row")]
    public int Row { get; set; }

    [JsonPropertyName("col")]
    public int Col { get; set; }

    [Required]
    [RegularExpression(@"^(SAT-(ECU|POL)-\d{4}|ANT-[A-Z]{3}-\d{4})$")]
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = "";

    [Required]
    [RegularExpression(@"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$")]
    [JsonPropertyName("ip")]
    public string Ip { get; set; } = "";
}
```

---

# 15. `RelayMessageRequest.cs`

## Descripción

Modelo que representa un mensaje relay enviado entre nodos o constelaciones. Incluye código hexadecimal, emisor, destino, prioridad y contenido.

## Código

```csharp
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace OrbitNet.Web.Models;

public class RelayMessageRequest
{
    [Required]
    [RegularExpression(@"^0[xX][0-9A-Fa-f]+$")]
    [JsonPropertyName("codigo_hex")]
    public string CodigoHex { get; set; } = "";

    [Required]
    [RegularExpression(@"^(SAT-(ECU|POL)-\d{4}|ANT-[A-Z]{3}-\d{4})$")]
    [JsonPropertyName("emisor_id")]
    public string EmisorId { get; set; } = "";

    [Required]
    [RegularExpression(@"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$")]
    [JsonPropertyName("destino_ip")]
    public string DestinoIp { get; set; } = "";

    [JsonPropertyName("prioridad")]
    public int Prioridad { get; set; }

    [JsonPropertyName("contenido")]
    public string Contenido { get; set; } = "";

    [JsonPropertyName("satelite_destino_id")]
    public string SateliteDestinoId { get; set; } = "";
}
```
# 16. `RouteTraceRequest.cs`

## Descripción

Modelo utilizado para recibir los identificadores del nodo origen y destino al momento de calcular una ruta dentro de la matriz dispersa.

## Código

```csharp
using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class RouteTraceRequest
{
    [JsonPropertyName("origen_id")]
    public string OrigenId { get; set; } = "";

    [JsonPropertyName("destino_id")]
    public string DestinoId { get; set; } = "";
}
```

---

# 17. `SimulationStepRequest.cs`

## Descripción

Modelo utilizado para indicar cuántos ticks debe avanzar la simulación.

## Código

```csharp
using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class SimulationStepRequest
{
    [JsonPropertyName("ticks")]
    public int Ticks { get; set; }
}
```

---

# 18. `SpaceConfigRequest.cs`

## Descripción

Modelo utilizado para recibir el contenido XML que será procesado en la carga masiva del sistema.

## Código

```csharp
using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class SpaceConfigRequest
{
    [JsonPropertyName("xml_data")]
    public string XmlData { get; set; } = string.Empty;
}
```

---

# 19. `BasicAuthorizeAttribute.cs`

## Descripción

Clase de seguridad que implementa autenticación básica para proteger endpoints del sistema. Valida el encabezado `Authorization` y verifica usuario y contraseña antes de permitir el acceso.

## Código

```csharp
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OrbitNet.Web.Security;

public class BasicAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    private const string Usuario = "orbitnet_admin";
    private const string Contrasena = "USAC_ECYS_2026";

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        string? authorization = context.HttpContext.Request.Headers["Authorization"];

        if (string.IsNullOrWhiteSpace(authorization))
        {
            context.Result = new JsonResult(new
            {
                status = "Unauthorized",
                details = "No se proporcionó el header Authorization."
            })
            { StatusCode = 401 };
            return;
        }

        if (!authorization.StartsWith("Basic "))
        {
            context.Result = new JsonResult(new
            {
                status = "Unauthorized",
                details = "El esquema de autenticación debe ser 'Basic'."
            })
            { StatusCode = 401 };
            return;
        }

        string base64 = authorization.Substring("Basic ".Length);
        string credenciales;

        try
        {
            byte[] bytes = Convert.FromBase64String(base64);
            credenciales = Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            context.Result = new JsonResult(new
            {
                status = "Unauthorized",
                details = "El valor Base64 del header Authorization es inválido."
            })
            { StatusCode = 401 };
            return;
        }

        string credencialesCorrectas = Usuario + ":" + Contrasena;

        if (credenciales != credencialesCorrectas)
        {
            context.Result = new JsonResult(new
            {
                status = "Unauthorized",
                details = "Las credenciales proporcionadas son incorrectas."
            })
            { StatusCode = 401 };
            return;
        }
    }
}
```

---

# 20. `RelayClientService.cs`

## Descripción

Servicio encargado de enviar mensajes relay entre dos instancias locales del sistema. Determina el puerto hermano, agrega autenticación básica y envía el mensaje mediante `HttpClient`.

## Código

```csharp
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using OrbitNet.Web.Models;

namespace OrbitNet.Web.Services;

public class RelayClientService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public RelayClientService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<bool> EnviarRelayAsync(RelayMessageRequest mensaje, int puertoActual)
    {
        int puertoDestino;

        if (puertoActual == 5000)
        {
            puertoDestino = 5001;
        }
        else if (puertoActual == 5001)
        {
            puertoDestino = 5000;
        }
        else
        {
            puertoDestino = 5001;
        }

        string urlDestino = $"http://localhost:{puertoDestino}/api/v1/space/relay";

        HttpClient cliente = _httpClientFactory.CreateClient();

        string credenciales = "orbitnet_admin:USAC_ECYS_2026";
        byte[] bytes = Encoding.UTF8.GetBytes(credenciales);
        string base64 = Convert.ToBase64String(bytes);

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", base64);

        string json = JsonSerializer.Serialize(mensaje);
        StringContent contenido = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            HttpResponseMessage respuesta = await cliente.PostAsync(urlDestino, contenido);
            return respuesta.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
```

---

# 21. `Program.cs`

## Descripción

Archivo principal de configuración de la aplicación ASP.NET Core. Registra los servicios MVC, localización, `MotorSimulador`, `HttpClient`, el servicio relay y define la ruta principal de la aplicación.

## Código

```csharp
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using OrbitNet.Core;
using System.Globalization;
using OrbitNet.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("es"),
        new CultureInfo("en")
    };

    options.DefaultRequestCulture = new RequestCulture("es");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

builder.Services.AddSingleton<MotorSimulador>();

builder.Services.AddHttpClient();
builder.Services.AddScoped<RelayClientService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

var localizationOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
if (localizationOptions != null)
{
    app.UseRequestLocalization(localizationOptions.Value);
}

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

---

# 22. `ValidationTests.cs`

## Descripción

Clase de pruebas unitarias encargada de validar formatos del sistema, modelos de entrada y casos de carga masiva. Comprueba IDs, direcciones IPv4, códigos hexadecimales, validaciones de DTOs y colisiones en la matriz.

## Código resumido

```csharp
using OrbitNet.Core;
using OrbitNet.Web.Models;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Xunit;

namespace OrbitNet.Tests
{
    public class ValidationTests
    {
        [Theory]
        [InlineData("SAT-ECU-0001", true)]
        [InlineData("SAT-POL-9999", true)]
        [InlineData("SAT-ECU-12", false)]
        [InlineData("SAT-XYZ-1234", false)]
        [InlineData("ANT-GTM-4010", false)]
        public void RegexValidator_ValidarIdSatelite_FuncionaCorrectamente(string id, bool esperado)
        {
            Assert.Equal(esperado, RegexValidator.ValidarIdSatelite(id));
        }

        [Theory]
        [InlineData("ANT-GTM-4010", true)]
        [InlineData("ANT-ABC-9999", true)]
        [InlineData("ANT-GT-4010", false)]
        [InlineData("SAT-ECU-0001", false)]
        public void RegexValidator_ValidarIdAntena_FuncionaCorrectamente(string id, bool esperado)
        {
            Assert.Equal(esperado, RegexValidator.ValidarIdAntena(id));
        }

        [Theory]
        [InlineData("192.168.1.1", true)]
        [InlineData("10.0.0.50", true)]
        [InlineData("256.0.0.1", false)]
        [InlineData("10.0.0", false)]
        public void RegexValidator_ValidarIPv4_FuncionaCorrectamente(string ip, bool esperado)
        {
            Assert.Equal(esperado, RegexValidator.ValidarIPv4(ip));
        }

        [Theory]
        [InlineData("0xFF", true)]
        [InlineData("0x1A2B", true)]
        [InlineData("1A2B", false)]
        [InlineData("0xGHI", false)]
        public void RegexValidator_ValidarCodigoHex_FuncionaCorrectamente(string hex, bool esperado)
        {
            Assert.Equal(esperado, RegexValidator.ValidarCodigoHex(hex));
        }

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
        public void CargaMasiva_Falla_Si_Hay_Colision_En_Matriz()
        {
            MotorSimulador motor = new MotorSimulador();

            string xmlData = @"
                <configuracion>
                  <antenas_terrestres>
                    <antena id='ANT-GTM-4010'>
                      <nombre>Estación Norte</nombre>
                      <coordenadas>15.5555,-90.5555</coordenadas>
                      <ip_nodo>10.0.0.1</ip_nodo>
                    </antena>
                    <antena id='ANT-GTM-4011'>
                      <nombre>Estación Sur</nombre>
                      <coordenadas>16.4444,-91.4444</coordenadas>
                      <ip_nodo>10.0.0.2</ip_nodo>
                    </antena>
                  </antenas_terrestres>
                </configuracion>";

            bool result = motor.EjecutarCargaMasiva(xmlData);

            Assert.False(result);
            Assert.Equal("MATRIX_COLLISION", motor.UltimoCodigoError);
        }
    }
}
```

---

# 23. `UnitTest1.cs`

## Descripción

Clase de pruebas unitarias generales para verificar el funcionamiento de las estructuras principales: árbol AVL, matriz dispersa, lista de cabeceras, carga XML, enrutamiento y simulación por ticks.

## Código resumido

```csharp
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
    public void MatrizDispersa_Search_EncuentraNodoPorCoordenadas()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        matriz.Insertar(5, 10, "SAT-1", "Satélite 1", "192.168.0.1");

        NodoMatriz? encontrado = matriz.Search(5, 10);

        Assert.NotNull(encontrado);
        Assert.Equal("SAT-1", encontrado.Id);
    }

    [Fact]
    public void MatrizDispersa_Delete_EliminaYReconectaPunteros()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        matriz.Insertar(0, 1, "A", "Nodo A", "10.0.0.1");
        matriz.Insertar(0, 2, "B", "Nodo B", "10.0.0.2");
        matriz.Insertar(0, 3, "C", "Nodo C", "10.0.0.3");

        matriz.Delete(0, 2);

        Assert.Equal(2, matriz.Count);
        Assert.Null(matriz.Search(0, 2));
    }

    [Fact]
    public void EnrutadorOrtogonal_RutaLinealHorizontal_EncuentraRutaCorrecta()
    {
        MatrizDispersa matriz = new MatrizDispersa();

        matriz.Insertar(0, 1, "A", "Nodo A", "10.0.0.1");
        matriz.Insertar(0, 2, "B", "Nodo B", "10.0.0.2");
        matriz.Insertar(0, 3, "C", "Nodo C", "10.0.0.3");

        EnrutadorOrtogonal enrutador = new EnrutadorOrtogonal();

        NodoMatriz[] ruta = enrutador.CalcularRuta(matriz, "A", "C");

        Assert.Equal(3, ruta.Length);
        Assert.Equal("A", ruta[0].Id);
        Assert.Equal("C", ruta[ruta.Length - 1].Id);
    }

    [Fact]
    public void AvanzarSimulacion_DespachaEnOrdenDePrioridad()
    {
        MotorSimulador motor = new MotorSimulador();

        motor.BufferRelay.Enqueue(new AbbNode("0x01", "SAT-1", "10.0.0.1", 1, "Baja prioridad"));
        motor.BufferRelay.Enqueue(new AbbNode("0x02", "SAT-2", "10.0.0.2", 5, "Alerta Crítica"));
        motor.BufferRelay.Enqueue(new AbbNode("0x03", "SAT-3", "10.0.0.3", 3, "Media"));

        AbbNode[] despachados = motor.AvanzarSimulacion(2);

        Assert.Equal(2, despachados.Length);
        Assert.Equal(5, despachados[0].Priority);
        Assert.Equal(3, despachados[1].Priority);
    }
}
```
# 24. `Views/Home/Index.cshtml`

## Descripción

La vista **Index** corresponde al Dashboard principal de OrbitNet. Desde esta interfaz se administran todas las funciones del sistema, incluyendo la carga XML, visualización del árbol AVL, administración de la matriz dispersa, envío de mensajes Relay y control de la simulación.

## Código

```cshtml
@{
    ViewData["Title"] = "Dashboard";
}

<!-- Selector de idioma -->
<div class="language-selector">
    <button onclick="cambiarIdioma('es')">ES</button>
    <button onclick="cambiarIdioma('en')">EN</button>
</div>

<!-- Navegación principal -->
<div class="orbit-tabs">
    <button class="orbit-tab active" data-tab="tab-carga">Carga XML</button>
    <button class="orbit-tab" data-tab="tab-satelites">Satélites</button>
    <button class="orbit-tab" data-tab="tab-espacio">Espacio Físico</button>
    <button class="orbit-tab" data-tab="tab-buffer">Buffer / Relay</button>
    <button class="orbit-tab" data-tab="tab-simulacion">Simulación</button>
</div>

<!-- ========================= -->
<!-- CARGA XML -->
<!-- ========================= -->

<div id="tab-carga" class="orbit-tab-content active">

    <div class="orbit-card">

        <div class="orbit-card-header">
            Carga Masiva de Configuración XML
        </div>

        <div class="orbit-card-body">

            <input type="file"
                   id="xmlFile"
                   accept=".xml"
                   class="orbit-input"/>

            <button id="btnCargar"
                    class="orbit-btn orbit-btn-primary">

                Cargar

            </button>

        </div>

    </div>

    <div class="orbit-card">

        <div class="orbit-card-header">

            Consola de Auditoría

        </div>

        <div class="orbit-card-body">

            <div id="consolaLogs"></div>

            <button id="btnLimpiarConsola">
                Limpiar
            </button>

            <button id="btnRefrescarLogs">
                Refrescar
            </button>

        </div>

    </div>

    <div class="orbit-card">

        <div class="orbit-card-header">

            Cliente HTTP REST

        </div>

        <div class="orbit-card-body">

            <select id="restEndpointSelect">

                <option>/api/v1/space/satellites</option>
                <option>/api/v1/space/map</option>
                <option>/api/v1/space/logs</option>
                <option>/api/v1/space/buffer</option>

            </select>

            <input id="restUrl"/>

            <input id="restUser"/>

            <input id="restPass"/>

            <button id="btnConsultarRest">

                Consultar Endpoint

            </button>

            <pre id="restResult"></pre>

        </div>

    </div>

</div>

<!-- ========================= -->
<!-- SATELITES -->
<!-- ========================= -->

<div id="tab-satelites" class="orbit-tab-content">

    <div class="orbit-card">

        <div class="orbit-card-header">

            Catálogo de Satélites

        </div>

        <div class="orbit-card-body">

            <input id="inputDeleteSat"/>

            <button id="btnDeleteSat">

                Eliminar

            </button>

            <table>

                <thead>

                    <tr>

                        <th>ID</th>

                        <th>Nombre</th>

                        <th>IP</th>

                    </tr>

                </thead>

                <tbody id="tablaSatelites"></tbody>

            </table>

        </div>

    </div>

    <div class="orbit-card">

        <div class="orbit-card-header">

            Árbol AVL

        </div>

        <div id="svgArbol"></div>

        <button id="btnRefreshAvl">

            Refrescar SVG

        </button>

    </div>

</div>

<!-- ========================= -->
<!-- MATRIZ DISPERSA -->
<!-- ========================= -->

<div id="tab-espacio" class="orbit-tab-content">

    <!-- Inserción manual -->

    <!-- Eliminación -->

    <!-- Enrutamiento -->

    <!-- SVG -->

    <!-- Tabla de nodos -->

</div>

<!-- ========================= -->
<!-- BUFFER RELAY -->
<!-- ========================= -->

<div id="tab-buffer" class="orbit-tab-content">

    <!-- Formulario Relay -->

    <!-- Tabla ABB -->

</div>

<!-- ========================= -->
<!-- SIMULACION -->
<!-- ========================= -->

<div id="tab-simulacion" class="orbit-tab-content">

    <!-- Control de ticks -->

    <!-- Estadísticas -->

    <!-- Mensajes despachados -->

</div>

@section Scripts
{
    <script src="~/js/dashboard.js"></script>

    <script src="~/js/i18n.js"></script>
}
```

---

# 25. `Views/Simulacion/Index.cshtml`

## Descripción

Vista utilizada para realizar pruebas de simulación. Consulta los endpoints principales del sistema y muestra la información recibida mediante la consola del navegador.

## Código

```cshtml
@{
    ViewData["Title"] = "Simulador Espacial";
}

<div class="container mt-5">

    <div class="row justify-content-center">

        <div class="col-md-10">

            <div class="card shadow">

                <div class="card-header bg-dark text-white">

                    <h3>
                        Simulador Espacial
                    </h3>

                </div>

                <div class="card-body">

                    <p>

                        Esta vista prepara la fase de simulación del sistema.

                    </p>

                </div>

            </div>

        </div>

    </div>

</div>

@section Scripts
{
<script>

document.addEventListener("DOMContentLoaded", async () =>
{

    const satellitesResponse =
        await fetch("/api/v1/space/satellites");

    console.log(await satellitesResponse.json());

    const mapResponse =
        await fetch("/api/v1/space/map");

    console.log(await mapResponse.json());

});

</script>
}
```

---

# 26. `Views/Shared/_Layout.cshtml`

## Descripción

Plantilla principal utilizada por todas las vistas del proyecto. Define la estructura general del sitio, carga Bootstrap, hojas de estilo, navegación superior y pie de página.

## Código

```cshtml
@inject IViewLocalizer Localizer

<!DOCTYPE html>

<html lang="es">

<head>

<meta charset="utf-8"/>

<meta name="viewport"
      content="width=device-width, initial-scale=1.0"/>

<title>@ViewData["Title"] - OrbitNet</title>

<link rel="stylesheet"
      href="~/lib/bootstrap/dist/css/bootstrap.min.css"/>

<link rel="stylesheet"
      href="~/css/site.css"/>

</head>

<body>

<header>

<nav class="navbar">

<a class="navbar-brand"
   asp-controller="Home"
   asp-action="Index">

OrbitNet

</a>

<span id="statusIndicator">

Desconectado

</span>

</nav>

</header>

<main>

@RenderBody()

</main>

<footer>

© 2026 OrbitNet-NetCore

</footer>

<script src="bootstrap.bundle.min.js"></script>

<script src="site.js"></script>

@await RenderSectionAsync("Scripts", required:false)

</body>

</html>
```

---

# 27. `wwwroot/js/dashboard.js`

## Descripción

Archivo JavaScript encargado de controlar el Dashboard. Gestiona la navegación entre pestañas, las peticiones a la API, la carga XML, la administración de satélites, la matriz dispersa, el buffer Relay y la simulación.

## Código

```javascript
document.addEventListener("DOMContentLoaded", () => {

    // Navegación entre pestañas
    const tabs = document.querySelectorAll(".orbit-tab");
    const tabContents = document.querySelectorAll(".orbit-tab-content");

    tabs.forEach(tab => {

        tab.addEventListener("click", () => {

            tabs.forEach(t => t.classList.remove("active"));
            tabContents.forEach(c => c.classList.remove("active"));

            tab.classList.add("active");

            document.getElementById(
                tab.dataset.tab
            ).classList.add("active");

        });

    });

    // =====================
    // API
    // =====================

    async function apiGet(endpoint)
    {
        ...
    }

    async function apiPost(endpoint, body)
    {
        ...
    }

    async function apiDelete(endpoint)
    {
        ...
    }

    // =====================
    // CARGA XML
    // =====================

    btnCargar.addEventListener("click", () => {

        const reader = new FileReader();

        reader.onload = async () =>
        {
            const xml = reader.result;

            await apiPost("/config",
            {
                xml_data: xml
            });

            fetchSatelites();

            fetchMapa();

            fetchBuffer();

            refreshAvlSvg();

            refreshMatrixSvg();

        };

        reader.readAsText(file);

    });

    // =====================
    // SATELITES
    // =====================

    async function fetchSatelites(){ ... }

    async function refreshAvlSvg(){ ... }

    // =====================
    // MATRIZ DISPERSA
    // =====================

    async function fetchMapa(){ ... }

    async function refreshMatrixSvg(){ ... }

    // Inserción

    // Eliminación

    // Ruta

    // =====================
    // RELAY
    // =====================

    async function fetchBuffer(){ ... }

    function getRelayPayload(){ ... }

    // Relay Local

    // Relay Cross

    // =====================
    // SIMULACION
    // =====================

    btnAvanzar.addEventListener("click", async () =>
    {
        ...
    });

});
```
# 30. `wwwroot/js/i18n.js`

## Descripción

El archivo `i18n.js` administra la traducción dinámica de la interfaz de OrbitNet. Contiene los textos en español e inglés y permite cambiar el idioma usando la función `cambiarIdioma()`, actualizando los elementos con atributos `data-i18n` y `data-i18n-placeholder`.

## Código

```javascript
const translations = {

    es: {

        tab_carga: "Carga XML",
        tab_satelites: "Satélites",
        tab_espacio: "Espacio Físico",
        tab_buffer: "Buffer / Relay",
        tab_simulacion: "Simulación",

        card_carga_xml: "Carga Masiva de Configuración XML",

        card_carga_xml_desc:
            "Selecciona un archivo XML con la configuración de la constelación. Al cargar, se poblarán todas las estructuras de datos (AVL, Matriz, Buffer).",

        label_archivo_xml: "Archivo XML",
        btn_cargar: "Cargar",

        card_consola_auditoria: "Consola de Auditoría",
        btn_limpiar_consola: "Limpiar",
        btn_refrescar_consola: "Refrescar",

        card_cliente_rest: "Cliente HTTP (Consumidor REST)",
        label_endpoints_rapidos: "Endpoints Rápidos (GET)",

        option_selecciona_endpoint:
            "-- Selecciona un Endpoint para auto-completar --",

        option_satellites:
            "GET /api/v1/space/satellites (Satélites AVL)",

        option_map:
            "GET /api/v1/space/map (Nodos Matriz Dispersa)",

        option_logs:
            "GET /api/v1/space/logs (Consola Auditoría)",

        option_buffer:
            "GET /api/v1/space/buffer (Mensajes Relay)",

        option_matrix_svg:
            "GET /api/v1/space/reports/matrix-svg (SVG Matriz)",

        option_avl_svg:
            "GET /api/v1/space/reports/avl-svg (SVG AVL)",

        label_url_endpoint: "URL del Endpoint API",
        label_usuario_rest: "Usuario REST (Opcional)",
        label_contrasena_rest: "Contraseña REST (Opcional)",
        btn_consultar_endpoint: "Consultar Endpoint",
        label_respuesta_json: "Respuesta JSON:",

        card_catalogo_satelites: "Catálogo de Satélites (Árbol AVL)",
        label_eliminar_satelite: "Eliminar satélite por ID",
        btn_eliminar: "Eliminar",

        th_id: "ID",
        th_nombre: "Nombre",
        th_ip: "IP",

        card_visualizacion_avl: "Visualización Árbol AVL",
        btn_refrescar_svg: "Refrescar SVG",

        card_insertar_nodo: "Insertar Nodo Manualmente",

        label_fila: "Fila (Y)",
        label_columna: "Columna (X)",
        label_id_nodo: "ID Nodo",
        label_ip_address: "IP Address",
        label_nombre: "Nombre",

        btn_insertar: "Insertar",

        card_operaciones_red: "Operaciones de Red",
        h6_trazar_ruta: "Trazar Ruta DFS/BFS",

        label_origen: "Origen ID",
        label_destino: "Destino ID",

        btn_trazar_ruta: "Trazar Ruta",
        btn_limpiar: "Limpiar",

        strong_ruta_encontrada: "Ruta encontrada:",

        card_mapa_fisico: "Mapa del Espacio Físico (Matriz Dispersa)",

        svg_placeholder:
            "Carga un XML o inserta nodos para visualizar la Matriz Dispersa",

        card_catalogo_nodos:
            "Nodos de Matriz Dispersa Activos",

        th_coordenadas: "Coordenadas (Y, X)",
        th_direccion_ip: "Dirección IP",

        card_enviar_mensaje: "Enviar Mensaje Relay",

        label_codigo_hex: "Código Hex",
        label_emisor: "Emisor ID",
        label_destino_ip: "Destino IP",
        label_prioridad: "Prioridad (1-5)",
        label_contenido: "Contenido",

        btn_enviar_local: "Encolar Local",
        btn_enviar_cross: "Enviar a Puerto Hermano",

        card_buffer_mensajes: "Buffer de Mensajes (ABB)",

        th_hex: "Hex",
        th_emisor: "Emisor",
        th_destino: "Destino",
        th_prioridad: "Prioridad",
        th_contenido: "Contenido",

        card_control_simulacion: "Control de Simulación",
        label_numero_ticks: "Número de Ticks",
        btn_avanzar: "Avanzar",

        label_tick_actual: "Tick Actual",
        label_despachados: "Despachados",
        label_pendientes: "Pendientes",

        card_mensajes_despachados: "Mensajes Despachados",

        placeholder_fila: "0",
        placeholder_columna: "0",
        placeholder_codigo_hex: "0xFF",
        placeholder_nombre: "Estación Tierra",
        placeholder_contenido: "Mensaje de prueba..."
    },

    en: {

        tab_carga: "XML Upload",
        tab_satelites: "Satellites",
        tab_espacio: "Physical Space",
        tab_buffer: "Buffer / Relay",
        tab_simulacion: "Simulation",

        card_carga_xml: "Bulk XML Configuration Upload",

        card_carga_xml_desc:
            "Select an XML file containing the constellation configuration. After loading, all data structures (AVL, Matrix, Buffer) will be populated.",

        label_archivo_xml: "XML File",
        btn_cargar: "Upload",

        card_consola_auditoria: "Audit Console",
        btn_limpiar_consola: "Clear",
        btn_refrescar_consola: "Refresh",

        card_cliente_rest: "HTTP Client (REST Consumer)",
        label_endpoints_rapidos: "Quick Endpoints (GET)",

        option_selecciona_endpoint:
            "-- Select an Endpoint --",

        option_satellites:
            "GET /api/v1/space/satellites (AVL Satellites)",

        option_map:
            "GET /api/v1/space/map (Sparse Matrix Nodes)",

        option_logs:
            "GET /api/v1/space/logs (Audit Console)",

        option_buffer:
            "GET /api/v1/space/buffer (Relay Messages)",

        option_matrix_svg:
            "GET /api/v1/space/reports/matrix-svg (Matrix SVG)",

        option_avl_svg:
            "GET /api/v1/space/reports/avl-svg (AVL SVG)",

        label_url_endpoint: "API Endpoint URL",
        label_usuario_rest: "REST User (Optional)",
        label_contrasena_rest: "REST Password (Optional)",
        btn_consultar_endpoint: "Query Endpoint",
        label_respuesta_json: "JSON Response:",

        card_catalogo_satelites: "Satellite Catalog (AVL Tree)",
        label_eliminar_satelite: "Delete Satellite by ID",
        btn_eliminar: "Delete",

        th_id: "ID",
        th_nombre: "Name",
        th_ip: "IP",

        card_visualizacion_avl: "AVL Tree Visualization",
        btn_refrescar_svg: "Refresh SVG",

        card_insertar_nodo: "Insert Node Manually",

        label_fila: "Row (Y)",
        label_columna: "Column (X)",
        label_id_nodo: "Node ID",
        label_ip_address: "IP Address",
        label_nombre: "Name",

        btn_insertar: "Insert",

        card_operaciones_red: "Network Operations",
        h6_trazar_ruta: "Trace DFS/BFS Route",

        label_origen: "Source ID",
        label_destino: "Destination ID",

        btn_trazar_ruta: "Trace Route",
        btn_limpiar: "Clear",

        strong_ruta_encontrada: "Route Found:",

        card_mapa_fisico: "Physical Space Map (Sparse Matrix)",

        svg_placeholder:
            "Load an XML or insert nodes to visualize the Sparse Matrix",

        card_catalogo_nodos:
            "Active Sparse Matrix Nodes",

        th_coordenadas: "Coordinates (Y, X)",
        th_direccion_ip: "IP Address",

        card_enviar_mensaje: "Send Relay Message",

        label_codigo_hex: "Hex Code",
        label_emisor: "Sender ID",
        label_destino_ip: "Destination IP",
        label_prioridad: "Priority (1-5)",
        label_contenido: "Content",

        btn_enviar_local: "Queue Locally",
        btn_enviar_cross: "Send to Sister Port",

        card_buffer_mensajes: "Message Buffer (BST)",

        th_hex: "Hex",
        th_emisor: "Sender",
        th_destino: "Destination",
        th_prioridad: "Priority",
        th_contenido: "Content",

        card_control_simulacion: "Simulation Control",
        label_numero_ticks: "Number of Ticks",
        btn_avanzar: "Advance",

        label_tick_actual: "Current Tick",
        label_despachados: "Dispatched",
        label_pendientes: "Pending",

        card_mensajes_despachados: "Dispatched Messages",

        placeholder_fila: "0",
        placeholder_columna: "0",
        placeholder_codigo_hex: "0xFF",
        placeholder_nombre: "Ground Station",
        placeholder_contenido: "Test message..."
    }
};

function cambiarIdioma(lang) {
    localStorage.setItem('orbitnet_lang', lang);

    document.querySelectorAll("[data-i18n]").forEach(el => {
        const key = el.dataset.i18n;

        if (translations[lang][key]) {
            el.innerHTML = translations[lang][key];
        }
    });

    document.querySelectorAll("[data-i18n-placeholder]").forEach(el => {
        const key = el.dataset.i18nPlaceholder;

        if (translations[lang][key]) {
            el.placeholder = translations[lang][key];
        }
    });
}

document.addEventListener('DOMContentLoaded', () => {
    const idioma = localStorage.getItem('orbitnet_lang') || 'es';
    cambiarIdioma(idioma);
});
```

---

# 31. `Resources/SharedResources.en.resx`

## Descripción

Archivo de recursos en inglés utilizado para la localización del sistema. Contiene textos de navegación, mensajes de carga, errores y etiquetas generales que pueden ser utilizados por las vistas MVC.

## Código

```xml
<?xml version="1.0" encoding="utf-8"?>

<root>

  <resheader name="resmimetype">
    <value>text/microsoft-resx</value>
  </resheader>

  <resheader name="version">
    <value>2.0</value>
  </resheader>

  <!-- Navigation -->

  <data name="Home" xml:space="preserve">
    <value>Home</value>
  </data>

  <data name="MassUpload" xml:space="preserve">
    <value>Mass Upload</value>
  </data>

  <data name="Simulation" xml:space="preserve">
    <value>Simulation</value>
  </data>

  <data name="Reports" xml:space="preserve">
    <value>Reports</value>
  </data>

  <data name="Privacy" xml:space="preserve">
    <value>Privacy</value>
  </data>

  <!-- Layout -->

  <data name="OrbitNetTitle" xml:space="preserve">
    <value>🛰️ OrbitNet-NetCore</value>
  </data>

  <data name="SelectLanguage" xml:space="preserve">
    <value>🌐 Language</value>
  </data>

  <data name="Spanish" xml:space="preserve">
    <value>🇪 Spanish</value>
  </data>

  <data name="English" xml:space="preserve">
    <value>🇬🇧 English</value>
  </data>

  <!-- Home -->

  <data name="Welcome" xml:space="preserve">
    <value>Welcome</value>
  </data>

  <data name="WelcomeMessage" xml:space="preserve">
    <value>Satellite Connection Monitoring and Simulation System</value>
  </data>

  <!-- Error -->

  <data name="ErrorTitle" xml:space="preserve">
    <value>Error</value>
  </data>

  <data name="ErrorHeading" xml:space="preserve">
    <value>Error.</value>
  </data>

  <data name="ErrorMessage" xml:space="preserve">
    <value>An error occurred while processing your request.</value>
  </data>

  <data name="TechnicalDetails" xml:space="preserve">
    <value>Technical Details</value>
  </data>

  <data name="RequestIdLabel" xml:space="preserve">
    <value>Request ID</value>
  </data>

  <data name="RequestIdHelp" xml:space="preserve">
    <value>This ID can be used for diagnostic purposes with the support team.</value>
  </data>

  <data name="BackToHome" xml:space="preserve">
    <value>🏠 Back to Home</value>
  </data>

  <data name="TryUploadAgain" xml:space="preserve">
    <value>📤 Try Upload Again</value>
  </data>

  <!-- Mass Upload -->

  <data name="UploadTitle" xml:space="preserve">
    <value>Mass Configuration Upload</value>
  </data>

  <data name="UploadDescription" xml:space="preserve">
    <value>Upload the satellite constellation configuration XML file</value>
  </data>

  <data name="XmlDataLabel" xml:space="preserve">
    <value>XML Content</value>
  </data>

  <data name="XmlDataPlaceholder" xml:space="preserve">
    <value>Paste the XML file content here...</value>
  </data>

  <data name="UploadButton" xml:space="preserve">
    <value>📥 Upload Configuration</value>
  </data>

  <data name="Success" xml:space="preserve">
    <value>Success</value>
  </data>

  <data name="Error" xml:space="preserve">
    <value>Error</value>
  </data>

  <data name="Loading" xml:space="preserve">
    <value>Loading...</value>
  </data>

</root>
```

---

# 32. `Resources/SharedResources.es.resx`

## Descripción

Archivo de recursos en español utilizado para la localización del sistema. Define textos de navegación, títulos, mensajes de error, etiquetas de carga masiva y mensajes generales de la interfaz.

## Código

```xml
<?xml version="1.0" encoding="utf-8"?>

<root>

  <resheader name="resmimetype">
    <value>text/microsoft-resx</value>
  </resheader>

  <resheader name="version">
    <value>2.0</value>
  </resheader>

  <!-- Navegación -->

  <data name="Home" xml:space="preserve">
    <value>Inicio</value>
  </data>

  <data name="MassUpload" xml:space="preserve">
    <value>Carga Masiva</value>
  </data>

  <data name="Simulation" xml:space="preserve">
    <value>Simulación</value>
  </data>

  <data name="Reports" xml:space="preserve">
    <value>Reportes</value>
  </data>

  <data name="Privacy" xml:space="preserve">
    <value>Privacidad</value>
  </data>

  <!-- Layout -->

  <data name="OrbitNetTitle" xml:space="preserve">
    <value>🛰️ OrbitNet-NetCore</value>
  </data>

  <data name="SelectLanguage" xml:space="preserve">
    <value>🌐 Idioma</value>
  </data>

  <data name="Spanish" xml:space="preserve">
    <value>🇪🇸 Español</value>
  </data>

  <data name="English" xml:space="preserve">
    <value>🇬🇧 English</value>
  </data>

  <!-- Home -->

  <data name="Welcome" xml:space="preserve">
    <value>Bienvenido</value>
  </data>

  <data name="WelcomeMessage" xml:space="preserve">
    <value>Sistema de Monitoreo y Simulación de Conexiones Satelitales</value>
  </data>

  <!-- Error -->

  <data name="ErrorTitle" xml:space="preserve">
    <value>Error</value>
  </data>

  <data name="ErrorHeading" xml:space="preserve">
    <value>Error.</value>
  </data>

  <data name="ErrorMessage" xml:space="preserve">
    <value>Ocurrió un error al procesar su solicitud.</value>
  </data>

  <data name="TechnicalDetails" xml:space="preserve">
    <value>Detalles Técnicos</value>
  </data>

  <data name="RequestIdLabel" xml:space="preserve">
    <value>ID de Solicitud</value>
  </data>

  <data name="RequestIdHelp" xml:space="preserve">
    <value>Este ID puede usarse para propósitos de diagnóstico con el equipo de soporte.</value>
  </data>

  <data name="BackToHome" xml:space="preserve">
    <value>🏠 Volver al Inicio</value>
  </data>

  <data name="TryUploadAgain" xml:space="preserve">
    <value>📤 Intentar Cargar Nuevamente</value>
  </data>

  <!-- Carga Masiva -->

  <data name="UploadTitle" xml:space="preserve">
    <value>Carga Masiva de Configuración</value>
  </data>

  <data name="UploadDescription" xml:space="preserve">
    <value>Cargue el archivo XML de configuración de la constelación satelital</value>
  </data>

  <data name="XmlDataLabel" xml:space="preserve">
    <value>Contenido XML</value>
  </data>

  <data name="XmlDataPlaceholder" xml:space="preserve">
    <value>Pegue aquí el contenido del archivo XML...</value>
  </data>

  <data name="UploadButton" xml:space="preserve">
    <value>📥 Cargar Configuración</value>
  </data>

  <data name="Success" xml:space="preserve">
    <value>Éxito</value>
  </data>

  <data name="Error" xml:space="preserve">
    <value>Error</value>
  </data>

  <data name="Loading" xml:space="preserve">
    <value>Cargando...</value>
  </data>

</root>
```
## Diagrama UML de Clases

El siguiente diagrama representa la arquitectura de clases implementada en el sistema OrbitNet. En él se muestran las principales clases desarrolladas para la lógica del simulador, las estructuras de datos manuales utilizadas y las relaciones de dependencia entre cada uno de los componentes que conforman el proyecto.

![Diagrama UML](img/uml_clases_orbitnet.svg)