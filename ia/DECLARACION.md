# Declaración de uso de inteligencia artificial

## Declaración del equipo

Sí utilizamos inteligencia artificial como apoyo durante el desarrollo
del proyecto. La herramienta utilizada fue deepseek, chatgpt y copilot. El tipo de
apoyo varió entre la API y el cliente de escritorio WPF.

## Base de datos y API

Utilizamos IA como apoyo para preparar y ajustar el esquema de MySQL
a partir del modelo conceptual y las reglas de negocio del proyecto.
También la usamos para entender y adaptar la estructura de BloodPressure
al sistema de reportes de mantenimiento.

La IA proporcionó ejemplos de código y explicaciones para implementar
DTOs, validadores, repositorios, servicios, controladores y mappers.
La consultamos durante el desarrollo del inicio de sesión, el cambio
obligatorio de contraseña temporal, la administración de departamentos
y catálogos, y el flujo de reportes con comentarios e historial.

También usamos IA para revisar si las rutas, los permisos por rol y las
respuestas de la API coincidían con lo que necesitaba el cliente WPF.
El equipo decidió qué propuestas incorporar y qué cambios quedaban
fuera del alcance de la entrega.

## Cliente de escritorio WPF

La implementación inicial de los Helpers, Models, Services y ViewModels
fue escrita por el integrante responsable del cliente, sin utilizar IA
para generar esos componentes.

Durante esa etapa, se consultó a la IA para renombrar clases, objetos
y otros identificadores en inglés. El propósito fue practicar el uso
de nombres en inglés y mantener una convención de nombres más uniforme
en el código.

Una vez integrado el cliente con la API, también utilizamos IA para
revisar el proyecto y diagnosticar errores de compilación. En concreto,
la IA identificó que los ViewModels llamaban a métodos de
MaintenanceApiService sin pasar el parámetro CancellationToken que
las firmas exigían. La IA propuso y preparó una versión corregida del
archivo con ese parámetro opcional. Después se incorporó la corrección
y se comprobó que la solución volvía a compilar.

## Responsabilidad sobre la entrega

Como equipo, asumimos la responsabilidad por el código, la base de datos
y el funcionamiento del sistema entregado.