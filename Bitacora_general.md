# Bitacora Grupal: OrbitNet-NetCore

## Informacion General
- **Periodo:** 1 de junio al 29 de junio
- **Objetivo General:** Desarrollar un sistema web de simulacion distribuida en C#/.NET 8.0 que modele el transito de paquetes en una constelacion satelital, utilizando Tipos de Datos Abstractos (TDAs) manuales en RAM y compilacion de grafos SVG en memoria.
- **Repositorio:** GitHub Privado (IPC2_Proyecto_2026_Grupo15) - Colaborador obligatorio: @FJVicVel03
- **Metodologia de trabajo:** Git Flow estricto (main, develop, feature/). Minimo 2 commits significativos por integrante por semana.

## Equipo de Trabajo
| Integrante | Contacto |
| :--- | :--- |
| **Carlos Alfonso Jared González Sagastume** | @JaredGonzalezSa |
| **Edgar Daniel Cabrera Arévalo** | @danielrepositorio |
| **Marco David Mérida Velásquez** | @mrquinho22 |
| **Ashley Alexandra López Solval** | @Asheleey |

> **Leyenda de Estados:** [OK] Completado | [PROG] En progreso | [BLOQ] Bloqueado | [PEND] Pendiente

---

## Semana 1: 1 al 7 de junio (Fase 1: Entorno e Ingesta)

### Objetivos de la semana
- [ ] Configurar solucion .NET 10.0 e inicializar repositorio con Git Flow.
- [ ] Implementar motor de ingesta masiva XML usando XmlDocument y XPath.
- [ ] Crear la interfaz web basica para la carga de archivos de configuracion.

### Registro de Actividades
| Fecha | Integrante | Actividad Realizada / Avance | Estado |
| :--- | :--- | :--- | :---: |
| 03/06 | Carlos González | Implementar modulo de validación RegEx.  | OK |
| 03/06 | Daniel Cabrera | Módulo de ingesta XML y parseo XPath seguro; Clases Base y Motor de transacción atómica | OK |
| 06/06 | Marco Merida | EndPoint API REST y Vista de carga masiva. | OK |
| 07/06 | Ashley Lopez | Integración asincrona de Interfaz Web (Razon) con API REST (Fetch). | OK |

### EVIDENCIAS

![](./Evidencias(png)/Semana1/ES1.png)
![](./Evidencias(png)/Semana1/ES1(2).png)

### Acuerdo
- Todo se trabajo mediante Pull Requests para mejor control
---

## Semana 2: 8 al 14 de junio (Fase 1: Cierre y Fase 2: Inicio de TDAs)

### Objetivos de la semana
- [ ] Implementar validaciones sintacticas rigurosas mediante RegEx.
- [ ] Programar el TDA RedSatelitalPlano (Matriz Dispersa Ortogonal).
- [ ] Programar el TDA RegistroSatelites (Arbol AVL Auto-Balanceado).

### Registro de Actividades
| Fecha | Integrante | Actividad Realizada / Avance | Estado |
| :--- | :--- | :--- | :---: |
| 10/06 | Marco Merida | Modelado Base: Nodos y Lista de Cabeceras para Matriz Dispersa. | [OK] |
| 10/06 | Carlos Gonzalez | Modelado Base: Nodos e Inserción simple de Arbol AVL. | [OK] |
| 13/06 | Daniel Cabrera | Inserción de nodos internos en matriz dispersa. | [OK] |
| 13/06 | Ashley López | Lógica de balanceo: Factor de Equilibrio y Rotaciones AVL. | [OK] |
| 13/06 | Carlos Gonzalez | Conexión del MotorSimulador con Estructuras TDA. | [OK] |
| 13/06 | Marco Merida | EndPoint de Lectura (GET) y Vista Base de Simulación. | [OK] |

### EVIDENCIAS
![](./Evidencias(png)/Semana2/ES2.png)

---

## Semana 3: 15 al 21 de junio (Fase 2: TDAs Restantes y Graphviz)

### Objetivos de la semana
- [ ] Terminar TDA BufferMensajes (ABB como cola de prioridad) y LogAuditoria (Lista Enlazada).
- [ ] Desarrollar el compilador dinamico de Graphviz en caliente (sin escritura en disco).
- [ ] Inyectar flujos SVG en las vistas Razor.
- [ ] Implementar comunicacion cross-port con HTTP Basic Authentication.

### Registro de Actividades
| Fecha | Integrante | Actividad Realizada / Avance | Estado |
| :--- | :--- | :--- | :---: |
| 20/06 | Ashley López | Core Algoritmico - Eliminación AVL y API CRUD Individual. | [OK] |
| 20/06 | Marco Merida | Frontend SPA - Carga de XML, Consola de Logs y Visor de Memoria. | [OK] |
| 20/06 | Carlos Gonzalez | Integración de sistema OS - Compilador Graphviz a SVG en RAM. | [OK] |
| 21/06 | Daniel Cabrera | Implementación de Seguridad HTTP Basic Auth y Comunicación de Constelaciones (Relay). | [OK] |

### EVIDENCIAS
![](./Evidencias(png)/Semana3/ES3.png)


---

## Semana 4: 22 al 29 de junio (Fase 3: API REST, Multi-Puerto y Entrega)

### Objetivos de la semana
- [ ] Configurar API REST y levantamiento concurrente en puertos 5000 y 5001.
- [ ] Implementacion de mejoras (pulir el proyecto)
- [ ] Redactar Manuales Tecnico y de Usuario, y realizar entrega final en UEDI.

### Registro de Actividades
| Fecha | Integrante | Actividad Realizada / Avance | Estado |
| :--- | :--- | :--- | :---: |
| 25/06 | Carlos Gonzalez | Refactorizar Matriz Dispersa a coordenadas enteras; Implementar EnrutadorOrtogonal (DFS) ; Implementar lógica de Simulación (Ticks) | [OK] |
| 26/06 | Marco Merida | Configuración de Multi-puerto (5000/5001)  | [OK] |
| 26/06 | Daniel Cabrera | Corregir y Completar endpoints REST. | [OK] |
| 26/06 | Carlos Gonzalez | Rediseñar Layout y Dashboard con sistema de Tabs. | [OK] |
| 27/06 | Ashley López | Implementación de Internacionalizacion (i18n). | [PEND] |
| 28/06 | Todos | Redactar documentacion. | [PEND] |

### EVIDENCIAS
![](./Evidencias(png)/Semana4/ES4.png)
