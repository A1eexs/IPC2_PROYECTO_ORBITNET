# 🌍 OrbitNet-NetCore

> Sistema Web de Monitoreo, Enrutamiento y Simulación de Redes Satelitales Distribuidas  
> Proyecto Único - Introducción a la Programación y Computación II (IPC2) - Escuela de Vacaciones 2026

![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4?logo=csharp)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91?logo=dotnet)
![Graphviz](https://img.shields.io/badge/Graphviz-SVG-green)
![License](https://img.shields.io/badge/Academic-USAC-blue)

--

## Escuela de Vacaciones 2026

---

## Integrantes del Grupo

- **Alessandro Emanuel Gutiérrez Boc - 202403823**
- **Gerson Aarón Matta Aguilar - 202403711**
- **Sergio Roberto Gudiel Sian - 201404365**

---

# Descripción General

**OrbitNet-NetCore** es una aplicación web desarrollada en **ASP.NET Core MVC (.NET 10)** que simula una red distribuida de telecomunicaciones satelitales mediante el uso de **Tipos de Datos Abstractos (TDAs)** implementados manualmente.

El sistema permite administrar una constelación de satélites y antenas terrestres, procesar configuraciones mediante archivos XML, enrutar mensajes entre dos instancias independientes del sistema utilizando **HTTP REST**, ejecutar simulaciones por ticks y visualizar el estado completo de la red mediante diagramas generados dinámicamente con **Graphviz**.

Todo el almacenamiento se realiza **exclusivamente en memoria RAM**, sin utilizar bases de datos ni colecciones genéricas de .NET para las estructuras principales.

---

# Tabla de Contenido

1. [Arquitectura del Sistema](#arquitectura-del-sistema)
2. [Características Principales](#características-principales)
3. [Tecnologías Utilizadas](#tecnologías-utilizadas)
4. [Estructura del Proyecto](#estructura-del-proyecto)
5. [Tipos de Datos Abstractos](#tipos-de-datos-abstractos)
6. [Módulos del Sistema](#módulos-del-sistema)
7. [API REST](#api-rest)
8. [Reportes Graphviz](#reportes-graphviz)
9. [Simulación](#simulación)
10. [Requisitos Técnicos](#requisitos-técnicos)
11. [Instalación y Ejecución](#instalación-y-ejecución)
12. [Conocimientos Aplicados](#conocimientos-aplicados)
13. [Autores](#autores)

---

# Arquitectura del Sistema

El proyecto implementa una arquitectura basada en el patrón **Modelo – Vista – Controlador (MVC)**.

- **Modelos**
  - Representan los satélites, antenas, mensajes y estructuras del sistema.

- **Vistas**
  - Interfaces desarrolladas con Razor Pages, Bootstrap 5 y HTML5.

- **Controladores**
  - Gestionan la lógica de negocio, validaciones, simulación y comunicación REST.

Además, el proyecto incorpora una capa de servicios encargada de:

- Procesamiento XML.
- Validaciones mediante Expresiones Regulares.
- Generación de reportes Graphviz.
- Comunicación entre instancias.
- Simulación de la red.

---

# Características Principales

- Carga masiva de configuración mediante XML.

- Validación completa utilizando Expresiones Regulares.

- Administración de satélites y antenas terrestres.

- Matriz dispersa ortogonal implementada manualmente.

- Árbol AVL para catálogo global de satélites.

- Árbol Binario de Búsqueda (ABB) como buffer de prioridad.

- Lista enlazada para auditoría del sistema.

- Comunicación distribuida entre dos instancias mediante HTTP REST.

- Autenticación utilizando HTTP Basic Authentication.

- Simulación por ticks.

- Visualización dinámica mediante Graphviz SVG.

- Internacionalización (Español / Inglés).

- Registro completo de eventos del sistema.

---

# Tecnologías Utilizadas

| Tecnología       | Uso                  |
| ---------------- | -------------------- |
| ASP.NET Core MVC | Aplicación Web       |
| .NET 10          | Plataforma principaL |
| C#               | Lenguaje de progra   |
| Razor Views      | Interfaz             |
| Bootstrap 5      | Diseño responsivo    |
| Graphviz         | Reportes SVG         |
| XML + XPath      | Carga masiva         |
| Regex            | Validaciones         |
| HttpClient       | Comunicación REST    |
| SVG              | Renderizado dinámico |

---

# Estructura del Proyecto

```text
OrbitNet-NetCore/
│
├── .bin/
│
├── Controllers/
│   ├── Api/
│   ├── AntennasController.cs
│   ├── AvlController.cs
│   ├── BufferController.cs
│   ├── HomeController.cs
│   ├── LanguageController.cs
│   ├── MatrixController.cs
│   ├── ReportsController.cs
│   └── SatelliteController.cs
│
├── Data/
│   └── OrbitNetMemoryStore.cs
│
├── Internacionalizacion/
│   ├── Internacionalizacion.en.resx
│   ├── Internacionalizacion.es.resx
│   ├── Internacionalizacion.resx
│   └── SharedResource.cs
│
├── Models/
│   ├── Antenna.cs
│   ├── ErrorViewModel.cs
│   ├── PolarOrbit.cs
│   ├── RelayTrace.cs
│   ├── ReportViewModel.cs
│   ├── Satellite.cs
│   ├── SimulationStepResult.cs
│   ├── ValidationError.cs
│   └── XmlLoadResult.cs
│
├── Properties/
│   └── launchSettings.json
│
├── Services/
│   ├── ISimulationEngine.cs
│   ├── IXmlIngestionService.cs
│   ├── RelayRouteGraphvizService.cs
│   ├── SimulationEngine.cs
│   ├── TransmitterReceiver.cs
│   ├── UnifiedBufferStatusGraphvizService.cs
│   └── XmlIngestionService.cs
│
├── Structures/
│   ├── AVL/
│   │   ├── AvlNode.cs
│   │   └── AvlTree.cs
│   │
│   ├── BST/
│   │   ├── BinarySearchTree.cs
│   │   └── BstNode.cs
│   │
│   ├── Buffer/
│   │   ├── AbbNode.cs
│   │   └── BufferMensajes.cs
│   │
│   ├── LogAudit/
│   │   ├── LogAuditList.cs
│   │   └── LogNode.cs
│   │
│   └── OrthogonalMatrix/
│       ├── GraphvizCompilador.cs
│       ├── HeaderNode.cs
│       ├── MatrixGraphvizService.cs
│       ├── MatrixNode.cs
│       └── OrthogonalMatrix.cs
│
├── Validators/
│   └── OrbitNetRegexValidator.cs
│
├── Views/
│   ├── Antennas/
│   │   └── Index.cshtml
│   ├── ApiTest/
│   │   └── Index.cshtml
│   ├── Avl/
│   │   └── Index.cshtml
│   ├── Buffer/
│   │   └── Index.cshtml
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   ├── Matrix/
│   │   └── Index.cshtml
│   ├── Reports/
│   │   └── Index.cshtml
│   ├── Satellite/
│   │   └── Index.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _Layout.cshtml.css
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   ├── Error.cshtml
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│
├── wwwroot/
│
├── .gitignore
├── appsettings.Development.json
├── appsettings.json
├── historial.txt
├── OrbitNet-NetCore.csproj
└── Program.cs
```

---

# Tipos de Datos Abstractos

El proyecto implementa manualmente las siguientes estructuras:

| TDA                       | Función                                        |
| ------------------------- | ---------------------------------------------- |
| Matriz Dispersa Ortogonal | Representación espacial de satélites y antenas |
| Árbol AVL                 | Registro global de satélites                   |
| Árbol Binario de Búsqueda | Buffer de mensajes por prioridad               |
| Lista Enlazada Simple     | Bitácora de auditoría                          |

Todas las estructuras fueron desarrolladas sin utilizar **System.Collections** ni **System.Collections.Generic**, cumpliendo con los requisitos académicos.

---

# Módulos del Sistema

## Carga Masiva

Permite cargar la topología completa de la red mediante archivos XML.

Incluye:

- Validación de IDs.
- Validación de IPs.
- Validación de coordenadas.
- Validación de frecuencias.
- Reversión completa ante cualquier error.

---

## Administración de la Red

Permite administrar:

- Satélites
- Antenas
- Posiciones dentro de la matriz
- Eliminación de nodos
- Limpieza completa de estructuras

---

## Buffer de Mensajes

Cada satélite dispone de un buffer implementado mediante un ABB que permite:

- Encolar mensajes.
- Desencolar por prioridad.
- Consultar estado del buffer.
- Visualizar ocupación.

---

## Comunicación Distribuida

El sistema ejecuta dos instancias independientes:

- Puerto **5000**
- Puerto **5001**

Cuando un mensaje pertenece a la otra constelación:

- Se autentica mediante HTTP Basic Authentication.
- Se serializa a JSON.
- Se envía mediante HttpClient.
- Se inserta automáticamente en la instancia receptora.

---

## Simulación

La simulación permite avanzar la red mediante **ticks**.

Durante cada tick el sistema puede:

- Rotar satélites.
- Procesar buffers.
- Entregar mensajes.
- Actualizar reportes.
- Registrar eventos en auditoría.

---

# API REST

El sistema expone tres endpoints principales.

## POST /api/v1/space/config

Carga un archivo XML.

---

## POST /api/v1/space/relay

Recibe mensajes provenientes de la instancia hermana.

Requiere:

- HTTP Basic Authentication

---

## POST /api/v1/space/simulation/step

Avanza la simulación la cantidad de ticks indicada.

---

# Reportes Graphviz

El sistema genera automáticamente reportes SVG directamente desde memoria RAM.

### Reporte 1

Estado físico de memoria de los TDAs.

---

### Reporte 2

Ruta completa recorrida por un mensaje.

---

### Reporte 3

Estado global de ocupación de buffers satelitales.

---

# Requisitos Técnicos

| Recurso           | Detalle                      |
| ----------------- | ---------------------------- |
| Framework         | .NET 10                      |
| Lenguaje          | C#                           |
| IDE recomendado   | Visual Studio 2022           |
| SDK               | .NET SDK 8                   |
| Graphviz          | Instalado y agregado al PATH |
| Sistema Operativo | Windows 10 / 11              |

---

# Instalación y Ejecución

## 1. Clonar el repositorio

```bash
git clone https://github.com/aaronmatta/IPC2_Proyecto_2026_Grupo9.git
```

---

## 2. Abrir la solución

Abrir el proyecto utilizando:

- Visual Studio 2022

---

## 3. Restaurar paquetes

```bash
dotnet restore
```

---

## 4. Ejecutar la aplicación

```bash
dotnet run
```

---

## 5. Ejecutar ambas instancias

Configurar dos perfiles de ejecución:

```
https://localhost:5000
```

```
https://localhost:5001
```

---

## 6. Cargar los archivos XML

Cargar una configuración distinta en cada instancia para representar ambos hemisferios.

---

## 7. Ejecutar la simulación

Utilizar la interfaz web para:

- Cargar XML
- Administrar la red
- Encolar mensajes
- Avanzar ticks
- Consultar reportes

---

# Conocimientos Aplicados

- Programación Orientada a Objetos (POO)

- Patrón Modelo Vista Controlador (MVC)

- Árboles AVL

- Árboles Binarios de Búsqueda

- Matrices Dispersas Ortogonales

- Listas Enlazadas

- Expresiones Regulares (Regex)

- XML y XPath

- APIs REST

- HTTP Basic Authentication

- Graphviz

- Renderizado SVG

- Internacionalización (i18n)

- Git Flow

- Arquitectura por Capas

---

# Universidad

**Universidad de San Carlos de Guatemala**

Facultad de Ingeniería

Escuela de Ciencias y Sistemas

Introducción a la Programación y Computación II



# Bitacora Personal por Integrante:

### **Alessandro Emanuel Gutiérrez Boc - 202403823**

Durante el desarrollo del proyecto participé principalmente en el diseño e implementación de la **matriz dispersa ortogonal**, desarrollando su estructura base, las operaciones de inserción, búsqueda, eliminación y el manejo de enlaces entre nodos. Posteriormente adapté la matriz para soportar coordenadas reales de las antenas y realicé ajustes para garantizar su correcto funcionamiento e integración con el resto del sistema.

Además, fui el responsable del **módulo de reportes con Graphviz**, desarrollando e integrando los tres reportes solicitados por el proyecto: el **Reporte 1** (estado de memoria de los TDAs), el **Reporte 2** (trazabilidad de la ruta de retransmisión) y el **Reporte 3** (estado unificado de los buffers satelitales). También trabajé en la mejora de su diseño visual, optimizando la distribución de los elementos, la representación gráfica de la información y corrigiendo errores detectados durante las pruebas.

Como parte del desarrollo de la interfaz, diseñé la **identidad visual del proyecto**, creando la paleta de colores utilizada en la aplicación y aplicándola de forma consistente en las distintas vistas para ofrecer una interfaz más uniforme, moderna y agradable. Asimismo, realicé mejoras visuales en los módulos del sistema, ajustando estilos, componentes y la presentación de la información para mejorar la experiencia del usuario.

Adicionalmente, participé en la implementación de la **carga e ingesta inicial de archivos XML**, colaboré en la mejora de validaciones, corregí errores derivados de la integración entre ramas y apoyé en la estabilización general del proyecto durante la fase final de desarrollo.

---

### **Gerson Aarón Matta Aguilar - 202403711**

Durante el desarrollo del proyecto participé en la implementación de las **validaciones del sistema**, desarrollando reglas mediante expresiones regulares para la carga masiva de archivos XML, validaciones estructurales, control de identificadores duplicados y verificación de los distintos datos ingresados, como identificadores, direcciones IP, coordenadas y demás atributos requeridos por el proyecto. Asimismo, colaboré en la integración de estas validaciones con los diferentes módulos del sistema, garantizando la consistencia de la información antes de ser almacenada en memoria.

También desarrollé e integré las estructuras correspondientes al **Árbol AVL** para el registro de satélites y al **Árbol Binario de Búsqueda (BST/ABB)** utilizado por el sistema, implementando su lógica de inserción, recorridos y operaciones principales, además de integrarlas con el proceso de carga masiva y el almacenamiento en memoria. Adicionalmente, implementé el **TDA LogAuditoría** mediante una lista enlazada simple, incorporando el registro cronológico de eventos, la búsqueda de registros y la integración del historial con la interfaz del sistema para facilitar el seguimiento de las operaciones realizadas.

Asimismo, participé activamente en el desarrollo del **módulo Buffer**, implementando mejoras en el proceso de encolado y desencolado de mensajes, fortaleciendo las validaciones asociadas al envío de paquetes, optimizando el manejo del buffer satelital y agregando la generación automática de códigos hexadecimales para identificar de forma única cada mensaje. También colaboré en la corrección de errores relacionados con el funcionamiento del buffer, la integración de estas mejoras con el resto del sistema y el perfeccionamiento de la lógica de transmisión de mensajes.

En la etapa final del proyecto trabajé en el **módulo de comunicación distribuida y simulación**, desarrollando el servicio de transmisión de mensajes entre instancias mediante la API REST y el mecanismo de intercambio entre los puertos de ambas constelaciones. Además, implementé el motor de simulación y el procesamiento por ticks, incorporando el seguimiento de eventos, el despacho de mensajes y las validaciones necesarias para garantizar el correcto funcionamiento del sistema. Finalmente, participé en la integración y estabilización general del proyecto, realizando ajustes y correcciones para asegurar el funcionamiento conjunto de todos los módulos antes de la entrega final.

---

### **Sergio Roberto Gudiel Sian - 201404365**

Durante el desarrollo del proyecto participé principalmente en el desarrollo de la **interfaz gráfica del sistema**, implementando la estructura de navegación entre los diferentes módulos mediante ASP.NET Core MVC. Diseñé y conecté las vistas correspondientes a la matriz, satélites, antenas, AVL, Buffer y el módulo de pruebas de la API, mejorando la experiencia de navegación y la integración con los controladores.

Participe durante el encolado de mensajes y mejoras en la persistencia de datos. También participé en la integración de la API REST para realizar pruebas desde la interfaz web

Finalmente, implementé el proceso de **internacionalización (i18n)** de la aplicación, aplicando la traducción de la barra de navegación, botones y distintas vistas del sistema, incluyendo la matriz, los reportes y el módulo de la API. Además, elaboré la documentación del proyecto mediante la redacción del **Manual Técnico** y el **Manual de Usuario**, apoyando en la preparación de los entregables finales.

---

> Proyecto desarrollado con fines académicos para el curso de Introducción a la Programación y Computación II (IPC2), aplicando estructuras de datos implementadas manualmente, arquitectura MVC y simulación distribuida en ASP.NET Core.
