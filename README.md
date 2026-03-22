# Examen Bansi — Sistema de Mantenimiento de Catálogo

**Autor:** Alejandro Galvan  
**Fecha:** 2026  
**Versión:** 1.0

---

## Descripción

Aplicación multicapa desarrollada en C# con .NET que permite realizar el mantenimiento completo (alta, baja y modificación) de un catálogo en base de datos.

---

## Arquitectura de la solución

```
FrontExamen  (WinForms)
      │
      │  usa
      ▼
ApiExamen.dll  (Biblioteca de clases .NET Framework)
      │
      ├──── Stored Procedures (ADO.NET)
      │              │
      │              ▼
      │         SQL Server
      │
      └──── WebService (HTTP)
                     │
                     ▼
              WsApiExamen (ASP.NET Core Web API)
                     │
                     ▼
               Entity Framework
                     │
                     ▼
                SQL Server
```

---

## Proyectos de la solución

| Proyecto | Tipo | Descripción |
|----------|------|-------------|
| `ApiExamen` | Biblioteca de clases (.NET Framework) | Librería principal con clase `clsExamen`. Implementa acceso via SP o WebService |
| `WsApiExamen` | ASP.NET Core Web API | WebService REST con Entity Framework y transaccionalidad |
| `FrontExamen` | Windows Forms (.NET Framework) | Pantalla de captura con DataGrid, colores alternos y switch SP/WS |

---

## Requisitos previos

- Visual Studio 2022 o superior
- .NET Framework 4.7.2 o superior
- .NET 10.0 SDK
- SQL Server Express (`.\SQLEXPRESS`)
- SQL Server Management Studio (SSMS)

---

## Instalación y configuración

### 1. Base de datos

Abre SQL Server Management Studio y ejecuta los scripts en este orden:

```
1. Scripts_database.sql      — Crea la base de datos BdiExamen, la tabla tblExamen y Crea los 4 Stored Procedures
```

Los scripts se encuentran en la carpeta `/Scripts` de la solución.

### 2. WebService

El WebService usa la siguiente cadena de conexión configurada en `WsApiExamen/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "BdiExamenConnection": "Server=.\\SQLEXPRESS;Database=BdiExamen;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Si tu instancia de SQL Server tiene un nombre diferente, actualiza el valor de `Server=` en ese archivo.

### 3. Compilar la solución

1. Abre `ExamenBansi.sln` en Visual Studio
2. Clic en **Build → Rebuild Solution**
3. Verifica que todos los proyectos compilen sin errores

---

## Cómo ejecutar la aplicación

### Opción A — Usando Stored Procedures (sin WebService)

1. Asegúrate de que SQL Server Express esté corriendo
2. Establece `FrontExamen` como proyecto de inicio:
   - Clic derecho sobre `FrontExamen` → **Set as Startup Project**
3. Presiona **F5**
4. En la pantalla deja **desmarcada** la casilla "Usar WebService"

### Opción B — Usando el WebService

1. Primero inicia el WebService:
   - Clic derecho sobre `WsApiExamen` → **Debug → Start new instance**
   - Verifica que corra en `http://localhost:5291`
2. Luego inicia el Front:
   - Clic derecho sobre `FrontExamen` → **Debug → Start new instance**
3. En la pantalla **marca** la casilla "Usar WebService"

---

## Endpoints del WebService

Base URL: `http://localhost:5291`

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| `POST` | `/api/examen/agregar` | Inserta un nuevo registro |
| `PUT` | `/api/examen/actualizar` | Modifica un registro existente |
| `DELETE` | `/api/examen/eliminar/{id}` | Elimina un registro por Id |
| `GET` | `/api/examen/consultar?nombre=X&descripcion=Y` | Consulta con filtros opcionales |

---

## Uso de la pantalla

| Campo | Descripción |
|-------|-------------|
| idExamen | Número entero mayor a cero. Obligatorio para todas las operaciones |
| Nombre | Texto de hasta 100 caracteres. Obligatorio para Agregar y Actualizar |
| Descripción | Texto de hasta 255 caracteres. Obligatorio para Agregar y Actualizar |

| Botón | Operación | Campos requeridos |
|-------|-----------|-------------------|
| Agregar | Inserta un nuevo registro | Id, Nombre, Descripción |
| Actualizar | Modifica un registro existente | Id, Nombre, Descripción |
| Eliminar | Elimina un registro | Solo Id |
| Consultar | Busca registros con filtros opcionales | Ninguno obligatorio |

> Al hacer clic en una fila del DataGrid los campos se llenan automáticamente.  
> Las filas pares se muestran en azul claro y las impares en blanco.  
> Los mensajes de éxito aparecen en verde y los errores en rojo.

---

## Logs

La librería `ApiExamen.dll` genera automáticamente un archivo de log en la misma carpeta del ejecutable:

```
log_examen.txt
```

Formato de cada entrada:
```
[2026-03-21 10:45:32] INFO  en AgregarViaSP: Registro insertado con Id: 1
[2026-03-21 10:45:55] ERROR en AgregarViaSP: SP retornó error para Id 1: Ya existe un registro con ese Id.
```

---

## Cómo abrir la documentación

La documentación técnica del proyecto fue generada con **Doxygen** a partir de los comentarios XML del código fuente.

### Pasos para abrir la documentación:

1. Navega a la carpeta de la solución
2. Abre la carpeta `Documentacion/html`
3. Haz doble clic en el archivo `index.html`

O desde la terminal en la carpeta raíz de la solución:

```bash
start Documentacion\html\index.html
```

### Regenerar la documentación (opcional):

Si modificas el código y quieres actualizar la documentación:

1. Asegúrate de tener Doxygen instalado (https://www.doxygen.nl/download.html)
2. Abre una terminal en la carpeta raíz de la solución
3. Ejecuta:

```bash
doxygen Doxyfile
```

4. La documentación actualizada estará en `Documentacion/html/index.html`

---

## Estructura de archivos

```
ExamenBansi/
├── ApiExamen/
│   ├── clsExamen.cs          — Clase principal de acceso a datos
│   ├── ExamenModel.cs        — Modelo de datos
│   ├── RespuestaSimple.cs    — Objeto de respuesta de operaciones
│   └── Logger.cs             — Utilidad de registro de eventos
├── WsApiExamen/
│   ├── Controllers/
│   │   └── ExamenController.cs  — Endpoints REST
│   ├── Models/
│   │   ├── Examen.cs            — Entidad de Entity Framework
│   │   ├── ExamenContext.cs     — Contexto de base de datos
│   │   └── RespuestaSimple.cs   — Objeto de respuesta
│   ├── Program.cs               — Configuración del WebService
│   └── appsettings.json         — Cadena de conexión
├── FrontExamen/
│   ├── Form1.cs              — Lógica de la pantalla principal
│   └── Form1.Designer.cs     — Diseño del formulario
├── Scripts/
│   ├── Scripts_database.sql      — Creación de BD, tabla y Stored Procedures
├── Documentacion/
│   └── html/
│       └── index.html        — Documentación generada por Doxygen
├── Doxyfile                  — Configuración de Doxygen
└── README.md                 — Este archivo
```

---

## Tecnologías utilizadas

| Tecnología | Uso |
|-----------|-----|
| C# .NET Framework 4.7.2 | Librería ApiExamen y FrontExamen |
| ASP.NET Core Web API (.NET 10) | WebService WsApiExamen |
| Entity Framework Core | Acceso a datos en el WebService |
| ADO.NET | Acceso a datos via Stored Procedures |
| SQL Server Express | Base de datos |
| Newtonsoft.Json | Serialización JSON en la librería |
| Doxygen | Generación de documentación técnica |
| Windows Forms | Interfaz de usuario |