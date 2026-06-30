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

        card_catalogo_satelites:
            "Satellite Catalog (AVL Tree)",

        label_eliminar_satelite:
            "Delete Satellite by ID",

        btn_eliminar: "Delete",

        th_id: "ID",
        th_nombre: "Name",
        th_ip: "IP",

        card_visualizacion_avl:
            "AVL Tree Visualization",

        btn_refrescar_svg: "Refresh SVG",

        card_insertar_nodo:
            "Insert Node Manually",

        label_fila: "Row (Y)",
        label_columna: "Column (X)",
        label_id_nodo: "Node ID",
        label_ip_address: "IP Address",
        label_nombre: "Name",

        btn_insertar: "Insert",

        card_operaciones_red:
            "Network Operations",

        h6_trazar_ruta:
            "Trace DFS/BFS Route",

        label_origen: "Source ID",
        label_destino: "Destination ID",

        btn_trazar_ruta: "Trace Route",

        btn_limpiar: "Clear",

        strong_ruta_encontrada:
            "Route Found:",

        card_mapa_fisico:
            "Physical Space Map (Sparse Matrix)",

        svg_placeholder:
            "Load an XML or insert nodes to visualize the Sparse Matrix",

        card_catalogo_nodos:
            "Active Sparse Matrix Nodes",

        th_coordenadas:
            "Coordinates (Y, X)",

        th_direccion_ip:
            "IP Address",

        card_enviar_mensaje:
            "Send Relay Message",

        label_codigo_hex:
            "Hex Code",

        label_emisor:
            "Sender ID",

        label_destino_ip:
            "Destination IP",

        label_prioridad:
            "Priority (1-5)",

        label_contenido:
            "Content",

        btn_enviar_local:
            "Queue Locally",

        btn_enviar_cross:
            "Send to Sister Port",

        card_buffer_mensajes:
            "Message Buffer (BST)",

        th_hex: "Hex",
        th_emisor: "Sender",
        th_destino: "Destination",
        th_prioridad: "Priority",
        th_contenido: "Content",

        card_control_simulacion:
            "Simulation Control",

        label_numero_ticks:
            "Number of Ticks",

        btn_avanzar:
            "Advance",

        label_tick_actual:
            "Current Tick",

        label_despachados:
            "Dispatched",

        label_pendientes:
            "Pending",

        card_mensajes_despachados:
            "Dispatched Messages",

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