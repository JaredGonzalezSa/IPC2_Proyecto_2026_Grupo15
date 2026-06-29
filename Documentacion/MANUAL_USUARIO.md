# Manual de Usuario - OrbitNet

## 1. Introducción

OrbitNet es una aplicación web para la simulación de una red satelital. El sistema permite cargar configuraciones XML, visualizar satélites y nodos terrestres, administrar rutas dentro de una matriz dispersa, encolar mensajes relay y avanzar una simulación por ticks.

Este manual está orientado al usuario final y explica el uso normal del sistema desde la interfaz web.

Pantalla principal del sistema:

![Pantalla principal](img/manual_usuario/01-pantalla-principal.png)

---

## 2. Requisitos Previos

Antes de utilizar OrbitNet, verifique lo siguiente:

- Tener instalado .NET SDK 10.0.
- Tener Graphviz instalado y disponible con el comando `dot`.
- Contar con un archivo XML válido de configuración.
- Ejecutar la aplicación web antes de abrirla en el navegador.

### 2.1 Ejecución del sistema

Para iniciar una instancia local:

```powershell
dotnet run --project OrbitNet.Web --launch-profile Norte
```

La aplicación quedará disponible en:

```text
http://localhost:5000
```

Si desea probar comunicación entre puertos:

```powershell
dotnet run --project OrbitNet.Web --launch-profile Norte
dotnet run --project OrbitNet.Web --launch-profile Sur
```

---

## 3. Vista General del Dashboard

El sistema se organiza en cinco pestañas principales:

1. `Carga XML`
2. `Satélites`
3. `Espacio Físico`
4. `Buffer / Relay`
5. `Simulación`

Cada una concentra una parte distinta del flujo operativo del sistema.

Vista general del dashboard:

![Dashboard general](img/manual_usuario/02-dashboard-general.png)

---

## 4. Carga de Configuración XML

La pestaña `Carga XML` permite cargar la configuración principal del sistema.

### 4.1 Pasos para cargar un XML

1. Ingrese a la pestaña `Carga XML`.
2. Presione el botón para seleccionar archivo.
3. Elija un archivo `.xml` válido.
4. Presione `Cargar`.
5. Espere la confirmación en la consola de auditoría.

Si la carga es exitosa:

- se llenará el catálogo de satélites
- se actualizará la matriz dispersa
- se refrescará el buffer
- se habilitarán los datos para simulación y relay

Si la carga falla:

- aparecerá un mensaje de error en la consola
- la configuración no se cargará parcialmente

Pestaña de carga XML antes de cargar el archivo:

![Carga XML](img/manual_usuario/03-carga-xml.png)

Consola mostrando una carga exitosa:

![Carga XML exitosa](img/manual_usuario/04-carga-exitosa.png)

Consola mostrando un error de validación:

![Carga XML con error](img/manual_usuario/05-carga-error.png)

---

## 5. Consulta Rápida de Endpoints

Dentro de la misma pestaña `Carga XML` existe un cliente HTTP para consultar endpoints del sistema.

### 5.1 Uso del cliente REST

1. Seleccione un endpoint rápido desde la lista.
2. Verifique que la URL se complete correctamente.
3. Si el endpoint requiere autenticación, ingrese usuario y contraseña.
4. Presione `Consultar Endpoint`.
5. Revise la respuesta JSON en la consola inferior.

Este módulo es útil para validaciones técnicas y pruebas de integración.

Cliente REST con una consulta realizada y JSON visible:

![Cliente REST](img/manual_usuario/06-cliente-rest.png)

---

## 6. Gestión de Satélites

La pestaña `Satélites` muestra el contenido del árbol AVL del sistema.

### 6.1 Tabla de satélites

En esta sección el usuario puede ver:

- ID del satélite
- nombre
- dirección IP

### 6.2 Eliminación de satélites

Para eliminar un satélite:

1. Escriba el ID exacto del satélite.
2. Presione `Eliminar`.
3. Verifique el mensaje de confirmación en la consola.

### 6.3 Visualización del árbol AVL

La parte derecha de esta pestaña muestra el SVG generado por Graphviz con la estructura actual del árbol AVL.

Tabla de satélites con datos cargados:

![Tabla de satélites](img/manual_usuario/07-tabla-satelites.png)

Gráfica del árbol AVL visible:

![Árbol AVL](img/manual_usuario/08-arbol-avl.png)

---

## 7. Espacio Físico

La pestaña `Espacio Físico` administra la matriz dispersa ortogonal bidireccional.

### 7.1 Inserción manual de nodos

El usuario puede ingresar:

- fila
- columna
- ID del nodo
- dirección IP
- nombre

Luego presiona `Insertar` para agregar el nodo a la matriz.

### 7.2 Eliminación manual de nodos

Para eliminar un nodo:

1. Ingrese fila y columna.
2. Presione `Borrar`.
3. Verifique la actualización del mapa y la tabla.

### 7.3 Trazado de rutas

El sistema permite seleccionar:

- nodo origen
- nodo destino

Al presionar `Trazar Ruta`, se calcula una ruta dentro de la matriz y se muestra:

- el detalle textual de la ruta
- el resaltado sobre la gráfica SVG

El botón `Limpiar` elimina la ruta activa.

### 7.4 Mapa del espacio físico

La visualización principal de esta pestaña corresponde a la matriz dispersa generada como SVG.

### 7.5 Catálogo de nodos activos

La tabla inferior muestra:

- coordenadas
- ID
- nombre
- dirección IP

Formulario de inserción y borrado de nodos:

![Formulario de matriz](img/manual_usuario/09-formulario-matriz.png)

Mapa SVG de la matriz dispersa cargado:

![Matriz dispersa](img/manual_usuario/10-matriz-dispersa.png)

Ruta trazada y resaltada en la matriz:

![Ruta en matriz](img/manual_usuario/11-ruta-matriz.png)

---

## 8. Buffer y Relay

La pestaña `Buffer / Relay` se utiliza para administrar mensajes de red.

### 8.1 Encolar un mensaje localmente

El usuario debe ingresar:

- código hexadecimal
- emisor
- IP destino
- prioridad
- contenido del mensaje

Luego presiona `Encolar Local`.

Resultado esperado:

- el mensaje aparece en la tabla del buffer
- se registra actividad en consola
- puede trazarse la ruta automáticamente si existe un destino asociado

### 8.2 Enviar mensaje a puerto hermano

Si existen dos instancias activas del sistema, el usuario puede presionar `Enviar a Puerto Hermano`.

Esto intenta reenviar el mensaje a la otra instancia de OrbitNet.

### 8.3 Visualización del buffer

La tabla del buffer muestra:

- hex
- emisor
- destino
- prioridad
- contenido

Formulario de relay completo antes del envío:

![Formulario relay](img/manual_usuario/12-formulario-relay.png)

Tabla del buffer con mensajes pendientes:

![Buffer de mensajes](img/manual_usuario/13-buffer-mensajes.png)

---

## 9. Simulación

La pestaña `Simulación` permite avanzar el sistema por ticks.

### 9.1 Avance por ticks

1. Ingrese el número de ticks.
2. Presione `Avanzar`.
3. Observe la actualización de:
   - tick actual
   - mensajes despachados
   - mensajes pendientes

### 9.2 Mensajes despachados

La tabla de la derecha muestra el historial de mensajes que fueron retirados del buffer y procesados.

### 9.3 Resultado de la simulación

Cada tick puede:

- despachar un mensaje
- dejar registro en la consola de auditoría
- actualizar las métricas generales del sistema

Panel de simulación con métricas visibles:

![Panel de simulación](img/manual_usuario/14-panel-simulacion.png)

Tabla de mensajes despachados después de avanzar ticks:

![Mensajes despachados](img/manual_usuario/15-mensajes-despachados.png)

---

## 10. Consola de Auditoría

La consola de auditoría centraliza los mensajes del sistema.

Aquí se reflejan eventos como:

- carga XML exitosa
- errores de validación
- inserciones y eliminaciones
- trazado de rutas
- simulación por ticks
- advertencias de buffer vacío

Esta sección debe revisarse siempre para confirmar el resultado de una acción.

Consola de auditoría con varios eventos registrados:

![Consola de auditoría](img/manual_usuario/16-consola-auditoria.png)

---

## 11. Problemas Comunes

### 11.1 El XML no carga

Posibles causas:

- archivo mal formado
- estructura XML incorrecta
- IDs inválidos
- IPs inválidas
- coordenadas inválidas

### 11.2 No aparecen las gráficas

Posibles causas:

- Graphviz no está instalado
- el comando `dot` no está disponible en el sistema
- no se ha cargado un XML todavía

### 11.3 No se encuentra ruta

Posibles causas:

- origen o destino inexistentes
- nodos no conectados lógicamente en la matriz

### 11.4 El relay cross-port falla

Posibles causas:

- solo hay una instancia corriendo
- el puerto hermano no está disponible
- credenciales incorrectas

---

## 12. Cierre

OrbitNet reúne en una sola interfaz la carga de configuración, la visualización de estructuras, el enrutamiento y la simulación de mensajes. Para un uso correcto del sistema, se recomienda revisar siempre la consola de auditoría después de cada operación importante.

---

## 13. Equipo de Trabajo

| Integrante | Contacto |
| :--- | :--- |
| **Carlos Alfonso Jared González Sagastume** | @JaredGonzalezSa |
| **Edgar Daniel Cabrera Arévalo** | @danielrepositorio |
| **Marco David Mérida Velásquez** | @mrquinho22 |
| **Ashley Alexandra López Solval** | @Asheleey |
