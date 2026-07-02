# 🛰️ Manual de Usuario

## Proyecto OrbitNet-NetCore

### Introduccion A La Computacion Y programacion 2

---

## 📑 Índice

<!-- TOC -->
- [🛰️ Manual de Usuario](#️-manual-de-usuario)
  - [Proyecto OrbitNet-NetCore](#proyecto-orbitnet-netcore)
    - [Introduccion A La Computacion Y programacion 2](#introduccion-a-la-computacion-y-programacion-2)
  - [📑 Índice](#-índice)
- [Introducción](#introducción)
- [Requisitos del Sistema](#requisitos-del-sistema)
- [Inicio del Sistema](#inicio-del-sistema)
- [Carga del Archivo de Configuración](#carga-del-archivo-de-configuración)
- [Carga del Archivo de Eventos](#carga-del-archivo-de-eventos)
- [Ejecución de la Simulación](#ejecución-de-la-simulación)
- [Consulta del Buffer de Mensajes](#consulta-del-buffer-de-mensajes)
- [Generación de Reportes](#generación-de-reportes)
  - [Reporte del Árbol AVL](#reporte-del-árbol-avl)
  - [Reporte de la Matriz Ortogonal](#reporte-de-la-matriz-ortogonal)
  - [Reporte del Buffer de Mensajes](#reporte-del-buffer-de-mensajes)
  - [Reporte del Registro de Auditoría](#reporte-del-registro-de-auditoría)
- [Cambio de Idioma](#cambio-de-idioma)
- [Mensaje Desencolado](#mensaje-desencolado)
- [Conclusiones](#conclusiones)

<!-- /TOC -->

---

# Introducción

El presente manual de usuario tiene como objetivo explicar el funcionamiento general de la aplicación **OrbitNet-NetCore**, proporcionando una guía para utilizar las principales funcionalidades implementadas durante el desarrollo del proyecto.

En este documento se describe el procedimiento para cargar la configuración inicial, importar eventos, ejecutar la simulación, consultar las estructuras generadas y visualizar los reportes disponibles dentro del sistema.

---

# Requisitos del Sistema

Para ejecutar correctamente la aplicación se recomienda contar con los siguientes requisitos mínimos:

* Sistema Operativo Windows 10 o superior.
* Navegador web actualizado (Microsoft Edge, Google Chrome o Mozilla Firefox).
* ASP.NET Core Runtime instalado.
* Archivos XML de configuración y eventos.
* Graphviz instalado para la generación de reportes (si aplica).

---

# Inicio del Sistema

Una vez iniciada la aplicación, el usuario visualizará la pantalla principal del sistema. Desde esta interfaz es posible acceder a todas las funcionalidades disponibles, incluyendo la carga de archivos, ejecución de la simulación y generación de reportes.

<div align="center">

![Pantalla principal](img/usuario/02_carga_configuracion.png)

**Figura 1. Pantalla principal del sistema.**

</div>

El menú principal concentra las opciones necesarias para operar la aplicación durante toda la simulación.

---

# Carga del Archivo de Configuración

Antes de iniciar la simulación es necesario cargar el archivo XML que contiene la configuración inicial del sistema.

Para realizar esta operación se deben seguir los siguientes pasos:

1. Presionar el botón correspondiente para cargar el archivo.
2. Seleccionar el archivo XML de configuración.
3. Confirmar la carga del archivo.
4. Esperar el mensaje de confirmación.

<div align="center">

![Configuración](img/usuario/03_configuracion_cargada.png)

**Figura 2. Configuración cargada correctamente.**

</div>

Una vez finalizado este proceso, el sistema almacena la información utilizando las estructuras de datos correspondientes y queda preparado para recibir el archivo de eventos.

---

# Carga del Archivo de Eventos

Después de cargar la configuración inicial, el usuario deberá importar el archivo XML que contiene los eventos que serán procesados durante la simulación.

<div align="center">

![Eventos](img/usuario/04_carga_eventos.png.png)

**Figura 3. Carga del archivo de eventos.**

</div>

Una vez procesado el archivo, el sistema queda listo para iniciar la simulación.

# Ejecución de la Simulación

Una vez cargados correctamente los archivos de configuración y eventos, el usuario puede ejecutar la simulación desde la interfaz principal del sistema.

Durante la ejecución, el sistema procesa los eventos de acuerdo con los *ticks* definidos en el archivo de entrada, actualizando las estructuras de datos y realizando el intercambio de mensajes entre los diferentes puertos espaciales.

<div align="center">

![Ticks](img/usuario/06_ticks.png)

**Figura 4. Ejecución de la simulación mediante ticks.**

</div>

El usuario puede observar el avance de la simulación y el procesamiento progresivo de los eventos.

---

# Consulta del Buffer de Mensajes

Durante la simulación, los mensajes generados son almacenados temporalmente en el Buffer de Mensajes antes de ser procesados.

Esta sección permite visualizar el estado actual del buffer y verificar el recorrido de los mensajes dentro del sistema.

<div align="center">

![Buffer](img/usuario/07_buffer.png)

**Figura 5. Visualización del Buffer de Mensajes.**

</div>

La información mostrada permite comprobar que los mensajes están siendo administrados correctamente durante la ejecución de la simulación.

---

# Generación de Reportes

OrbitNet-NetCore permite generar diferentes reportes gráficos para visualizar las estructuras de datos implementadas.

Desde la sección de reportes, el usuario puede seleccionar el tipo de estructura que desea visualizar.

<div align="center">

![Reportes](img/usuario/09_reportes.png)

**Figura 6. Menú de generación de reportes.**

</div>

Los reportes disponibles son los siguientes.

## Reporte del Árbol AVL

<div align="center">

![AVL](img/usuario/10_reporte_avl.png)

**Figura 7. Reporte gráfico del Árbol AVL.**

</div>

Este reporte muestra la estructura balanceada del árbol y permite verificar la correcta organización de los datos almacenados.

---

## Reporte de la Matriz Ortogonal

<div align="center">

![Matriz](img/usuario/11_reporte_matriz.png)

**Figura 8. Reporte gráfico de la Matriz Ortogonal.**

</div>

El reporte representa la distribución bidimensional de la información administrada por la aplicación.

---

## Reporte del Buffer de Mensajes

<div align="center">

![Buffer](img/usuario/12_reporte_buffer.png)

**Figura 9. Reporte gráfico del Buffer de Mensajes.**

</div>

Este reporte permite observar gráficamente el contenido almacenado dentro del buffer durante la simulación.

---

## Reporte del Registro de Auditoría

<div align="center">

![Auditoria](img/usuario/13_reporte_auditoria.png)

**Figura 10. Reporte gráfico del Registro de Auditoría.**

</div>

El reporte presenta los eventos registrados por el sistema durante la ejecución de la simulación, permitiendo consultar el historial de operaciones realizadas.

---

# Cambio de Idioma

La aplicación incorpora soporte para múltiples idiomas, permitiendo modificar el lenguaje de la interfaz sin afectar el funcionamiento del sistema.

El cambio de idioma puede realizarse desde la esquina superior derecha de la aplicación.

<div align="center">

![Idioma](img/usuario/14_idioma.png)

**Figura 11. Selección del idioma de la aplicación.**

</div>

Al seleccionar un idioma diferente, los textos de la interfaz son actualizados automáticamente utilizando los recursos de internacionalización del proyecto.

---

# Mensaje Desencolado

Al finalizar el procesamiento de los eventos, el sistema muestra el resultado del desencolado de los mensajes procesados durante la simulación.

<div align="center">

![Mensaje desencolado](img/usuario/15_sistema_final.png)

**Figura 12. Resultado final del procesamiento de mensajes.**

</div>

Esta vista permite verificar que la simulación ha concluido correctamente y que los mensajes almacenados en el buffer fueron procesados según el comportamiento esperado.

---

# Conclusiones

El sistema OrbitNet-NetCore proporciona una interfaz sencilla para administrar la simulación distribuida de satélites, permitiendo cargar configuraciones, ejecutar eventos, visualizar el estado de las estructuras de datos y generar reportes gráficos de apoyo.

La organización de la interfaz facilita el acceso a las principales funcionalidades del sistema y permite realizar el proceso completo de simulación de manera ordenada y comprensible para el usuario.

Con este manual, cualquier usuario puede seguir el flujo básico de utilización de la aplicación sin necesidad de conocer detalles sobre la implementación interna del proyecto.

---
