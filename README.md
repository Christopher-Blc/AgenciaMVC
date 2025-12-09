# 🌍 TravelWorld – Sistema de Gestión de Reservas (MVC - WinForms)

Aplicación de escritorio desarrollada en **C# con Windows Forms** siguiendo el **patrón MVC (Modelo–Vista–Controlador)** para la gestión de clientes, viajes y reservas de una agencia de viajes ficticia llamada **TravelWorld**.

Este proyecto forma parte de una actividad del ciclo **DAM (Desarrollo de Aplicaciones Multiplataforma)**.

---

## 📌 Funcionalidades principales

✅ Gestión completa de **Clientes** (CRUD)  
✅ Gestión completa de **Viajes** (CRUD)  
✅ Creación y cancelación de **Reservas**  
✅ Validación de plazas disponibles  
✅ Devolución de plazas al cancelar una reserva  
✅ Listado de reservas:
- Por cliente  
- Por viaje  
- General  
✅ Validaciones de datos obligatorias

---

## 🧠 Arquitectura del proyecto (MVC)

La aplicación está organizada en **tres capas bien diferenciadas**:

### 🔹 1. MODELO  
Contiene:
- Entidades: `Clientes`, `Viajes`, `Reservas`
- `AgenciaViajesEntities` (DbContext)
- Repositorios:
  - `ClientesRepositorio`
  - `ViajesRepositorio`
  - `ReservasRepositorio`
- Relaciones 1–N:
  - Clientes → Reservas  
  - Viajes → Reservas  
👉 En el Modelo **NO hay validaciones**, solo acceso a la base de datos.

### 🔹 2. CONTROLADOR (APIs)  
Contiene la **lógica del negocio y validaciones**:
- `ClientesAPI`
- `ViajesAPI`
- `ReservasAPI`

Aquí se valida:
- Campos obligatorios (`IsNullOrWhiteSpace`)
- Email con formato válido  
- Precio > 0  
- Plazas ≥ 0  
- Existencia de cliente y viaje  
- Disponibilidad de plazas  
- Lógica de creación y cancelación de reservas  

👉 El controlador **lanza excepciones** y **nunca usa `MessageBox`**.

### 🔹 3. VISTA (WinForms)  
Incluye los formularios:
- `frmInicio`
- `frmClientes`
- `frmViajes`
- `frmReservas`

La Vista se encarga de:
- Leer datos de los controles  
- Validar **TIPOS** de datos (`TryParse`)  
- Llamar a las APIs del controlador  
- Mostrar datos en `DataGridView`  
- Mostrar errores mediante `MessageBox`  

👉 La Vista **NO valida reglas de negocio**.

---

## ✅ Validaciones implementadas

- Email con formato válido  
- Precio debe ser mayor que 0  
- Las plazas no pueden ser negativas  
- No se permite reservar si no hay plazas  
- Al cancelar una reserva, la plaza se devuelve automáticamente  
- Todos los campos obligatorios deben rellenarse  

---

## 🗄 Base de Datos (SQL Server)

Nombre de la base de datos: **AgenciaViajes**

Estructura:
- Tabla `Clientes`
- Tabla `Viajes`
- Tabla `Reservas`

Relaciones:
- Clientes → Reservas  
- Viajes → Reservas  

Script de creación:
CREATE DATABASE AgenciaViajes;

---

## 🛠 Tecnologías usadas

- Lenguaje: **C#**
- Interfaz: **Windows Forms**
- Base de datos: **SQL Server**
- ORM: **Entity Framework**
- Patrón: **MVC**
- IDE: **Visual Studio**

---

## ▶️ Ejecución del proyecto

1. Crear la base de datos `AgenciaViajes` con el script SQL.  
2. Configurar la cadena de conexión.  
3. Ejecutar la solución desde Visual Studio.  
4. Usar el menú principal (`frmInicio`) para acceder a:
   - Clientes
   - Viajes
   - Reservas

---

## 🎯 Objetivo del proyecto

Desarrollar una aplicación completa aplicando:
- Programación orientada a objetos  
- Arquitectura MVC  
- Uso de Entity Framework  
- Validaciones correctas por capas  
- Gestión de datos real con base de datos  

---

## 👨‍🎓 Autor

Proyecto desarrollado como práctica académica del ciclo **DAM (Desarrollo de Aplicaciones Multiplataforma)**.

---

✅ Proyecto completo  
✅ Cumple el patrón MVC  
✅ Listo para entrega  
