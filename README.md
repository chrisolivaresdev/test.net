# Prueba Técnica - Programador Web (.NET) 🚀

Este proyecto es una aplicación web desarrollada bajo un esquema puro de **ASP.NET clásico (Web Site) con C#** y **SQL Server 2019**, optimizada para su ejecución nativa en **Visual Studio 2015**.

Cumple con todos los requerimientos funcionales solicitados, destacando la **ausencia total de Componentes de Servidor** (`<asp:...>`). El diseño y la interacción se basan en **HTML5, CSS3, JavaScript, jQuery, jQuery UI y subrutinas AJAX** conectadas a funciones `.WebMethod` en el servidor.

---

## 🛠️ Requisitos del Sistema

1. **Microsoft Visual Studio 2015** (o superior).
2. **Microsoft SQL Server 2019** (Express, Developer o Enterprise).
3. **SQL Server Management Studio (SSMS)**.

---

## 🗄️ Paso 1: Base de Datos (SQL Server)

1. Abre **SSMS** y conéctate a tu instancia local.
2. Abre el archivo `database.sql` incluido en la raíz del proyecto.
3. Ejecuta el script (**F5**). Este creará:
   - La base de datos `PruebaTecnicaDB`.
   - Tablas `Usuarios`, `EstadoCivil` y `SEVECLIE`.
   - Procedimientos almacenados para el login y el mantenimiento CRUD integral.

---

## ⚙️ Paso 2: Configuración del Proyecto (Web.config)

Asegúrate de que la cadena de conexión coincida con tu servidor local:
1. Abre `Web.config`.
2. En la sección `<connectionStrings>`, ajusta el parámetro `Data Source`:
   - *Ejemplo:* `Data Source=localhost\SQLEXPRESS01;` o `Data Source=(local);`.
3. El proyecto ya incluye las redirecciones necesarias para librerías de reportes en la sección `<runtime>`.

---

## 🖥️ Paso 3: Abrir y Ejecutar en Visual Studio 2015

Dado que es un proyecto de tipo **Sitio Web**, el proceso correcto es:

1. Inicia **Visual Studio 2015**.
2. Ve a **Archivo > Abrir > Sitio Web...** (File > Open > Web Site...).
3. Selecciona la carpeta raíz del proyecto.
4. Si el sistema te pregunta si deseas actualizar el destino de .NET, selecciona **"No actualizar"** o **"Mantener versión actual"** para asegurar compatibilidad total con VS2015.
5. Presiona **F5** para compilar e iniciar el servidor web interno (IIS Express).

---

## 🔑 Credenciales de Acceso

- **Usuario:** `admin`
- **Contraseña:** `admin123`

---

## ✨ Elementos Adicionales Implementados (Punto 12)

Para dar un valor agregado profesional, se añadieron las siguientes funcionalidades:

1. **Dashboard de Estadísticas:** Panel superior con contadores en tiempo real (Total Clientes, Hombres, Mujeres) que se actualiza vía AJAX.
2. **Sistema de Notificaciones Toast:** Mensajes elegantes que aparecen en la esquina superior para confirmar acciones (Guardar, Eliminar) sin interrumpir el flujo.
3. **Diálogos de Confirmación Modernos:** Al eliminar un registro, se utiliza un modal de **jQuery UI** estilizado con colores de advertencia, eliminando los `alert()` nativos.
4. **Overlay de Carga (Loader):** Un spinner visual que aparece durante las peticiones AJAX para mejorar la experiencia de usuario.


## 📚 Arquitectura del Proyecto (Capas)

- **/App_Code/**:
  - **Entities**: Objetos de transferencia de datos (DTO).
  - **DataAccess (DAL)**: Clase `DbHelper.cs` con lógica ADO.NET pura.
  - **Logic (BLL)**: Clase `BLL.cs` que orquestra las reglas de negocio.
- **/Scripts/app.js**: Pipeline completo de interacción Front-End (AJAX, DOM, Validaciones).
- **/Styles/style.css**: Diseño UX/UI minimalista y responsivo.
- **ReporteClientes.rdlc**: Diseño de reporte para el Report Viewer.

---

> [!NOTE]  
> Este proyecto utiliza **Control de Caché vía Versionamiento** en las llamadas de activos (JS/CSS) para asegurar que los cambios se vean reflejados inmediatamente en el navegador durante las pruebas.
