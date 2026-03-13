# MonitorFechaCaducidad

Sistema de monitoreo operativo utilizado en planta para el control y visualización de inventario, surtido y estado de productos dentro del sistema **GAB_Irapuato**.

La aplicación consulta información directamente desde **SQL Server** y permite visualizar datos consolidados relacionados con:

* Inventario
* Surtido
* Tarimas
* Cajas por producto
* Información de recibos
* Datos operativos del día

El sistema es utilizado diariamente por personal operativo para supervisar el flujo de producto dentro de la planta.

---

# Tipo de aplicación

Aplicación **Desktop (Windows Forms)** desarrollada en **C# (.NET Framework)**.

Tecnologías utilizadas:

* C#
* .NET Framework
* Windows Forms
* SQL Server
* ADO.NET
* Microsoft Excel Interop

---

# Arquitectura general

La aplicación sigue un modelo simple de arquitectura **cliente directo a base de datos**.

```
Usuario
   │
   │
Aplicación WinForms
   │
   │ ADO.NET
   │
SQL Server (GAB_Irapuato)
```

No existe capa intermedia de API.

---

# Estructura del proyecto

```
MonitorFechaCaducidad
│
├── Program.cs
│   Punto de entrada de la aplicación
│
├── Form1.cs
│   Lógica principal del sistema
│
├── Form1.Designer.cs
│   Definición visual del formulario
│
└── MonitorFechaCaducidad.csproj
    Configuración del proyecto
```

---

# Componentes principales

## Program.cs

Contiene el **punto de entrada de la aplicación**.

Responsabilidades:

* Inicializar la aplicación Windows Forms
* Validar IP del equipo
* Crear conexión a SQL Server
* Lanzar el formulario principal

```csharp
Application.Run(new Form1());
```

También define variables globales utilizadas durante la ejecución del sistema.

---

## Form1.cs

Es el **núcleo funcional del sistema**.

Responsabilidades principales:

* Conexión a SQL Server
* Consulta de inventario
* Consulta de surtido
* Procesamiento de datos operativos
* Visualización en interfaz gráfica
* Cálculo de métricas de inventario

Se utilizan múltiples `DataTable` para manejar la información:

* Inventario
* Surtido
* Semanas
* Peso por producto
* Datos teóricos
* Inventario de base de datos

---

# Conexión a base de datos

La aplicación utiliza **SQL Server** mediante `SqlConnection`.

La cadena de conexión se obtiene desde:

```csharp
Utilerias.Class1.ConnectionString
```

Base de datos principal:

```
GAB_Irapuato
```

Ejemplo de consulta utilizada por el sistema:

```sql
SELECT RECIBO, PROD_CLAVE, TARIMA, SUM(CAJAS) as CAJAS
FROM tb_det_embarque
WHERE DateCaptura >= @fecha
AND Estatus = 'A'
GROUP BY PROD_CLAVE, RECIBO, TARIMA
```

---

# Tablas utilizadas

Algunas de las tablas consultadas por el sistema incluyen:

* `tb_det_embarque`
* `tb_det_split`
* `tb_det_trazabilidad`
* `tb_cat_producto`
* `tb_cat_envases`
* `tb_mstr_fechainvfisico`

Estas tablas pertenecen a la base de datos operativa de planta.

---

# Dependencias externas

El sistema utiliza librerías externas como:

## Excel Interop

```csharp
Microsoft.Office.Interop.Excel
```

Utilizado para generación o manipulación de archivos Excel.

---

## Librerías internas

El sistema depende de componentes internos del ecosistema GAB:

* `Utilerias.Class1`
* `FrmMensaje`

Estas librerías proporcionan:

* Validación de IP
* Manejo de cadenas de conexión
* Ventanas de mensajes personalizadas

---

# Requisitos de ejecución

Para ejecutar el sistema se requiere:

* Windows
* .NET Framework compatible
* Acceso a la red interna de la empresa
* Acceso a SQL Server
* Microsoft Excel instalado (si se utilizan exportaciones)

---

# Flujo general de operación

1. El usuario inicia la aplicación
2. Se valida la IP del equipo
3. Se establece conexión con SQL Server
4. Se obtienen datos de inventario y surtido
5. Se procesan métricas operativas
6. Se muestran resultados en pantalla

---

# Estado del proyecto

Este sistema se encuentra **en producción** y es utilizado diariamente por el personal de planta.

Debido a nuevas necesidades operativas, se encuentra en proceso de evaluación una **posible migración hacia una arquitectura web multiplataforma**, manteniendo este sistema como referencia funcional.

---

# Notas

* El sistema fue desarrollado como solución operativa directa para planta.
* No cuenta con arquitectura de servicios ni API intermedia.
* El acceso a base de datos es directo desde la aplicación.

---

# Tipo de proyecto

```
LEGACY SYSTEM
Sistema operativo actualmente en producción
```

Este repositorio representa la versión actual del sistema utilizada en planta.

---

# Mantenimiento

Sistema mantenido por el equipo de desarrollo interno.
