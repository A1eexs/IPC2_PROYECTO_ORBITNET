# 🛰️ OrbitNet-NetCore

## Manual Técnico

> **Curso:** Introduccion A La Programaciòn Y Computaciòn 2
>
> **Proyecto:** OrbitNet-NetCore
>
> **Lenguaje:** C#
>
> **Framework:** ASP.NET Core MVC

---

## 📑 Índice

<!-- TOC -->
- [🛰️ OrbitNet-NetCore](#️-orbitnet-netcore)
  - [Manual Técnico](#manual-técnico)
  - [📑 Índice](#-índice)
  - [¿Qué es OrbitNet-NetCore?](#qué-es-orbitnet-netcore)
  - [Características principales](#características-principales)
  - [Flujo general de funcionamiento](#flujo-general-de-funcionamiento)
- [Arquitectura del Sistema](#arquitectura-del-sistema)
  - [Diagrama General de Arquitectura](#diagrama-general-de-arquitectura)
- [📥 Proceso de Carga del Archivo XML](#-proceso-de-carga-del-archivo-xml)
- [Tecnologías Utilizadas](#tecnologías-utilizadas)
- [Organización del Proyecto](#organización-del-proyecto)
  - [Controllers](#controllers)
  - [Models](#models)
  - [Views](#views)
  - [Services](#services)
  - [Data Structures](#data-structures)
  - [wwwroot](#wwwroot)
  - [Resources](#resources)
  - [Program.cs](#programcs)
  - [appsettings.json](#appsettingsjson)
- [Estructuras de Datos Implementadas](#estructuras-de-datos-implementadas)
- [Árbol AVL](#árbol-avl)
  - [Diagrama del Árbol AVL](#diagrama-del-árbol-avl)
- [Matriz Ortogonal](#matriz-ortogonal)
  - [Diagrama de la Matriz Ortogonal](#diagrama-de-la-matriz-ortogonal)
- [Buffer de Mensajes](#buffer-de-mensajes)
  - [Diagrama del Buffer de Mensajes](#diagrama-del-buffer-de-mensajes)
- [Registro de Auditoría](#registro-de-auditoría)
  - [Diagrama del Registro de Auditoría](#diagrama-del-registro-de-auditoría)
- [Relación entre las estructuras de datos](#relación-entre-las-estructuras-de-datos)
- [Comunicación Distribuida](#comunicación-distribuida)
- [Arquitectura de Comunicación](#arquitectura-de-comunicación)
- [API REST](#api-rest)
  - [Flujo General de Comunicación](#flujo-general-de-comunicación)
- [Flujo de Enrutamiento de Mensajes](#flujo-de-enrutamiento-de-mensajes)
- [Generación de Reportes](#generación-de-reportes)
- [Internacionalización](#internacionalización)
- [Validaciones](#validaciones)
- [Seguridad](#seguridad)
- [Diagramas UML](#diagramas-uml)
- [Diagramas de Flujo](#diagramas-de-flujo)
  - [**Figura .** Diagrama de flujo de Orbinet.](#figura--diagrama-de-flujo-de-orbinet)
- [Consideraciones Técnicas](#consideraciones-técnicas)
- [Posibles Mejoras](#posibles-mejoras)
- [Conclusiones](#conclusiones)
- [Referencias](#referencias)

<!-- /TOC -->


---


## ¿Qué es OrbitNet-NetCore?

OrbitNet-NetCore es una aplicación web desarrollada utilizando **ASP.NET Core MVC** cuyo objetivo es simular una red distribuida de satélites capaces de intercambiar información mediante servicios REST. Cada instancia del sistema representa un puerto espacial independiente, el cual administra sus propios satélites, eventos y registros de comunicación.

El sistema permite cargar configuraciones iniciales mediante archivos XML, administrar la información de la simulación utilizando estructuras de datos implementadas manualmente y ejecutar una simulación basada en *ticks*, durante la cual los satélites intercambian mensajes entre diferentes puertos espaciales.

Como parte de la simulación, el sistema registra cada evento relevante, mantiene un historial de auditoría y genera reportes gráficos utilizando Graphviz para visualizar el estado interno de las principales estructuras de datos.

---

## Características principales

Las funcionalidades implementadas dentro del proyecto incluyen:

* Arquitectura basada en el patrón Modelo-Vista-Controlador (MVC).
* Comunicación distribuida entre diferentes instancias mediante servicios REST.
* Procesamiento de archivos XML para la carga de configuraciones y eventos.
* Administración de la información utilizando estructuras de datos implementadas manualmente.
* Simulación de comunicación entre satélites mediante un sistema de *ticks*.
* Registro de auditoría de los eventos ocurridos durante la ejecución.
* Generación automática de reportes gráficos mediante Graphviz.
* Soporte para internacionalización de la interfaz de usuario.

---

## Flujo general de funcionamiento

De forma general, el funcionamiento del sistema se desarrolla en las siguientes etapas:

1. El usuario carga la configuración inicial utilizando archivos XML.
2. El sistema procesa y almacena la información utilizando las estructuras de datos correspondientes.
3. Se inicia la simulación de la red distribuida.
4. Durante cada *tick* se procesan los eventos programados y se realiza el intercambio de mensajes entre satélites.
5. La comunicación entre puertos se realiza mediante servicios REST.
6. El sistema actualiza las estructuras internas y registra cada evento en el historial de auditoría.
7. Finalmente, el usuario puede generar reportes gráficos para visualizar el estado de las estructuras de datos y el comportamiento de la simulación.

---

# Arquitectura del Sistema

La aplicación **OrbitNet-NetCore** fue desarrollada siguiendo el patrón de arquitectura **Modelo - Vista - Controlador (MVC)** proporcionado por ASP.NET Core. Esta arquitectura permite separar las responsabilidades de cada componente del sistema, facilitando el mantenimiento, la escalabilidad y la organización del código fuente.

El patrón MVC divide la aplicación en tres capas principales:

* **Modelo (Model):** representa la información del sistema y las estructuras de datos utilizadas durante la simulación.
* **Vista (View):** corresponde a la interfaz gráfica desarrollada mediante Razor Views, permitiendo la interacción del usuario con la aplicación.
* **Controlador (Controller):** recibe las solicitudes del usuario, coordina el procesamiento de la información y comunica las vistas con la lógica del sistema.

Gracias a esta separación de responsabilidades, el proyecto mantiene una estructura organizada que facilita la incorporación de nuevas funcionalidades y la reutilización del código.

---

## Diagrama General de Arquitectura

<div align="center">

![Diagrama MVC](img/Tecnico/arquitectura_mvc.png)

**Figura 1.** Diagrama de Arquitectura MVC.

</div>

La arquitectura implementada permite que cada solicitud realizada desde la interfaz web sea procesada por un controlador específico, el cual coordina la lógica necesaria utilizando los servicios del sistema y las estructuras de datos implementadas manualmente. Finalmente, la información procesada es enviada nuevamente a la vista correspondiente para ser presentada al usuario.

---
# 📥 Proceso de Carga del Archivo XML

Antes de iniciar la simulación, el sistema requiere cargar un archivo XML que contiene la configuración inicial de la red de puertos espaciales. Durante este proceso se realizan diversas validaciones para garantizar la integridad de la información antes de almacenarla en las estructuras de datos implementadas.

El proceso incluye la selección del archivo, la validación de su formato y estructura, la lectura de la información contenida y la inicialización de las estructuras necesarias para el funcionamiento de la aplicación.

<div align="center">

![Proceso de Carga XML](img/tecnico/carga_xml.png)

**Figura 2. Diagrama de actividades del proceso de carga del archivo XML.**

</div>

Las principales actividades realizadas durante este proceso son:

- Selección del archivo XML por parte del usuario.
- Validación del formato y estructura del documento.
- Lectura de la información de configuración.
- Creación e inicialización de las estructuras de datos.
- Inserción de la información en el Árbol AVL y la Matriz Ortogonal.
- Inicialización del Buffer de Mensajes.
- Registro de la operación en el Log de Auditoría.
- Confirmación de la carga correcta o notificación de errores al usuario.

Este flujo garantiza que únicamente archivos con una estructura válida sean procesados por el sistema, evitando inconsistencias durante la ejecución de la simulación.

---

# Tecnologías Utilizadas

El desarrollo del proyecto se realizó utilizando diferentes herramientas y tecnologías que permiten implementar tanto la interfaz gráfica como la lógica de negocio y la comunicación distribuida entre servidores.

| Tecnología       | Descripción                                                                     |
| ---------------- | ------------------------------------------------------------------------------- |
| ASP.NET Core MVC | Framework principal utilizado para el desarrollo de la aplicación web.          |
| C#               | Lenguaje de programación utilizado para implementar toda la lógica del sistema. |
| Razor Views      | Motor de plantillas utilizado para construir la interfaz gráfica.               |
| REST API         | Comunicación entre diferentes instancias del sistema mediante servicios HTTP.   |
| XML              | Formato utilizado para la carga de configuraciones y eventos de simulación.     |
| Graphviz         | Generación de reportes gráficos de las estructuras de datos.                    |
| HTML5            | Construcción de la interfaz de usuario.                                         |
| CSS3             | Estilos visuales de la aplicación.                                              |
| JavaScript       | Funcionalidades dinámicas dentro de la interfaz.                                |
| Bootstrap        | Diseño responsivo y organización visual de la aplicación.                       |

---

# Organización del Proyecto

El proyecto fue organizado siguiendo la estructura recomendada para aplicaciones ASP.NET Core MVC. Cada carpeta agrupa archivos con responsabilidades específicas, permitiendo una mejor organización del código y facilitando su mantenimiento.

De manera general, la estructura del proyecto es la siguiente:

```text
OrbitNet-NetCore
│
├── Controllers
├── Models
├── Views
├── Services
├── DataStructures
├── wwwroot
├── Resources
├── Properties
├── Program.cs
└── appsettings.json
```

Cada uno de estos directorios cumple una función específica dentro del sistema.

## Controllers

La carpeta **Controllers** contiene los controladores encargados de atender las solicitudes realizadas por los usuarios desde la interfaz web.

Cada controlador recibe las peticiones HTTP, procesa la información correspondiente y devuelve la vista adecuada o la respuesta solicitada por el cliente.

Entre sus principales responsabilidades se encuentran:

* Gestionar la carga de archivos XML.
* Iniciar la simulación.
* Procesar las solicitudes REST.
* Coordinar la generación de reportes.
* Administrar la comunicación entre las vistas y la lógica del sistema.

---

## Models

La carpeta **Models** almacena las clases que representan las entidades utilizadas durante la simulación.

Estas clases encapsulan la información correspondiente a satélites, mensajes, eventos, puertos espaciales y demás elementos utilizados por la aplicación.

Los modelos funcionan como estructuras de transporte de información entre los diferentes componentes del sistema.

---

## Views

Las vistas fueron desarrolladas utilizando **Razor**, permitiendo construir una interfaz web dinámica para la interacción con el usuario.

Desde las vistas es posible:

* Cargar archivos XML.
* Visualizar la información procesada.
* Ejecutar la simulación.
* Consultar reportes.
* Navegar entre las diferentes funcionalidades del sistema.

---

## Services

La carpeta **Services** concentra la mayor parte de la lógica de negocio de la aplicación.

En esta capa se implementan los procesos responsables de:

* Procesamiento de archivos XML.
* Administración de estructuras de datos.
* Simulación por *ticks*.
* Enrutamiento de mensajes.
* Comunicación entre puertos.
* Generación de reportes.

La separación de esta lógica permite mantener controladores más simples y favorece la reutilización del código.

---

## Data Structures

Uno de los aspectos más importantes del proyecto es la implementación manual de las estructuras de datos requeridas por el enunciado.

Estas estructuras permiten administrar eficientemente la información utilizada durante la simulación y constituyen el núcleo del funcionamiento interno del sistema.

Entre ellas se encuentran:

* Árbol AVL.
* Matriz Ortogonal.
* Buffer de Mensajes.
* Registro de Auditoría.

Cada una será descrita detalladamente en los capítulos posteriores.

---

## wwwroot

La carpeta **wwwroot** contiene todos los recursos estáticos utilizados por la aplicación.

Entre ellos se encuentran:

* Hojas de estilo CSS.
* Archivos JavaScript.
* Imágenes.
* Iconos.
* Bibliotecas externas.

Estos recursos son enviados directamente al navegador cuando el usuario accede a la aplicación.

---

## Resources

La carpeta **Resources** almacena los archivos utilizados para la internacionalización de la aplicación.

Mediante estos recursos es posible mostrar la interfaz en diferentes idiomas sin modificar el código fuente, facilitando la adaptación del sistema a distintos entornos de uso.

---

## Program.cs

El archivo **Program.cs** constituye el punto de entrada principal de la aplicación.

En este archivo se realiza la configuración inicial del sistema, incluyendo el registro de servicios, configuración de middleware, definición de rutas y puesta en funcionamiento del servidor web de ASP.NET Core.

---

## appsettings.json

Este archivo almacena los parámetros generales de configuración de la aplicación.

Entre otros aspectos, permite definir configuraciones relacionadas con el entorno de ejecución, puertos de comunicación y demás parámetros necesarios para el correcto funcionamiento del sistema.

---

# Estructuras de Datos Implementadas

Uno de los principales objetivos del proyecto fue la implementación manual de diversas estructuras de datos, las cuales constituyen el núcleo del funcionamiento interno de la aplicación. Cada estructura fue seleccionada para resolver un problema específico dentro de la simulación distribuida de satélites.

Las estructuras implementadas permiten organizar eficientemente la información, optimizar las operaciones de búsqueda y mantener un flujo ordenado de los mensajes generados durante la simulación.

---

# Árbol AVL

El Árbol AVL es un árbol binario de búsqueda auto balanceado utilizado para almacenar información que requiere búsquedas rápidas y eficientes.

Cada vez que se inserta o elimina un elemento, el árbol verifica automáticamente su factor de equilibrio y, si es necesario, realiza las rotaciones correspondientes para conservar una altura balanceada.

Gracias a este comportamiento, las operaciones de búsqueda, inserción y eliminación mantienen una complejidad aproximada de **O(log n)**.

Dentro del proyecto, esta estructura permite administrar la información manteniendo tiempos de acceso eficientes incluso cuando la cantidad de datos aumenta durante la simulación.

## Diagrama del Árbol AVL

<div align="center">

![Diagrama AVL](img/Tecnico/clases_avl.png)

**Figura 3.** Diagrama de clases del Árbol AVL.

</div>

El siguiente diagrama muestra la estructura de clases utilizada para implementar el árbol AVL y las relaciones existentes entre cada uno de sus componentes.

---

# Matriz Ortogonal

La Matriz Ortogonal constituye una estructura bidimensional enlazada utilizada para representar información organizada mediante filas y columnas.

Cada nodo mantiene referencias hacia sus vecinos horizontales y verticales, permitiendo recorrer la estructura en múltiples direcciones sin necesidad de utilizar arreglos tradicionales.

Dentro del proyecto esta estructura facilita la organización espacial de la información utilizada durante la simulación de la red de satélites.

Entre sus principales ventajas se encuentran:

* Inserción dinámica de nodos.
* Recorrido horizontal y vertical.
* Organización eficiente de datos bidimensionales.
* Facilidad para generar representaciones gráficas mediante Graphviz.

## Diagrama de la Matriz Ortogonal
<div align="center">

![Diagrama Matriz](img/Tecnico/matriz_otrogonal.png)

**Figura 4.** Diagrama de clases de la matriz Ortogonal.

</div>

---

# Buffer de Mensajes

El Buffer de Mensajes es la estructura responsable de almacenar temporalmente los mensajes generados durante la comunicación entre satélites y puertos espaciales.

Su objetivo principal consiste en garantizar que los mensajes permanezcan disponibles mientras esperan ser procesados durante los diferentes *ticks* de la simulación.

El buffer permite mantener un flujo ordenado de información evitando pérdidas de mensajes durante el intercambio entre diferentes instancias del sistema.

Entre las operaciones realizadas sobre esta estructura se encuentran:

* Inserción de nuevos mensajes.
* Consulta del siguiente mensaje disponible.
* Eliminación de mensajes procesados.
* Visualización gráfica mediante Graphviz.

## Diagrama del Buffer de Mensajes

<div align="center">

![Diagrama Buffer](img/Tecnico/buffer_mensajes.png)

**Figura 5.** Diagrama de clases del Buffer mesajes.

</div>

---

# Registro de Auditoría

El sistema mantiene un registro de auditoría encargado de almacenar cronológicamente los eventos importantes ocurridos durante la simulación.

Cada acción significativa realizada por el sistema puede quedar registrada, permitiendo reconstruir posteriormente la secuencia de eventos ejecutados.

Entre los eventos registrados pueden encontrarse:

* Inicio de la simulación.
* Carga de archivos XML.
* Procesamiento de eventos.
* Envío de mensajes.
* Recepción de mensajes.
* Generación de reportes.
* Finalización de procesos.

Este historial facilita el análisis del comportamiento del sistema y constituye una herramienta importante para tareas de depuración y seguimiento.

## Diagrama del Registro de Auditoría
<div align="center">

![Diagrama Log](img/Tecnico/log_auditoria.png)

**Figura 6.** Diagrama de clases del Log de Auditoria.

</div>

---

# Relación entre las estructuras de datos

Aunque cada estructura cumple una función específica dentro del sistema, todas trabajan de manera conjunta durante la ejecución de la simulación.

El flujo general puede resumirse de la siguiente manera:

1. La información inicial es cargada desde archivos XML.
2. Los datos son almacenados utilizando las estructuras correspondientes.
3. Durante cada *tick* se consultan las estructuras necesarias para determinar las acciones a ejecutar.
4. Los mensajes generados son enviados al Buffer de Mensajes.
5. Cada evento importante es registrado en el Log de Auditoría.
6. Finalmente, el usuario puede generar reportes gráficos para visualizar el estado interno de cada estructura.

Esta integración permite que el sistema mantenga una organización eficiente de la información y facilite el procesamiento de los eventos distribuidos.

# Comunicación Distribuida

Una de las principales características de OrbitNet-NetCore es la capacidad de simular una red distribuida de puertos espaciales. Cada instancia de la aplicación funciona de manera independiente, administrando sus propios satélites, eventos y estructuras de datos, mientras mantiene la capacidad de intercambiar información con otras instancias mediante servicios REST.

Este mecanismo permite representar un entorno distribuido donde cada puerto espacial puede enviar y recibir mensajes, manteniendo sincronizada la información necesaria para el desarrollo de la simulación.

La comunicación entre servidores se realiza utilizando el protocolo HTTP, permitiendo el intercambio de datos de forma desacoplada y escalable.

---

# Arquitectura de Comunicación

<div align="center">

![Diagrama Crossport](img/Tecnico/crossport.png)

**Figura 7.** Diagrama Crossport de de comunicacion.

</div>

Como se observa en el diagrama anterior, cada puerto espacial mantiene su propia lógica de procesamiento y únicamente comparte la información necesaria mediante solicitudes HTTP, evitando dependencias directas entre las diferentes instancias del sistema.

Este enfoque facilita la simulación de una red distribuida y permite ampliar el sistema incorporando nuevos puertos sin modificar la arquitectura existente.

---

# API REST

La comunicación entre los diferentes puertos espaciales se implementó mediante una API REST desarrollada utilizando ASP.NET Core.

Cada servicio expone los endpoints necesarios para permitir el intercambio de información entre las diferentes instancias del sistema.

Las solicitudes REST permiten transmitir información relacionada con:

* Mensajes entre satélites.
* Eventos de simulación.
* Información de puertos.
* Actualización de estados.
* Sincronización de datos.

La utilización de una arquitectura REST facilita la interoperabilidad entre servidores y permite mantener una comunicación desacoplada utilizando formatos estándar.

---

## Flujo General de Comunicación

El proceso de intercambio de información sigue la siguiente secuencia:

1. Un puerto espacial genera un mensaje durante la simulación.
2. El mensaje es almacenado temporalmente en el Buffer de Mensajes.
3. El sistema determina el puerto destino.
4. Se realiza una solicitud HTTP hacia el servidor correspondiente.
5. El servidor receptor procesa la información recibida.
6. El mensaje es almacenado dentro de sus estructuras internas.
7. Finalmente se registra el evento dentro del Log de Auditoría.

Este procedimiento garantiza que cada mensaje siga un recorrido controlado antes de incorporarse a la simulación del puerto destino.

---

# Flujo de Enrutamiento de Mensajes
<div align="center">

![Diagrama De flujo](img/Tecnico/flujo_enrutamiento.png)

**Figura 8.** Diagrama de flujo de Orbinet.

</div>

---
El diagrama representa el proceso completo mediante el cual un mensaje es generado, validado, transmitido y finalmente procesado por otro puerto espacial.

Durante este procedimiento intervienen tanto las estructuras de datos internas como los servicios REST responsables de la comunicación distribuida.

---

# Generación de Reportes

Con el objetivo de facilitar el análisis del funcionamiento interno del sistema, OrbitNet-NetCore incorpora la generación automática de reportes gráficos utilizando Graphviz.

Cada estructura de datos implementada puede representarse visualmente mediante un grafo, permitiendo observar su organización interna y verificar el correcto funcionamiento de los algoritmos implementados.

Los reportes generados corresponden a las principales estructuras utilizadas durante la simulación.

Entre ellos se encuentran:

* Árbol AVL.
* Matriz Ortogonal.
* Buffer de Mensajes.
* Registro de Auditoría.

La generación automática de estos diagramas constituye una herramienta útil para tareas de depuración, validación y análisis del comportamiento del sistema.

---

# Internacionalización

El proyecto incorpora soporte para múltiples idiomas mediante el mecanismo de localización proporcionado por ASP.NET Core.

Los textos mostrados dentro de la interfaz son obtenidos desde archivos de recursos, permitiendo modificar el idioma del sistema sin realizar cambios sobre la lógica de la aplicación.

Este enfoque mejora la experiencia del usuario y facilita la adaptación del sistema a diferentes entornos.

---

# Validaciones

Con el propósito de garantizar la integridad de la información procesada, el sistema incorpora diversas validaciones durante la carga y procesamiento de datos.

Entre las principales validaciones implementadas se encuentran:

* Verificación del formato de archivos XML.
* Validación de datos obligatorios.
* Comprobación de estructuras antes de procesar la simulación.
* Validación de solicitudes REST recibidas.
* Control de errores durante la comunicación entre puertos.

Estas validaciones permiten reducir errores durante la ejecución y mejorar la estabilidad general de la aplicación.

---

# Seguridad

La comunicación entre los diferentes servicios contempla mecanismos de validación para garantizar que únicamente las solicitudes válidas sean procesadas por el sistema.

Asimismo, el manejo de excepciones permite detectar errores de comunicación, evitando interrupciones inesperadas durante la simulación distribuida.

La separación de responsabilidades implementada mediante la arquitectura MVC también contribuye a mantener una estructura organizada y facilita la incorporación de mecanismos adicionales de seguridad en futuras versiones del sistema.

---
# Diagramas UML

Los diagramas UML desarrollados durante el diseño del proyecto permiten representar de forma gráfica la organización interna del sistema y la relación existente entre sus principales componentes.

Estos diagramas facilitan la comprensión de la arquitectura implementada y sirven como apoyo para futuras tareas de mantenimiento o ampliación del software.

Durante el desarrollo del proyecto se elaboraron los siguientes diagramas:

* Arquitectura MVC.
* Diagrama de Clases del Árbol AVL.
* Diagrama de Clases de la Matriz Ortogonal.
* Diagrama del Buffer de Mensajes.
* Diagrama del Registro de Auditoría.

Cada uno de ellos representa una parte importante del funcionamiento interno de la aplicación y complementa la documentación técnica presentada en este manual.

---

# Diagramas de Flujo
<div align="center">

![Diagrama De flujo](img/Tecnico/diagrama_flujo_sim.png)

**Figura .** Diagrama de flujo de Orbinet.
---
Además de los diagramas UML, se desarrollaron diagramas de flujo para representar gráficamente algunos de los procesos más importantes del sistema.

Estos diagramas describen la secuencia de operaciones realizadas durante la simulación y facilitan la comprensión del comportamiento interno de la aplicación.

Entre ellos se encuentra:

* Flujo de Enrutamiento de Mensajes.

La representación gráfica de estos procesos permite comprender de manera sencilla el recorrido que sigue la información desde su generación hasta su procesamiento final.

---

# Consideraciones Técnicas

Durante el desarrollo del proyecto se procuró mantener una arquitectura modular que facilitara la separación de responsabilidades entre los diferentes componentes del sistema.

La utilización del patrón MVC permitió organizar adecuadamente la lógica de negocio, la presentación y el acceso a la información, favoreciendo la mantenibilidad del código.

Asimismo, la implementación manual de las estructuras de datos permitió comprender su funcionamiento interno y adaptarlas a las necesidades específicas de la simulación distribuida.

El uso de servicios REST proporcionó un mecanismo flexible para la comunicación entre diferentes instancias del sistema, permitiendo representar una arquitectura distribuida de manera sencilla y escalable.

Finalmente, la generación automática de reportes mediante Graphviz facilitó la validación visual del comportamiento de las estructuras implementadas.

---

# Posibles Mejoras

Aunque el sistema cumple con los objetivos establecidos para el proyecto, existen diversas mejoras que podrían incorporarse en futuras versiones.

Entre ellas se pueden mencionar:

* Incorporar autenticación más robusta para los servicios REST.
* Implementar persistencia de información mediante una base de datos.
* Permitir la conexión dinámica de nuevos puertos espaciales.
* Optimizar el procesamiento de eventos concurrentes.
* Incorporar monitoreo en tiempo real del estado de la simulación.
* Mejorar la visualización de estadísticas mediante gráficos interactivos.

Estas mejoras permitirían ampliar las capacidades del sistema y facilitar su evolución hacia una aplicación de mayor escala.

---

# Conclusiones

El desarrollo del proyecto OrbitNet-NetCore permitió aplicar de manera práctica diversos conceptos relacionados con estructuras de datos, programación orientada a objetos, arquitectura MVC y comunicación distribuida mediante servicios REST.

La implementación manual de las estructuras de datos constituyó uno de los principales retos del proyecto, permitiendo comprender su funcionamiento y aplicarlas en un escenario real de simulación.

La utilización de Graphviz facilitó la representación visual de las estructuras implementadas, mientras que la organización modular del proyecto favoreció la mantenibilidad y escalabilidad del código.

En conjunto, el sistema desarrollado cumple con los objetivos planteados en el enunciado del proyecto y constituye una solución funcional para la simulación distribuida de una red de satélites.

---

# Referencias

* PlantUML.com
* Documentación oficial de ASP.NET Core.
* Documentación oficial de Graphviz.
* Documentación oficial de C#.
* Material de apoyo proporcionado durante el curso Organización y Programación de Lenguajes 2.

---
