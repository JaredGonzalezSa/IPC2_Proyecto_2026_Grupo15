# OrbitNet

Simulador web de constelaciones satelitales desarrollado con ASP.NET Core, estructuras de datos manuales en RAM y renderizado dinámico con Graphviz. El sistema permite cargar configuraciones XML, administrar satélites y nodos terrestres, enrutar mensajes relay y ejecutar una simulación por ticks desde una interfaz web interactiva.

## Resumen

OrbitNet integra en una sola aplicación:

- carga masiva de configuración por XML
- visualización del catálogo satelital mediante árbol AVL
- modelado del espacio físico con matriz dispersa ortogonal bidireccional
- buffer de mensajes relay con prioridad
- trazado de rutas entre nodos
- simulación de despacho de mensajes en tiempo real
- interfaz bilingüe en español e inglés

## Tecnologías

| Componente | Tecnología |
| :--- | :--- |
| Backend | ASP.NET Core /.NET 10 |
| Frontend | Razor Views + JavaScript |
| Visualización | Graphviz SVG en memoria |
| Pruebas | `dotnet test` |
| Persistencia | En memoria RAM |

## Funcionalidades Principales

- **Carga XML:** procesa satélites ecuatoriales, satélites polares y antenas terrestres con validación estructural.
- **Dashboard SPA:** opera sin recargas completas y consume la API REST del proyecto.
- **Árbol AVL:** ordena satélites por ID, permite eliminarlos y genera su representación gráfica.
- **Matriz dispersa:** administra nodos espaciales, permite inserciones y eliminaciones manuales, y resalta rutas activas.
- **Relay local y cross-port:** encola mensajes localmente o los envía a una instancia hermana.
- **Simulación por ticks:** despacha mensajes según prioridad y actualiza el estado del buffer.
- **Consola de auditoría:** centraliza eventos, errores, rutas y avances de simulación.

## Estructura del Repositorio

```text
OrbitNet.slnx
├── OrbitNet.Core    lógica del dominio y estructuras de datos
├── OrbitNet.Web     aplicación web MVC + API REST + recursos estáticos
├── OrbitNet.Tests   pruebas unitarias y funcionales del núcleo
└── Documentacion    manual técnico, bitácora y diagramas del proyecto
```

### Estructuras de Datos Utilizadas

- Árbol AVL para el catálogo de satélites.
- Matriz dispersa ortogonal bidireccional para el espacio físico.
- ABB como buffer de mensajes con prioridad.
- Listas enlazadas manuales para logs, satélites, antenas y cabeceras.

## Requisitos Previos

- .NET SDK 10.0
- Graphviz instalado y accesible con el comando `dot`
- Windows PowerShell o una terminal compatible con `dotnet`

Verificación rápida de Graphviz:

```powershell
dot -V
```

## Inicio Rápido

Desde la raíz del repositorio:

```powershell
dotnet restore
dotnet test OrbitNet.slnx
dotnet run --project OrbitNet.Web --launch-profile Norte
```

Aplicación disponible en:

```text
http://localhost:5000
```

## Ejecución Multi-Puerto

El proyecto ya incluye dos perfiles locales configurados:

| Perfil | URL | Variable de entorno |
| :--- | :--- | :--- |
| `Norte` | `http://localhost:5000` | `CONSTELLATION_NAME=Norte` |
| `Sur` | `http://localhost:5001` | `CONSTELLATION_NAME=Sur` |

Para probar relay cross-port:

Terminal 1:

```powershell
dotnet run --project OrbitNet.Web --launch-profile Norte
```

Terminal 2:

```powershell
dotnet run --project OrbitNet.Web --launch-profile Sur
```

## Flujo Básico de Uso

1. Abrir la aplicación en el navegador.
2. Ir a la pestaña `Carga XML`.
3. Seleccionar un archivo XML válido y ejecutar la carga.
4. Confirmar el resultado en la consola de auditoría.
5. Explorar las demás pestañas del dashboard:
   - `Satélites`: tabla del catálogo y árbol AVL.
   - `Espacio Físico`: matriz dispersa, nodos y rutas.
   - `Buffer / Relay`: mensajes pendientes y envío entre puertos.
   - `Simulación`: avance por ticks y mensajes despachados.

## API del Sistema

La API REST se expone bajo la base:

```text
/api/v1/space
```

Endpoints principales:

- `POST /config`
- `GET /satellites`
- `DELETE /satellite/{id}`
- `GET /map`
- `POST /matrix/node`
- `DELETE /matrix/node`
- `POST /route/trace`
- `DELETE /route`
- `GET /buffer`
- `POST /relay`
- `POST /relay/send`
- `POST /simulation/step`
- `GET /logs`
- `GET /reports/avl-svg`
- `GET /reports/matrix-svg`

## Credenciales y Consideraciones

- El endpoint de relay protegido por autenticación básica usa:
  - Usuario: `orbitnet_admin`
  - Contraseña: `USAC_ECYS_2026`
- Las gráficas dependen de Graphviz; si `dot` no está disponible, el render SVG fallará.
- El `MotorSimulador` se registra como `singleton`, por lo que el estado se conserva mientras la aplicación siga corriendo.
- El proyecto trabaja intencionalmente con estructuras de datos manuales y memoria RAM, sin persistencia en base de datos.

## Estado del Proyecto

- Rama base de trabajo: `develop`
- Documentación técnica disponible en el repositorio
- Pruebas automatizadas activas en `OrbitNet.Tests`
- Soporte de internacionalización `es/en`

## Documentación Complementaria

- [Manual Técnico](Documentacion/MANUAL_TECNICO.md)
- [Bitácora General](Documentacion/Bitacora_general.md)
- [Diagrama UML](Documentacion/img/uml_clases_orbitnet.svg)

## Equipo de Trabajo

| Integrante | Contacto |
| :--- | :--- |
| **Carlos Alfonso Jared González Sagastume** | @JaredGonzalezSa |
| **Edgar Daniel Cabrera Arévalo** | @danielrepositorio |
| **Marco David Mérida Velásquez** | @mrquinho22 |
| **Ashley Alexandra López Solval** | @Asheleey |
