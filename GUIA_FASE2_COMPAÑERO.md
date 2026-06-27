# 📋 Guía Fase 2 — API REST y Multi-Puerto (TKT-009 y TKT-010)

**Asignado a:** [Nombre del compañero]  
**Fecha límite:** 27 de junio, 2026  
**Estado:** Pendiente  

---

## 🔧 Requisitos Previos

Antes de empezar, asegúrate de tener:

1. **Git** instalado y configurado con tu cuenta GitHub.
2. **SDK .NET 10** instalado (`dotnet --version` debe mostrar `10.x.x`).
3. El repositorio clonado y actualizado:
   ```powershell
   cd C:\OrbiNet-NetCore-and-repo\OrbitNet-NetCore
   git checkout develop
   git pull origin develop
   ```
4. Verificar que el proyecto compila limpio:
   ```powershell
   dotnet build
   dotnet test
   ```
   Debes ver **19 tests pasando, 0 errores**.

---

## 📂 Estructura de Archivos que Vas a Modificar

```
OrbitNet.Web/
├── Controllers/
│   └── SpaceController.cs      ← MODIFICAR (corregir ruta relay, agregar endpoints)
├── Models/
│   ├── SpaceConfigRequest.cs   ← MODIFICAR (corregir JSON property name)
│   ├── RelayMessageRequest.cs  ← MODIFICAR (agregar JSON property names)
│   ├── MapNodeResponse.cs      ← YA LISTO (no tocar)
│   ├── SimulationStepRequest.cs ← CREAR NUEVO
│   └── RouteTraceRequest.cs    ← CREAR NUEVO
├── Security/
│   └── BasicAuthorizeAttribute.cs ← MODIFICAR (retornar JSON en 401)
├── Services/
│   └── RelayClientService.cs   ← MODIFICAR (actualizar URL de destino)
├── Properties/
│   └── launchSettings.json     ← MODIFICAR (agregar perfiles multi-puerto)
└── Program.cs                  ← MODIFICAR (agregar CORS)
```

---

# 🎫 TKT-009 — Corregir y Completar Endpoints REST

## Paso 0: Crear la rama

```powershell
git checkout develop
git pull origin develop
git checkout -b feature/TKT-009-endpoints-rest
```

---

## Paso 1: Corregir JSON property names en los modelos

La rúbrica exige que los campos JSON usen `snake_case`. Actualmente los modelos usan `PascalCase` lo que genera JSON con nombres como `CodigoHex` en vez de `codigo_hex`.

### Archivo: `OrbitNet.Web/Models/SpaceConfigRequest.cs`

**Cambiar** la propiedad `xmlData` → `xml_data`:

```csharp
using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class SpaceConfigRequest
{
    [JsonPropertyName("xml_data")]
    public string XmlData { get; set; } = string.Empty;
}
```

### Archivo: `OrbitNet.Web/Models/RelayMessageRequest.cs`

**Agregar** atributos `[JsonPropertyName]` a todas las propiedades:

```csharp
using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class RelayMessageRequest
{
    [JsonPropertyName("codigo_hex")]
    public string CodigoHex { get; set; } = "";

    [JsonPropertyName("emisor_id")]
    public string EmisorId { get; set; } = "";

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

### Cómo probar:
```powershell
dotnet build
```
Debe compilar sin errores. Si cambiaste `xmlData` a `xml_data`, asegúrate de que cuando pruebes la carga XML, envíes el JSON con el campo `xml_data`:

```json
{
  "xml_data": "<?xml version=\"1.0\"?>..."
}
```

---

## Paso 2: Crear los modelos de request nuevos

### Archivo NUEVO: `OrbitNet.Web/Models/SimulationStepRequest.cs`

```csharp
using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class SimulationStepRequest
{
    [JsonPropertyName("ticks")]
    public int Ticks { get; set; }
}
```

### Archivo NUEVO: `OrbitNet.Web/Models/RouteTraceRequest.cs`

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

### Cómo probar:
```powershell
dotnet build
```
Solo verifica que compile. Estos modelos se usarán en el siguiente paso.

---

## Paso 3: Corregir la ruta del endpoint relay y agregar endpoints nuevos

### Archivo: `OrbitNet.Web/Controllers/SpaceController.cs`

Hay 4 cosas que hacer en este archivo:

### 3.1 — Corregir la ruta del relay recibido

**PROBLEMA ACTUAL (línea 127):**
```csharp
[HttpPost("/api/v1/relay")]   // ← Ruta absoluta INCORRECTA
```

**CORRECCIÓN:**
```csharp
[HttpPost("relay")]           // ← Ruta relativa (ya hereda /api/v1/space del controller)
```

> ⚠️ Esto es importante porque la ruta actual `/api/v1/relay` ignora el prefijo `api/v1/space` del controller. Con este cambio, la URL final será `POST /api/v1/space/relay`, que es lo correcto.

**TAMBIÉN** debes actualizar la URL en la respuesta Created (línea 157):
```csharp
return Created("/api/v1/space/relay", new { ... });
```

### 3.2 — Agregar endpoint de simulación (ticks)

Agrega este método **después del método `EnviarRelay`** (después de la línea 194):

```csharp
    /// <summary>
    /// Avanza la simulación N ticks. Cada tick despacha el mensaje de máxima prioridad.
    /// POST /api/v1/space/simulation/step
    /// </summary>
    [HttpPost("simulation/step")]
    public IActionResult AvanzarSimulacion([FromBody] SimulationStepRequest? request)
    {
        if (request == null || request.Ticks <= 0)
        {
            return BadRequest(new
            {
                status = "Error",
                details = "Debe enviar un número de ticks mayor a 0."
            });
        }

        AbbNode[] despachados = _motor.AvanzarSimulacion(request.Ticks);

        // Construir arreglo de respuesta
        object[] resultados = new object[despachados.Length];
        for (int i = 0; i < despachados.Length; i++)
        {
            resultados[i] = new
            {
                hex_code = despachados[i].HexCode,
                emisor_id = despachados[i].EmisorId,
                dest_ip = despachados[i].DestIp,
                priority = despachados[i].Priority,
                content = despachados[i].Content
            };
        }

        return Ok(new
        {
            status = "Success",
            tick_actual = _motor.TickActual,
            ticks_solicitados = request.Ticks,
            mensajes_despachados = despachados.Length,
            buffer_pendiente = _motor.BufferRelay.Count,
            despachados = resultados
        });
    }
```

### 3.3 — Agregar endpoint de trazado de rutas

Agrega este método **después del endpoint de simulación**:

```csharp
    /// <summary>
    /// Traza una ruta entre dos nodos de la Matriz Dispersa usando DFS.
    /// POST /api/v1/space/route/trace
    /// </summary>
    [HttpPost("route/trace")]
    public IActionResult TrazarRuta([FromBody] RouteTraceRequest? request)
    {
        if (request == null || 
            string.IsNullOrWhiteSpace(request.OrigenId) || 
            string.IsNullOrWhiteSpace(request.DestinoId))
        {
            return BadRequest(new
            {
                status = "Error",
                details = "Debe enviar origen_id y destino_id."
            });
        }

        NodoMatriz[] ruta = _motor.TrazarRuta(request.OrigenId, request.DestinoId);

        if (ruta.Length == 0)
        {
            return NotFound(new
            {
                status = "NoRoute",
                message = $"No se encontró ruta entre '{request.OrigenId}' y '{request.DestinoId}'."
            });
        }

        // Construir arreglo de saltos
        object[] saltos = new object[ruta.Length];
        for (int i = 0; i < ruta.Length; i++)
        {
            saltos[i] = new
            {
                step = i + 1,
                id = ruta[i].Id,
                nombre = ruta[i].Nombre,
                row = ruta[i].Row,
                col = ruta[i].Col,
                ip = ruta[i].IpAddress
            };
        }

        return Ok(new
        {
            status = "RouteFound",
            total_saltos = ruta.Length,
            ruta = saltos
        });
    }
```

### 3.4 — Agregar endpoints de reportes SVG (Graphviz)

Agrega estos métodos **después del endpoint de ruta**:

```csharp
    /// <summary>
    /// Genera y retorna el SVG de la Matriz Dispersa.
    /// GET /api/v1/space/reports/matrix-svg
    /// </summary>
    [HttpGet("reports/matrix-svg")]
    public IActionResult ObtenerSvgMatriz()
    {
        string codigoDot = _motor.EspacioFisico.GenerarCodigoDot_MemoriaFisica(_motor.RutaActiva);
        string svg = GraphvizCompilador.CompilarDot(codigoDot);

        return Ok(new { svg = svg });
    }

    /// <summary>
    /// Genera y retorna el SVG del Árbol AVL de satélites.
    /// GET /api/v1/space/reports/avl-svg
    /// </summary>
    [HttpGet("reports/avl-svg")]
    public IActionResult ObtenerSvgAvl()
    {
        string codigoDot = _motor.CatalogoSatelites.GenerarCodigoDot();
        string svg = GraphvizCompilador.CompilarDot(codigoDot);

        return Ok(new { svg = svg });
    }

    /// <summary>
    /// Retorna los logs de auditoría del sistema.
    /// GET /api/v1/space/logs
    /// </summary>
    [HttpGet("logs")]
    public IActionResult ObtenerLogs()
    {
        LogRegistro[] logs = _motor.ConsolaAuditoria.ObtenerTodos();

        object[] resultado = new object[logs.Length];
        for (int i = 0; i < logs.Length; i++)
        {
            resultado[i] = new
            {
                tipo = logs[i].Tipo,
                mensaje = logs[i].Mensaje,
                timestamp = logs[i].Timestamp.ToString("o")
            };
        }

        return Ok(resultado);
    }

    /// <summary>
    /// Limpia la ruta activa.
    /// DELETE /api/v1/space/route
    /// </summary>
    [HttpDelete("route")]
    public IActionResult LimpiarRuta()
    {
        _motor.LimpiarRuta();
        return Ok(new { status = "Cleared", message = "Ruta activa limpiada." });
    }
```

### Cómo probar:
```powershell
dotnet build
```
Debe compilar sin errores. **No corras tests aún** — primero termina el paso 4.

---

## Paso 4: Mejorar el BasicAuthorizeAttribute

### Archivo: `OrbitNet.Web/Security/BasicAuthorizeAttribute.cs`

La rúbrica pide que el 401 retorne un **JSON body** con detalles, no solo un código HTTP vacío.

**Reemplazar** todas las líneas `context.Result = new UnauthorizedResult();` con un JSON descriptivo:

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

## Paso 5: Compilar, probar y hacer commit de TKT-009

```powershell
# 1. Compilar
dotnet build

# 2. Correr tests (los 19 existentes deben seguir pasando)
dotnet test

# 3. Si todo pasa, hacer commit
git add .
git commit -m "feat(web): Corregir y completar endpoints REST (TKT-009)" -m "- Corregida ruta relay a relativa" -m "- Agregados endpoints simulation/step, route/trace, reports/matrix-svg, reports/avl-svg, logs" -m "- JSON property names en snake_case" -m "- BasicAuthorizeAttribute retorna JSON en 401"

# 4. Subir la rama
git push -u origin feature/TKT-009-endpoints-rest
```

### Pruebas manuales con PowerShell (ejecutar el proyecto primero):

**Terminal 1 — Levantar el servidor:**
```powershell
cd C:\OrbiNet-NetCore-and-repo\OrbitNet-NetCore\OrbitNet.Web
dotnet run
```
> El servidor arrancará en `http://localhost:5000` (o el puerto que muestre la consola).

**Terminal 2 — Probar los endpoints:**

```powershell
# 1. Carga masiva (POST /api/v1/space/config)
$body = @{ xml_data = @"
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
            <nombre>Estacion Central USAC</nombre>
            <coordenadas>15,-91</coordenadas>
            <ip_nodo>10.0.0.50</ip_nodo>
        </antena>
    </antenas_terrestres>
</orbitnet>
"@ } | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/config" -Method POST -Body $body -ContentType "application/json"

# 2. Ver satélites (GET /api/v1/space/satellites)
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/satellites"

# 3. Ver mapa (GET /api/v1/space/map)
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/map"

# 4. Simulación ticks (POST /api/v1/space/simulation/step)
$tickBody = '{"ticks": 2}'
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/simulation/step" -Method POST -Body $tickBody -ContentType "application/json"

# 5. SVG Matriz (GET /api/v1/space/reports/matrix-svg)
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/reports/matrix-svg"

# 6. SVG AVL (GET /api/v1/space/reports/avl-svg)
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/reports/avl-svg"

# 7. Logs (GET /api/v1/space/logs)
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/logs"

# 8. Probar relay SIN auth (debe retornar 401 con JSON)
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/relay" -Method POST -Body '{}' -ContentType "application/json"

# 9. Probar relay CON auth
$cred = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes("orbitnet_admin:USAC_ECYS_2026"))
$headers = @{ Authorization = "Basic $cred" }
$relayBody = '{"codigo_hex":"0xFF","emisor_id":"SAT-ECU-0001","destino_ip":"10.0.0.50","prioridad":5,"contenido":"Test relay"}'
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/relay" -Method POST -Body $relayBody -ContentType "application/json" -Headers $headers
```

---

# 🎫 TKT-010 — Configurar Multi-Puerto (5000 / 5001)

## Paso 0: Crear la rama

> ⚠️ **IMPORTANTE:** Crea esta rama **DESDE tu rama de TKT-009** (no desde develop), porque depende de los cambios anteriores.

```powershell
git checkout feature/TKT-009-endpoints-rest
git checkout -b feature/TKT-010-multi-puerto
```

---

## Paso 1: Configurar launchSettings.json

### Archivo: `OrbitNet.Web/Properties/launchSettings.json`

**Reemplazar TODO** el contenido del archivo con:

```json
{
  "profiles": {
    "Norte": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development",
        "CONSTELLATION_NAME": "Norte"
      }
    },
    "Sur": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development",
        "CONSTELLATION_NAME": "Sur"
      }
    }
  }
}
```

---

## Paso 2: Actualizar la URL de destino en RelayClientService

### Archivo: `OrbitNet.Web/Services/RelayClientService.cs`

La URL de destino debe apuntar a `/api/v1/space/relay` (ya corregido en TKT-009), confirma que la línea 34 dice:

```csharp
string urlDestino = $"http://localhost:{puertoDestino}/api/v1/space/relay";
```

Si todavía dice `/api/v1/relay`, cámbialo a `/api/v1/space/relay`.

---

## Paso 3: Compilar, probar y hacer commit de TKT-010

```powershell
# 1. Compilar
dotnet build

# 2. Correr tests
dotnet test

# 3. Si todo pasa:
git add .
git commit -m "feat(web): Configurar multi-puerto Norte/Sur 5000/5001 (TKT-010)" -m "- launchSettings.json con perfiles Norte (5000) y Sur (5001)" -m "- RelayClientService apunta a /api/v1/space/relay"

# 4. Subir la rama
git push -u origin feature/TKT-010-multi-puerto
```

### Pruebas manuales Multi-Puerto:

Necesitas **2 terminales** abiertas simultáneamente.

**Terminal 1 — Constelación Norte (puerto 5000):**
```powershell
cd C:\OrbiNet-NetCore-and-repo\OrbitNet-NetCore\OrbitNet.Web
dotnet run --launch-profile Norte
```

**Terminal 2 — Constelación Sur (puerto 5001):**
```powershell
cd C:\OrbiNet-NetCore-and-repo\OrbitNet-NetCore\OrbitNet.Web
dotnet run --launch-profile Sur
```

**Terminal 3 — Probar comunicación cross-port:**

```powershell
# 1. Cargar datos en el puerto 5000 (Norte)
$xml = @{ xml_data = "<?xml version=`"1.0`"?><orbitnet><constelaciones_ecuatoriales><satelite id=`"SAT-ECU-0001`"><nombre>Norte-A</nombre><enlace_ip>127.0.0.1</enlace_ip></satelite></constelaciones_ecuatoriales><orbitas_polares><polar id=`"P-N`"><satelite id=`"SAT-POL-1001`"><nombre>Polar-1</nombre><frecuencia>450.15</frecuencia></satelite></polar></orbitas_polares><antenas_terrestres><antena id=`"ANT-GTM-401`"><nombre>USAC</nombre><coordenadas>15,-91</coordenadas><ip_nodo>10.0.0.50</ip_nodo></antena></antenas_terrestres></orbitnet>" } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/config" -Method POST -Body $xml -ContentType "application/json"

# 2. Enviar relay DESDE Norte hacia Sur
$relayBody = '{"codigo_hex":"0xAB","emisor_id":"SAT-ECU-0001","destino_ip":"10.0.0.50","prioridad":5,"contenido":"Hola desde Norte"}'
Invoke-RestMethod -Uri "http://localhost:5000/api/v1/space/relay/send" -Method POST -Body $relayBody -ContentType "application/json"

# 3. Verificar que el mensaje llegó al buffer del puerto 5001 (Sur)
Invoke-RestMethod -Uri "http://localhost:5001/api/v1/space/logs"
```

**Resultado esperado:** El relay debe aparecer en los logs del puerto 5001.

---

## 📝 Resumen de Endpoints Finales

| Método | Ruta | Auth | Descripción |
|:---|:---|:---:|:---|
| POST | `/api/v1/space/config` | ❌ | Carga masiva XML |
| GET | `/api/v1/space/satellites` | ❌ | Listar satélites (AVL) |
| DELETE | `/api/v1/space/satellite/{id}` | ❌ | Eliminar satélite |
| GET | `/api/v1/space/map` | ❌ | Obtener nodos de la Matriz |
| POST | `/api/v1/space/relay` | ✅ Basic | Recibir mensaje relay |
| POST | `/api/v1/space/relay/send` | ❌ | Enviar relay al puerto hermano |
| POST | `/api/v1/space/simulation/step` | ❌ | Avanzar N ticks |
| POST | `/api/v1/space/route/trace` | ❌ | Trazar ruta DFS |
| DELETE | `/api/v1/space/route` | ❌ | Limpiar ruta activa |
| GET | `/api/v1/space/reports/matrix-svg` | ❌ | SVG Matriz Dispersa |
| GET | `/api/v1/space/reports/avl-svg` | ❌ | SVG Árbol AVL |
| GET | `/api/v1/space/logs` | ❌ | Logs de auditoría |

---

## ⚠️ Checklist Final Antes de Crear el PR

- [ ] `dotnet build` compila sin errores
- [ ] `dotnet test` — 19 tests pasan
- [ ] Probé la carga XML con `xml_data` (snake_case)
- [ ] Probé el endpoint `/simulation/step` con `{"ticks": 2}`
- [ ] Probé el endpoint `/route/trace`
- [ ] Probé los reportes SVG (`/reports/matrix-svg`, `/reports/avl-svg`)
- [ ] El relay sin auth retorna 401 con JSON body
- [ ] El relay con auth retorna 201
- [ ] Multi-puerto: Levanté en 5000 y 5001 simultáneamente y envié relay cross-port
- [ ] Cada ticket tiene su propio commit con mensaje descriptivo
- [ ] Subí la rama y creé el Pull Request en GitHub

---

## 🔗 Crear el Pull Request

Después de subir tus ramas, crea el PR en GitHub:
- **Base:** `develop`
- **Compare:** `feature/TKT-010-multi-puerto` (incluye TKT-009 + TKT-010)
- **Título:** `feat(web): Fase 2 — Endpoints REST y Multi-Puerto (TKT-009, TKT-010)`
- **Descripción:** Lista los endpoints nuevos y las pruebas realizadas.

**No hagas merge tú mismo.** Avísanos para que revisemos y aprobemos el PR.
