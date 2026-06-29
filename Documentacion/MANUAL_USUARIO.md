# Manual de Usuario - OrbitNet

## 1. Introduccion

OrbitNet es una aplicacion web para la simulacion de una red satelital. El sistema permite cargar configuraciones XML, visualizar satelites y nodos terrestres, administrar rutas dentro de una matriz dispersa, encolar mensajes relay y avanzar una simulacion por ticks.

Este manual esta orientado al usuario final y explica el uso normal del sistema desde la interfaz web.

Pantalla principal del sistema:

![Pantalla principal](img/manual_usuario/01-pantalla-principal.png)

---

## 2. Requisitos Previos

Antes de utilizar OrbitNet, verifique lo siguiente:

- Tener instalado .NET SDK 10.0.
- Tener Graphviz instalado y disponible con el comando `dot`.
- Contar con un archivo XML valido de configuracion.
- Ejecutar la aplicacion web antes de abrirla en el navegador.

### 2.1 Ejecucion del sistema

Para iniciar una instancia local:

```powershell
dotnet run --project OrbitNet.Web --launch-profile Norte
```

La aplicacion quedara disponible en:

```text
http://localhost:5000
```

Si desea probar comunicacion entre puertos:

```powershell
dotnet run --project OrbitNet.Web --launch-profile Norte
dotnet run --project OrbitNet.Web --launch-profile Sur
```

---

## 3. Vista General del Dashboard

El sistema se organiza en cinco pestanas principales:

1. `Carga XML`
2. `Satelites`
3. `Espacio Fisico`
4. `Buffer / Relay`
5. `Simulacion`

Cada una concentra una parte distinta del flujo operativo del sistema.

Vista general del dashboard:

![Dashboard general](img/manual_usuario/02-dashboard-general.png)

---

## 4. Carga de Configuracion XML

La pestana `Carga XML` permite cargar la configuracion principal del sistema.

### 4.1 Pasos para cargar un XML

1. Ingrese a la pestana `Carga XML`.
2. Presione el boton para seleccionar archivo.
3. Elija un archivo `.xml` valido.
4. Presione `Cargar`.
5. Espere la confirmacion en la consola de auditoria.

Si la carga es exitosa:

- se llenara el catalogo de satelites
- se actualizara la matriz dispersa
- se refrescara el buffer
- se habilitaran los datos para simulacion y relay

Si la carga falla:

- aparecera un mensaje de error en la consola
- la configuracion no se cargara parcialmente

Pestana de carga XML antes de cargar el archivo:

![Carga XML](img/manual_usuario/03-carga-xml.png)

Consola mostrando una carga exitosa:

![Carga XML exitosa](img/manual_usuario/04-carga-exitosa.png)

Consola mostrando un error de validacion:

![Carga XML con error](img/manual_usuario/05-carga-error.png)

---

## 5. Consulta Rapida de Endpoints

Dentro de la misma pestana `Carga XML` existe un cliente HTTP para consultar endpoints del sistema.

### 5.1 Uso del cliente REST

1. Seleccione un endpoint rapido desde la lista.
2. Verifique que la URL se complete correctamente.
3. Si el endpoint requiere autenticacion, ingrese usuario y contrasena.
4. Presione `Consultar Endpoint`.
5. Revise la respuesta JSON en la consola inferior.

Este modulo es util para validaciones tecnicas y pruebas de integracion.

Cliente REST con una consulta realizada y JSON visible:

![Cliente REST](img/manual_usuario/06-cliente-rest.png)

---

## 6. Gestion de Satelites

La pestana `Satelites` muestra el contenido del arbol AVL del sistema.

### 6.1 Tabla de satelites

En esta seccion el usuario puede ver:

- ID del satelite
- nombre
- direccion IP

### 6.2 Eliminacion de satelites

Para eliminar un satelite:

1. Escriba el ID exacto del satelite.
2. Presione `Eliminar`.
3. Verifique el mensaje de confirmacion en la consola.

### 6.3 Visualizacion del arbol AVL

La parte derecha de esta pestana muestra el SVG generado por Graphviz con la estructura actual del arbol AVL.

Tabla de satelites con datos cargados:

![Tabla de satelites](img/manual_usuario/07-tabla-satelites.png)

Grafica del arbol AVL visible:

![Arbol AVL](img/manual_usuario/08-arbol-avl.png)

---

## 7. Espacio Fisico

La pestana `Espacio Fisico` administra la matriz dispersa ortogonal bidireccional.

### 7.1 Insercion manual de nodos

El usuario puede ingresar:

- fila
- columna
- ID del nodo
- direccion IP
- nombre

Luego presiona `Insertar` para agregar el nodo a la matriz.

### 7.2 Eliminacion manual de nodos

Para eliminar un nodo:

1. Ingrese fila y columna.
2. Presione `Borrar`.
3. Verifique la actualizacion del mapa y la tabla.

### 7.3 Trazado de rutas

El sistema permite seleccionar:

- nodo origen
- nodo destino

Al presionar `Trazar Ruta`, se calcula una ruta dentro de la matriz y se muestra:

- el detalle textual de la ruta
- el resaltado sobre la grafica SVG

El boton `Limpiar` elimina la ruta activa.

### 7.4 Mapa del espacio fisico

La visualizacion principal de esta pestana corresponde a la matriz dispersa generada como SVG.

### 7.5 Catalogo de nodos activos

La tabla inferior muestra:

- coordenadas
- ID
- nombre
- direccion IP

Formulario de insercion y borrado de nodos:

![Formulario de matriz](img/manual_usuario/09-formulario-matriz.png)

Mapa SVG de la matriz dispersa cargado:

![Matriz dispersa](img/manual_usuario/10-matriz-dispersa.png)

Ruta trazada y resaltada en la matriz:

![Ruta en matriz](img/manual_usuario/11-ruta-matriz.png)

---

## 8. Buffer y Relay

La pestana `Buffer / Relay` se utiliza para administrar mensajes de red.

### 8.1 Encolar un mensaje localmente

El usuario debe ingresar:

- codigo hexadecimal
- emisor
- IP destino
- prioridad
- contenido del mensaje

Luego presiona `Encolar Local`.

Resultado esperado:

- el mensaje aparece en la tabla del buffer
- se registra actividad en consola
- puede trazarse la ruta automaticamente si existe un destino asociado

### 8.2 Enviar mensaje a puerto hermano

Si existen dos instancias activas del sistema, el usuario puede presionar `Enviar a Puerto Hermano`.

Esto intenta reenviar el mensaje a la otra instancia de OrbitNet.

### 8.3 Visualizacion del buffer

La tabla del buffer muestra:

- hex
- emisor
- destino
- prioridad
- contenido

Formulario de relay completo antes del envio:

![Formulario relay](img/manual_usuario/12-formulario-relay.png)

Tabla del buffer con mensajes pendientes:

![Buffer de mensajes](img/manual_usuario/13-buffer-mensajes.png)

---

## 9. Simulacion

La pestana `Simulacion` permite avanzar el sistema por ticks.

### 9.1 Avance por ticks

1. Ingrese el numero de ticks.
2. Presione `Avanzar`.
3. Observe la actualizacion de:
   - tick actual
   - mensajes despachados
   - mensajes pendientes

### 9.2 Mensajes despachados

La tabla de la derecha muestra el historial de mensajes que fueron retirados del buffer y procesados.

### 9.3 Resultado de la simulacion

Cada tick puede:

- despachar un mensaje
- dejar registro en la consola de auditoria
- actualizar las metricas generales del sistema

Panel de simulacion con metricas visibles:

![Panel de simulacion](img/manual_usuario/14-panel-simulacion.png)

Tabla de mensajes despachados despues de avanzar ticks:

![Mensajes despachados](img/manual_usuario/15-mensajes-despachados.png)

---

## 10. Consola de Auditoria

La consola de auditoria centraliza los mensajes del sistema.

Aqui se reflejan eventos como:

- carga XML exitosa
- errores de validacion
- inserciones y eliminaciones
- trazado de rutas
- simulacion por ticks
- advertencias de buffer vacio

Esta seccion debe revisarse siempre para confirmar el resultado de una accion.

Consola de auditoria con varios eventos registrados:

![Consola de auditoria](img/manual_usuario/16-consola-auditoria.png)

---

## 11. Problemas Comunes

### 11.1 El XML no carga

Posibles causas:

- archivo mal formado
- estructura XML incorrecta
- IDs invalidos
- IPs invalidas
- coordenadas invalidas

### 11.2 No aparecen las graficas

Posibles causas:

- Graphviz no esta instalado
- el comando `dot` no esta disponible en el sistema
- no se ha cargado un XML todavia

### 11.3 No se encuentra ruta

Posibles causas:

- origen o destino inexistentes
- nodos no conectados logicamente en la matriz

### 11.4 El relay cross-port falla

Posibles causas:

- solo hay una instancia corriendo
- el puerto hermano no esta disponible
- credenciales incorrectas

---

## 12. Cierre

OrbitNet reune en una sola interfaz la carga de configuracion, la visualizacion de estructuras, el enrutamiento y la simulacion de mensajes. Para un uso correcto del sistema, se recomienda revisar siempre la consola de auditoria despues de cada operacion importante.

---

## 13. Equipo de Trabajo

| Integrante | Contacto |
| :--- | :--- |
| **Carlos Alfonso Jared Gonzalez Sagastume** | @JaredGonzalezSa |
| **Edgar Daniel Cabrera Arevalo** | @danielrepositorio |
| **Marco David Merida Velasquez** | @mrquinho22 |
| **Ashley Alexandra Lopez Solval** | @Asheleey |
