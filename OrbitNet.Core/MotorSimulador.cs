using System;
using System.Globalization;
using System.Xml;

namespace OrbitNet.Core
{
    public class MotorSimulador
    {
        //Buffer temporal  
        public ListaSatelites SatelitesEcuatorialesCargados { get; private set; }
        public ListaSatelites SatelitesPolaresCargados { get; private set; }
        public ListaAntenas AntenasCargadas { get; private set; }
        
        public string UltimoCodigoError { get; private set; }
        public string UltimoDetalleError { get; private set; }

        // Consola de Auditoria
        public ListaLogs ConsolaAuditoria { get; private set; }

        //Estructura de datos  
        public ArbolAVLSatelites CatalogoSatelites { get; private set; }
        public MatrizDispersa EspacioFisico { get; private set; }
        public BufferMensajesAbb BufferRelay { get; private set; }

        // Contador global de ticks de simulación
        public int TickActual { get; private set; }

        public MotorSimulador()
        {
            // Instanciación del Buffer 
            SatelitesEcuatorialesCargados = new ListaSatelites();
            SatelitesPolaresCargados = new ListaSatelites();
            AntenasCargadas = new ListaAntenas();
            
            ConsolaAuditoria = new ListaLogs();
            
            UltimoCodigoError = string.Empty;
            UltimoDetalleError = string.Empty;

            // Inicialización de las estructuas  
            CatalogoSatelites = new ArbolAVLSatelites();
            EspacioFisico = new MatrizDispersa();
            BufferRelay = new BufferMensajesAbb();
            Enrutador = new EnrutadorOrtogonal();
            TickActual = 0;
        }

        public void LimpiarEstructuras()
        {
            // Resetea las estructuras principales, previniendo leaks de memoria
            CatalogoSatelites = new ArbolAVLSatelites();
            EspacioFisico = new MatrizDispersa();
            BufferRelay = new BufferMensajesAbb();
            ConsolaAuditoria.Limpiar();
        }

        public bool EjecutarCargaMasiva(string xmlData)
        {
            if (string.IsNullOrWhiteSpace(xmlData))
            {
                EstablecerError("EMPTY_XML", "El contenido XML no puede estar vacío.");
                return false;
            }

            LimpiarError();

            ConfiguracionParser parser = new ConfiguracionParser();
            XmlNodeList?[] listasNodos;

            try
            {
                listasNodos = parser.ExtraerNodos(xmlData);
            }
            catch (XmlException ex)
            {
                EstablecerError("INVALID_XML", $"XML mal formado: {ex.Message}");
                return false;
            }
            catch (ArgumentException ex)
            {
                EstablecerError("EMPTY_XML", ex.Message);
                return false;
            }

            if (listasNodos.Length < 3)
            {
                EstablecerError("INVALID_STRUCTURE", "La configuración XML no contiene las secciones requeridas.");
                return false;
            }

            XmlNodeList? satelitesEcuatoriales = listasNodos[0];
            XmlNodeList? satelitesPolares = listasNodos[1];
            XmlNodeList? antenas = listasNodos[2];

            HashSet<(int, int)> coordsUsadas = new HashSet<(int, int)>();

            // Validación Transaccional Atómica (Rechazo total si hay 1 error)
            if (!ValidarSatelitesEcuatoriales(satelitesEcuatoriales, coordsUsadas) || 
                !ValidarSatelitesPolares(satelitesPolares) || 
                !ValidarAntenas(antenas, coordsUsadas))
            {
                return false;
            }

            // Llenado del buffer de seguridad con las listas manuales
            SatelitesEcuatorialesCargados = InstanciarSatelites(satelitesEcuatoriales);
            SatelitesPolaresCargados = InstanciarSatelites(satelitesPolares);
            AntenasCargadas = InstanciarAntenas(antenas);

            //Insercion en estructuras de datos (AVL y Matriz Dispersa)
            CargarEnEstructuras();

            return true;
        }

        // Ruta activa para destaque visual en el diagrama de la matriz
        public NodoMatriz[]? RutaActiva { get; set; }

        // Enrutador ortogonal (DFS) para calcular rutas en la matriz
        public EnrutadorOrtogonal Enrutador { get; private set; }

        /// <summary>
        /// Calcula la ruta entre dos nodos de la Matriz Dispersa usando DFS ortogonal.
        /// Almacena el resultado en RutaActiva para visualización.
        /// </summary>
        public NodoMatriz[] TrazarRuta(string origenId, string destinoId)
        {
            NodoMatriz[] ruta = Enrutador.CalcularRuta(EspacioFisico, origenId, destinoId);
            RutaActiva = ruta.Length > 0 ? ruta : null;

            if (ruta.Length > 0)
            {
                ConsolaAuditoria.Registrar("INFO",
                    $"Ruta trazada: {origenId} → {destinoId} ({ruta.Length} saltos).");
            }
            else
            {
                ConsolaAuditoria.Registrar("WARN",
                    $"No se encontró ruta entre {origenId} y {destinoId}.");
            }

            return ruta;
        }

        /// <summary>
        /// Limpia la ruta activa actual.
        /// </summary>
        public void LimpiarRuta()
        {
            RutaActiva = null;
            ConsolaAuditoria.Registrar("INFO", "Ruta activa limpiada.");
        }

        /// <summary>
        /// Avanza la simulación N ticks. En cada tick, extrae el mensaje de
        /// máxima prioridad del BufferRelay y lo despacha, registrando en logs.
        /// Retorna un arreglo con los mensajes despachados.
        /// </summary>
        public AbbNode[] AvanzarSimulacion(int ticks)
        {
            if (ticks <= 0)
            {
                ConsolaAuditoria.Registrar("WARN", "El número de ticks debe ser mayor a 0.");
                return new AbbNode[0];
            }

            // Determinar cuántos mensajes realmente podemos despachar
            int disponibles = BufferRelay.Count;
            int aDespachar = ticks < disponibles ? ticks : disponibles;

            AbbNode[] despachados = new AbbNode[aDespachar];

            for (int i = 0; i < aDespachar; i++)
            {
                AbbNode? paquete = BufferRelay.Dequeue();
                if (paquete == null) break;

                TickActual++;
                despachados[i] = paquete;

                ConsolaAuditoria.Registrar("TICK",
                    $"[Tick {TickActual}] Despachado: {paquete.HexCode} | " +
                    $"Emisor: {paquete.EmisorId} → Destino: {paquete.DestIp} | " +
                    $"Prioridad: {paquete.Priority} | Contenido: {paquete.Content}");
            }

            // Si se pidieron más ticks de los que había mensajes
            if (ticks > disponibles)
            {
                int ticksVacios = ticks - disponibles;
                for (int i = 0; i < ticksVacios; i++)
                {
                    TickActual++;
                    ConsolaAuditoria.Registrar("TICK",
                        $"[Tick {TickActual}] Buffer vacío — sin mensajes para despachar.");
                }
            }

            ConsolaAuditoria.Registrar("INFO",
                $"Simulación avanzada {ticks} tick(s). Despachados: {aDespachar}. " +
                $"Pendientes en buffer: {BufferRelay.Count}.");

            return despachados;
        }

        //Dispersion de datos 
        private void CargarEnEstructuras()
        {
            LimpiarEstructuras(); // Purgamos TDAs antes de llenarlos

            // 1. Llenar el Catálogo (Árbol AVL) y la Matriz con satélites Ecuatoriales
            //    Ecuatoriales van a Fila = 0, Columna = últimos 4 dígitos del ID
            NodoSatelite? actualEcu = SatelitesEcuatorialesCargados.Primero;
            while (actualEcu != null)
            {
                CatalogoSatelites.Insertar(actualEcu.Datos);

                // Derivar columna del ID (ej: SAT-ECU-0001 -> columna 1)
                int columna = 0;
                string idStr = actualEcu.Datos.Id;
                if (idStr.Length >= 4)
                {
                    int.TryParse(idStr.Substring(idStr.Length - 4), out columna);
                }

                EspacioFisico.Insertar(
                    0, columna,
                    actualEcu.Datos.Id,
                    actualEcu.Datos.Nombre,
                    actualEcu.Datos.Ip);

                actualEcu = actualEcu.Siguiente;
            }

            // 2. Llenar el Catálogo con los satélites Polares
            NodoSatelite? actualPol = SatelitesPolaresCargados.Primero;
            while (actualPol != null)
            {
                CatalogoSatelites.Insertar(actualPol.Datos);
                actualPol = actualPol.Siguiente;
            }

            // 3. Llenar el Espacio Físico (Matriz Dispersa) con las Antenas Terrestres
            //    Fila = Round(Latitud), Columna = Round(Longitud)
            NodoAntena? actualAnt = AntenasCargadas.Primero;
            while (actualAnt != null)
            {
                string[] coords = actualAnt.Datos.Coordenadas.Split(',');
                if (coords.Length == 2 && 
                    double.TryParse(coords[0], CultureInfo.InvariantCulture, out double lat) && 
                    double.TryParse(coords[1], CultureInfo.InvariantCulture, out double lon))
                {
                    int fila = (int)Math.Round(lat);
                    int columna = (int)Math.Round(lon);

                    EspacioFisico.Insertar(
                        fila, columna,
                        actualAnt.Datos.Id,
                        actualAnt.Datos.Nombre,
                        actualAnt.Datos.IpNodo);
                }
                actualAnt = actualAnt.Siguiente;
            }
        }

        private void EstablecerError(string codigo, string detalle)
        {
            UltimoCodigoError = codigo;
            UltimoDetalleError = detalle;
            ConsolaAuditoria.Registrar("ERROR", $"[{codigo}] {detalle}");
        }

        private void LimpiarError()
        {
            UltimoCodigoError = string.Empty;
            UltimoDetalleError = string.Empty;
        }

        private ListaSatelites InstanciarSatelites(XmlNodeList? nodos)
        {
            ListaSatelites lista = new ListaSatelites();
            if (nodos == null) return lista;

            foreach (XmlNode? nodo in nodos)
            {
                if (nodo == null) continue;

                Satelite nuevoSatelite = new Satelite();
                nuevoSatelite.Id = nodo.Attributes?["id"]?.Value ?? "";
                nuevoSatelite.Nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";

                XmlNode? ipNodo = nodo.SelectSingleNode("enlace_ip");
                if (ipNodo != null) nuevoSatelite.Ip = ipNodo.InnerText;

                XmlNode? frecNodo = nodo.SelectSingleNode("frecuencia");
                if (frecNodo != null)
                {
                    nuevoSatelite.Frecuencia = double.Parse(frecNodo.InnerText, CultureInfo.InvariantCulture);
                }

                lista.InsertarAlFinal(nuevoSatelite);
            }

            return lista;
        }

        private ListaAntenas InstanciarAntenas(XmlNodeList? nodos)
        {
            ListaAntenas lista = new ListaAntenas();
            if (nodos == null) return lista;

            foreach (XmlNode? nodo in nodos)
            {
                if (nodo == null) continue;

                Antena nuevaAntena = new Antena();
                nuevaAntena.Id = nodo.Attributes?["id"]?.Value ?? "";
                nuevaAntena.Nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                nuevaAntena.Coordenadas = nodo.SelectSingleNode("coordenadas")?.InnerText ?? "";
                nuevaAntena.IpNodo = nodo.SelectSingleNode("ip_nodo")?.InnerText ?? "";

                lista.InsertarAlFinal(nuevaAntena);
            }

            return lista;
        }

        private bool ValidarSatelitesEcuatoriales(XmlNodeList? nodos, HashSet<(int, int)> coordsUsadas)
        {
            if (nodos == null) return false;

            foreach (XmlNode? nodo in nodos)
            {
                if (nodo == null) continue;

                string id = nodo.Attributes?["id"]?.Value ?? "";
                string nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                string ip = nodo.SelectSingleNode("enlace_ip")?.InnerText ?? "";

                if (!RegexValidator.ValidarIdSatelite(id))
                {
                    EstablecerError("INVALID_SATELLITE_ID", $"ID de satélite ecuatorial inválido: '{id}'.");
                    return false;
                }

                int columna = 0;
                if (id.Length >= 4)
                {
                    int.TryParse(id.Substring(id.Length - 4), out columna);
                }

                if (coordsUsadas.Contains((0, columna)))
                {
                    EstablecerError("MATRIX_COLLISION", $"Colisión detectada: ya existe un nodo en la coordenada (0, {columna}) correspondiente al satélite '{id}'.");
                    return false;
                }
                coordsUsadas.Add((0, columna));

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    EstablecerError("INVALID_SATELLITE_NAME", $"El satélite ecuatorial '{id}' no tiene nombre.");
                    return false;
                }

                if (!RegexValidator.ValidarIPv4(ip))
                {
                    EstablecerError("INVALID_IPV4", $"La IP del satélite ecuatorial '{id}' es inválida: '{ip}'.");
                    return false;
                }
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

                if (!RegexValidator.ValidarIdSatelite(id))
                {
                    EstablecerError("INVALID_SATELLITE_ID", $"ID de satélite polar inválido: '{id}'.");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    EstablecerError("INVALID_SATELLITE_NAME", $"El satélite polar '{id}' no tiene nombre.");
                    return false;
                }

                if (!double.TryParse(frecuenciaTexto, CultureInfo.InvariantCulture, out _))
                {
                    EstablecerError("INVALID_FREQUENCY", $"La frecuencia del satélite polar '{id}' es inválida: '{frecuenciaTexto}'.");
                    return false;
                }
            }

            return true;
        }

        private bool ValidarAntenas(XmlNodeList? nodos, HashSet<(int, int)> coordsUsadas)
        {
            if (nodos == null) return false;

            foreach (XmlNode? nodo in nodos)
            {
                if (nodo == null) continue;

                string id = nodo.Attributes?["id"]?.Value ?? "";
                string nombre = nodo.SelectSingleNode("nombre")?.InnerText ?? "";
                string coordenadas = nodo.SelectSingleNode("coordenadas")?.InnerText ?? "";
                string ipNodo = nodo.SelectSingleNode("ip_nodo")?.InnerText ?? "";

                if (string.IsNullOrWhiteSpace(id))
                {
                    EstablecerError("INVALID_ANTENNA_ID", "Se encontró una antena sin identificador.");
                    return false;
                }

                if (!RegexValidator.ValidarIdAntena(id))
                {
                    EstablecerError("INVALID_ANTENNA_ID", $"El ID de la antena '{id}' no cumple con el formato (Ej: ANT-GTM-4010).");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    EstablecerError("INVALID_ANTENNA_NAME", $"La antena '{id}' no tiene nombre.");
                    return false;
                }

                if (!RegexValidator.ValidarCoordenadas(coordenadas))
                {
                    EstablecerError("INVALID_COORDINATES", $"Las coordenadas de la antena '{id}' son inválidas: '{coordenadas}'.");
                    return false;
                }

                string[] coordsArr = coordenadas.Split(',');
                if (coordsArr.Length == 2 && 
                    double.TryParse(coordsArr[0], CultureInfo.InvariantCulture, out double lat) && 
                    double.TryParse(coordsArr[1], CultureInfo.InvariantCulture, out double lon))
                {
                    int fila = (int)Math.Round(lat);
                    int col = (int)Math.Round(lon);

                    if (coordsUsadas.Contains((fila, col)))
                    {
                        EstablecerError("MATRIX_COLLISION", $"Colisión detectada: ya existe un nodo en las coordenadas ({fila}, {col}) para la antena '{id}'.");
                        return false;
                    }
                    coordsUsadas.Add((fila, col));
                }

                if (!RegexValidator.ValidarIPv4(ipNodo))
                {
                    EstablecerError("INVALID_IPV4", $"La IP de la antena '{id}' es inválida: '{ipNodo}'.");
                    return false;
                }
            }

            return true;
        }
        public bool RecibirMensajeRelay(
        string codigoHex,
        string emisorId,
        string destinoIp,
        int prioridad,
        string contenido)
        {
            if (string.IsNullOrWhiteSpace(codigoHex))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(emisorId))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(destinoIp))
            {
                return false;
            }

            if (prioridad < 1 || prioridad > 5)
            {
                return false;
            }

            AbbNode paquete = new AbbNode(
                codigoHex,
                emisorId,
                destinoIp,
                prioridad,
                contenido
            );

            BufferRelay.Enqueue(paquete);

            ConsolaAuditoria.Registrar(
                "INFO",
                $"Mensaje relay recibido desde {emisorId} hacia {destinoIp} con prioridad {prioridad}."
            );

            return true;
        }
    }
}

