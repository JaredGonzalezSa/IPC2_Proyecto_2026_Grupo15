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

    async function apiDelete(endpoint, customOptions = null) {
        const options = customOptions || { method: "DELETE" };
        const response = await fetch(`${apiBase}${endpoint}`, options);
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
                btnCargar.textContent = "Cargar";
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
    // CLIENTE REST HTTP
    // =============================================
    const btnConsultarRest = document.getElementById("btnConsultarRest");
    if (btnConsultarRest) {
        btnConsultarRest.addEventListener("click", async () => {
            const url = document.getElementById("restUrl").value.trim();
            const user = document.getElementById("restUser").value.trim();
            const pass = document.getElementById("restPass").value.trim();
            const resultBox = document.getElementById("restResult");
            
            if (!url) {
                resultBox.textContent = "Error: Ingrese una URL válida.";
                return;
            }

            resultBox.textContent = "Consultando...";
            try {
                const headers = { "Accept": "application/json" };
                if (user && pass) {
                    headers["Authorization"] = "Basic " + btoa(`${user}:${pass}`);
                }
                
                // Si la URL no empieza con http o /, asumimos ruta relativa
                let finalUrl = url;
                if (!url.startsWith("http") && !url.startsWith("/")) {
                    finalUrl = `/${url}`;
                }

                const response = await fetch(finalUrl, { headers });
                
                let data;
                try {
                    data = await response.json();
                } catch (e) {
                    data = await response.text();
                }

                if (response.ok) {
                    resultBox.textContent = typeof data === 'object' ? JSON.stringify(data, null, 2) : data;
                } else {
                    resultBox.textContent = `Error HTTP ${response.status}\n\n${typeof data === 'object' ? JSON.stringify(data, null, 2) : data}`;
                }
            } catch (err) {
                resultBox.textContent = `Fetch Error: ${err.message}`;
            }
        });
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
            const relayEmisor = document.getElementById("relayEmisor");
            tbody.innerHTML = "";
            relayEmisor.innerHTML = '<option value="">Seleccione Emisor...</option>';
            satelites.forEach(s => {
                const tr = document.createElement("tr");
                tr.innerHTML = `<td>${s.id}</td><td>${s.nombre}</td><td>${s.ip}</td>`;
                tbody.appendChild(tr);

                const opt = document.createElement("option");
                opt.value = s.id;
                opt.textContent = `${s.id} (${s.nombre})`;
                relayEmisor.appendChild(opt);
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
            
            const tbody = document.getElementById("tablaMatriz");
            const inputOrigen = document.getElementById("inputOrigenRuta");
            const inputDestino = document.getElementById("inputDestinoRuta");
            const relayDestIp = document.getElementById("relayDestIp");
            
            if (tbody) tbody.innerHTML = "";
            inputOrigen.innerHTML = '<option value="">Seleccione Origen...</option>';
            inputDestino.innerHTML = '<option value="">Seleccione Destino...</option>';
            relayDestIp.innerHTML = '<option value="">Seleccione IP Destino...</option>';
            
            nodos.forEach(n => {
                if (tbody) {
                    const tr = document.createElement("tr");
                    tr.innerHTML = `<td>(${n.row}, ${n.col})</td><td>${n.id}</td><td>${n.nombre}</td><td>${n.ipAddress}</td>`;
                    tbody.appendChild(tr);
                }
                
                const optStr = `${n.id} (${n.nombre})`;
                
                const optO = document.createElement("option");
                optO.value = n.id;
                optO.textContent = optStr;
                inputOrigen.appendChild(optO);
                
                const optD = document.createElement("option");
                optD.value = n.id;
                optD.textContent = optStr;
                inputDestino.appendChild(optD);
                
                const optIP = document.createElement("option");
                optIP.value = n.ipAddress;
                optIP.textContent = `${n.ipAddress} (${n.id})`;
                // Almacenamos el ID en un dataset por si necesitamos rutear despues
                optIP.dataset.id = n.id;
                relayDestIp.appendChild(optIP);
            });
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

    // Insercion Manual Matriz
    const btnInsertarNodo = document.getElementById("btnInsertarNodo");
    if (btnInsertarNodo) {
        btnInsertarNodo.addEventListener("click", async () => {
            const req = {
                row: parseInt(document.getElementById("inNodoRow").value),
                col: parseInt(document.getElementById("inNodoCol").value),
                id: document.getElementById("inNodoId").value.trim(),
                ip: document.getElementById("inNodoIp").value.trim(),
                nombre: document.getElementById("inNodoNombre").value.trim()
            };
            if (!req.id || !req.ip) {
                addLog("Faltan datos para insertar en matriz", "error");
                return;
            }
            try {
                const res = await apiPost("/matrix/node", req);
                addLog(res.message, "success");
                refreshMatrixSvg();
                fetchMapa();
                // Limpiar inputs
                document.getElementById("inNodoId").value = "";
                document.getElementById("inNodoIp").value = "";
                document.getElementById("inNodoNombre").value = "";
            } catch(err) {
                addLog(`Error al insertar: ${err.message || err.details}`, "error");
            }
        });
    }

    // Eliminacion Manual Matriz
    const btnEliminarNodo = document.getElementById("btnEliminarNodo");
    if (btnEliminarNodo) {
        btnEliminarNodo.addEventListener("click", async () => {
            const req = {
                row: parseInt(document.getElementById("delNodoRow").value),
                col: parseInt(document.getElementById("delNodoCol").value)
            };
            try {
                const res = await apiDelete(`/matrix/node`, {
                    method: "DELETE",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(req)
                });
                // apiDelete helper doesn't support body for DELETE, let's fix apiDelete first or use fetch directly
                addLog(res.message, "success");
                refreshMatrixSvg();
                fetchMapa();
            } catch(err) {
                addLog(`Error al eliminar: ${err.message || err.details}`, "error");
            }
        });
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
            const payload = getRelayPayload();
            const res = await apiPost("/relay", payload, auth);
            addLog(`Relay Local: ${res.message}`, "success");
            fetchBuffer();

            // Auto-routing
            const selectDestIp = document.getElementById("relayDestIp");
            const selectedOpt = selectDestIp.options[selectDestIp.selectedIndex];
            if (selectedOpt && selectedOpt.dataset.id) {
                const destinoId = selectedOpt.dataset.id;
                const origenId = payload.emisor_id;
                try {
                    const r = await apiPost("/route/trace", { origen_id: origenId, destino_id: destinoId });
                    addLog(`Ruta de mensaje trazada automáticamente en Matriz (${r.total_saltos} saltos).`, "info");
                    refreshMatrixSvg();
                    document.getElementById("rutaDetalle").textContent = `${r.ruta.map(x => x.id).join(" ➔ ")} (${r.total_saltos} saltos)`;
                    document.getElementById("rutaInfo").style.display = "block";
                } catch(e) {
                    addLog(`Mensaje encolado, pero ruta no graficada: ${e.details || e.message}`, "warn");
                }
            }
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
