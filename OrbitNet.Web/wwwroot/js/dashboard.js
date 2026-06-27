document.addEventListener("DOMContentLoaded", () => {
    // =============================================
    // TABS LOGIC
    // =============================================
    const tabs = document.querySelectorAll(".orbit-tab");
    const tabContents = document.querySelectorAll(".orbit-tab-content");

    tabs.forEach(tab => {
        tab.addEventListener("click", () => {
            // Remove active from all
            tabs.forEach(t => t.classList.remove("active"));
            tabContents.forEach(c => c.classList.remove("active"));
            
            // Add active to clicked
            tab.classList.add("active");
            const targetId = tab.getAttribute("data-tab");
            document.getElementById(targetId).classList.add("active");

            // Refresh specific data when tab is opened
            if (targetId === "tab-satelites") refreshAvlSvg();
            if (targetId === "tab-espacio") refreshMatrixSvg();
            if (targetId === "tab-buffer") fetchBuffer();
        });
    });

    // =============================================
    // GLOBAL STATE & API HELPERS
    // =============================================
    const apiBase = "/api/v1/space";

    async function apiGet(endpoint) {
        const response = await fetch(`${apiBase}${endpoint}`);
        return response.ok ? response.json() : Promise.reject(await response.json());
    }

    async function apiPost(endpoint, body = {}, authBase64 = null) {
        const headers = { "Content-Type": "application/json" };
        if (authBase64) headers["Authorization"] = `Basic ${authBase64}`;
        const response = await fetch(`${apiBase}${endpoint}`, {
            method: "POST",
            headers,
            body: JSON.stringify(body)
        });
        return response.ok ? response.json() : Promise.reject(await response.json());
    }

    async function apiDelete(endpoint) {
        const response = await fetch(`${apiBase}${endpoint}`, { method: "DELETE" });
        return response.ok ? response.json() : Promise.reject(await response.json());
    }

    function addLog(message, type = "info") {
        const consoleEl = document.getElementById("consolaLogs");
        const line = document.createElement("div");
        line.className = `log-${type}`;
        line.textContent = `[${new Date().toLocaleTimeString()}] ${message}`;
        consoleEl.appendChild(line);
        consoleEl.scrollTop = consoleEl.scrollHeight;
    }

    // =============================================
    // TAB 1: CARGA XML & LOGS
    // =============================================
    const btnCargar = document.getElementById("btnCargar");
    const xmlFile = document.getElementById("xmlFile");
    const btnLimpiarConsola = document.getElementById("btnLimpiarConsola");
    const btnRefrescarLogs = document.getElementById("btnRefrescarLogs");

    btnCargar.addEventListener("click", () => {
        const file = xmlFile.files[0];
        if (!file) {
            addLog("Error: Selecciona un archivo XML.", "error");
            return;
        }

        const reader = new FileReader();
        btnCargar.disabled = true;
        btnCargar.textContent = "Cargando...";

        reader.onload = async () => {
            try {
                const xmlText = reader.result;
                const result = await apiPost("/config", { xml_data: xmlText });
                addLog(`Éxito: ${result.message}`, "success");
                document.getElementById("statusIndicator").innerHTML = `<span class="orbit-dot connected"></span> Conectado`;
                
                // Fetch all data
                await fetchSatelites();
                await fetchMapa();
                await fetchBuffer();
                await refreshAvlSvg();
                await refreshMatrixSvg();
                await fetchLogs();

            } catch (err) {
                addLog(`Error: ${err.details || err.message || 'Error desconocido'}`, "error");
            } finally {
                btnCargar.disabled = false;
                btnCargar.textContent = "📤 Cargar";
            }
        };
        reader.readAsText(file);
    });

    btnLimpiarConsola.addEventListener("click", () => {
        document.getElementById("consolaLogs").innerHTML = "";
    });

    btnRefrescarLogs.addEventListener("click", fetchLogs);

    async function fetchLogs() {
        try {
            const logs = await apiGet("/logs");
            const consoleEl = document.getElementById("consolaLogs");
            consoleEl.innerHTML = "";
            logs.forEach(log => {
                let typeClass = "info";
                if (log.tipo === "INFO") typeClass = "info";
                if (log.tipo === "WARN") typeClass = "warn";
                if (log.tipo === "ERROR" || log.tipo === "FAIL") typeClass = "error";
                if (log.tipo === "TICK") typeClass = "tick";

                const line = document.createElement("div");
                line.className = `log-${typeClass}`;
                line.textContent = `${log.timestamp} | ${log.tipo} | ${log.mensaje}`;
                consoleEl.appendChild(line);
            });
            consoleEl.scrollTop = consoleEl.scrollHeight;
        } catch (err) {
            addLog("Error al obtener logs.", "error");
        }
    }

    // =============================================
    // TAB 2: SATELITES (AVL)
    // =============================================
    const btnDeleteSat = document.getElementById("btnDeleteSat");
    const inputDeleteSat = document.getElementById("inputDeleteSat");

    async function fetchSatelites() {
        try {
            const satelites = await apiGet("/satellites");
            const tbody = document.getElementById("tablaSatelites");
            tbody.innerHTML = "";
            satelites.forEach(s => {
                const tr = document.createElement("tr");
                tr.innerHTML = `<td>${s.id}</td><td>${s.nombre}</td><td>${s.ip}</td>`;
                tbody.appendChild(tr);
            });
            document.getElementById("satelitesCount").textContent = `Total de satélites: ${satelites.length}`;
        } catch (err) {
            console.error(err);
        }
    }

    btnDeleteSat.addEventListener("click", async () => {
        const id = inputDeleteSat.value.trim();
        if (!id) return;
        try {
            const res = await apiDelete(`/satellite/${id}`);
            addLog(`Satélite eliminado: ${res.message}`, "success");
            fetchSatelites();
            refreshAvlSvg();
            inputDeleteSat.value = "";
        } catch (err) {
            addLog(`Error al eliminar: ${err.message}`, "error");
        }
    });

    document.getElementById("btnRefreshAvl").addEventListener("click", refreshAvlSvg);

    async function refreshAvlSvg() {
        try {
            const res = await apiGet("/reports/avl-svg");
            document.getElementById("svgArbol").innerHTML = res.svg;
        } catch (err) {
            document.getElementById("svgArbol").innerHTML = `<div class="orbit-svg-placeholder">Error al cargar SVG</div>`;
        }
    }

    // =============================================
    // TAB 3: ESPACIO FISICO (Matriz)
    // =============================================
    const btnTrazarRuta = document.getElementById("btnTrazarRuta");
    const btnLimpiarRuta = document.getElementById("btnLimpiarRuta");
    const inputOrigen = document.getElementById("inputOrigenRuta");
    const inputDestino = document.getElementById("inputDestinoRuta");

    async function fetchMapa() {
        try {
            const nodos = await apiGet("/map");
            document.getElementById("mapNodesCount").textContent = `Nodos totales en matriz: ${nodos.length}`;
        } catch(err) {
            console.error(err);
        }
    }

    async function refreshMatrixSvg() {
        try {
            const res = await apiGet("/reports/matrix-svg");
            document.getElementById("svgMatriz").innerHTML = res.svg;
        } catch (err) {
            document.getElementById("svgMatriz").innerHTML = `<div class="orbit-svg-placeholder">Error al cargar SVG</div>`;
        }
    }

    btnTrazarRuta.addEventListener("click", async () => {
        const o = inputOrigen.value.trim();
        const d = inputDestino.value.trim();
        if(!o || !d) {
            addLog("Ingrese origen y destino", "error");
            return;
        }
        try {
            const res = await apiPost("/route/trace", { origen_id: o, destino_id: d });
            const pathStr = res.ruta.map(r => r.id).join(" ➔ ");
            document.getElementById("rutaDetalle").textContent = `${pathStr} (${res.total_saltos} saltos)`;
            document.getElementById("rutaInfo").style.display = "block";
            refreshMatrixSvg();
        } catch(err) {
            addLog(`Ruta error: ${err.message || err.details}`, "error");
            document.getElementById("rutaInfo").style.display = "none";
        }
    });

    btnLimpiarRuta.addEventListener("click", async () => {
        try {
            await apiDelete("/route");
            document.getElementById("rutaInfo").style.display = "none";
            inputOrigen.value = "";
            inputDestino.value = "";
            refreshMatrixSvg();
        } catch(err) {
            console.error(err);
        }
    });

    // =============================================
    // TAB 4: BUFFER / RELAY
    // =============================================
    async function fetchBuffer() {
        try {
            const msgs = await apiGet("/buffer");
            const tbody = document.getElementById("tablaBuffer");
            tbody.innerHTML = "";
            msgs.forEach(m => {
                const tr = document.createElement("tr");
                tr.innerHTML = `
                    <td>${m.hex_code}</td>
                    <td>${m.emisor_id}</td>
                    <td>${m.dest_ip}</td>
                    <td><span class="orbit-badge orbit-badge-${m.priority >= 4 ? 'danger' : (m.priority >= 3 ? 'warning' : 'info')}">P${m.priority}</span></td>
                    <td>${m.content}</td>
                `;
                tbody.appendChild(tr);
            });
            document.getElementById("bufferCount").textContent = `Mensajes pendientes: ${msgs.length}`;
            document.getElementById("pendientesDisplay").textContent = msgs.length;
        } catch(err) {
            console.error(err);
        }
    }

    function getRelayPayload() {
        return {
            codigo_hex: document.getElementById("relayHex").value || "0xFF",
            emisor_id: document.getElementById("relayEmisor").value,
            destino_ip: document.getElementById("relayDestIp").value,
            prioridad: parseInt(document.getElementById("relayPrioridad").value) || 3,
            contenido: document.getElementById("relayContenido").value,
            satelite_destino_id: ""
        };
    }

    document.getElementById("btnEnviarRelayLocal").addEventListener("click", async () => {
        try {
            const auth = btoa("orbitnet_admin:USAC_ECYS_2026");
            const res = await apiPost("/relay", getRelayPayload(), auth);
            addLog(`Relay Local: ${res.message}`, "success");
            fetchBuffer();
        } catch(err) {
            addLog(`Error Relay Local: ${err.details || err.status}`, "error");
        }
    });

    document.getElementById("btnEnviarRelayCross").addEventListener("click", async () => {
        try {
            const res = await apiPost("/relay/send", getRelayPayload());
            addLog(`Relay Cross: ${res.message}`, "success");
        } catch(err) {
            addLog(`Error Relay Cross: ${err.details || err.status}`, "error");
        }
    });

    // =============================================
    // TAB 5: SIMULACION
    // =============================================
    const btnAvanzar = document.getElementById("btnAvanzar");
    const inputTicks = document.getElementById("inputTicks");

    btnAvanzar.addEventListener("click", async () => {
        const t = parseInt(inputTicks.value) || 1;
        try {
            const res = await apiPost("/simulation/step", { ticks: t });
            
            document.getElementById("tickActualDisplay").textContent = res.tick_actual;
            
            let currentDesp = parseInt(document.getElementById("despachadosDisplay").textContent) || 0;
            document.getElementById("despachadosDisplay").textContent = currentDesp + res.mensajes_despachados;
            
            document.getElementById("pendientesDisplay").textContent = res.buffer_pendiente;

            const tbody = document.getElementById("tablaDespachados");
            res.despachados.forEach(m => {
                const tr = document.createElement("tr");
                tr.innerHTML = `
                    <td>${m.hex_code}</td>
                    <td>${m.emisor_id}</td>
                    <td>${m.dest_ip}</td>
                    <td><span class="orbit-badge orbit-badge-${m.priority >= 4 ? 'danger' : (m.priority >= 3 ? 'warning' : 'info')}">P${m.priority}</span></td>
                    <td>${m.content}</td>
                `;
                tbody.insertBefore(tr, tbody.firstChild);
            });

            addLog(`Simulación avanzada ${res.ticks_solicitados} tick(s). Despachados: ${res.mensajes_despachados}.`, "info");
            fetchBuffer();
            fetchLogs(); // To get the TICK logs
            refreshAvlSvg(); // AVL changes visually based on buffer contents

        } catch(err) {
            addLog(`Error Simulación: ${err.details || err.status}`, "error");
        }
    });

    // Initial fetch logs
    fetchLogs();
});
