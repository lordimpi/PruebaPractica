# 📘 Prueba Técnica

Este proyecto implementa una **API Web en .NET 9** con **Entity Framework** y un **Frontend Angular 20** con **Angular Material**, conectados a **SQL Server**.  

---

## 🔹 Requisitos Previos

Asegúrate de tener instaladas las siguientes herramientas en tu entorno local:

- **.NET 9 SDK** → [Descargar](https://dotnet.microsoft.com/download/dotnet/9.0)  
- **SQL Server** (local o remoto) → [Descargar](https://www.microsoft.com/sql-server/sql-server-downloads)  
- **NVM (Node Version Manager)** para gestionar versiones de Node.js  
  - Versión requerida: **Node.js 20.19.0**  
- **Angular CLI (v20)**  
  ```bash
  npm install -g @angular/cli@20
  ```

---

## 🔹 Backend (Web API – .NET 9)

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/usuario/prueba-tecnica.git
   cd prueba-tecnica/PruebaSD.Api
   ```

2. **Configurar la cadena de conexión**  
   En `appsettings.json`, edita la sección `ConnectionStrings`:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=PruebaSD;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

   ⚠️ Ajusta `Server` según tu instancia de SQL Server (`localhost`, `(localdb)\\MSSQLLocalDB`, o IP).

3. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

4. **Aplicar migraciones y crear la base de datos**
   ```bash
   dotnet ef database update
   ```

   ✅ La base de datos se crea automáticamente gracias a **Entity Framework Migrations**.

5. **Ejecutar la API**
   ```bash
   dotnet run
   ```

   La API estará disponible en:  
   - `https://localhost:7173/scalar/v1`  
   - `http://localhost:5017/scalar/v1`  

---

## 🔹 Frontend (Angular 20)

1. **Abrir una nueva terminal y cambiar a la carpeta del frontend**
   ```bash
   cd ../prueba-sd-front
   ```

2. **Seleccionar Node.js 20.19.0 con NVM**
   ```bash
   nvm install 20.19.0
   nvm use 20.19.0
   ```

3. **Instalar dependencias**
   ```bash
   npm install
   ```

4. **Configurar la URL de la API**  
   En `src/environments/environment.development.ts` ajusta:

   ```ts
   export const environment = {
     production: false,
     apiUrl: 'https://localhost:7173/api'
   };
   ```

5. **Ejecutar el frontend**
   ```bash
   ng serve -o
   ```

   La aplicación se abrirá automáticamente en:  
   👉 `http://localhost:4200`

---

## 🔹 Flujo de la aplicación

1. Inicia el **Web API** en .NET 9.  
2. Luego inicia el **Frontend Angular**.  
3. Desde la vista principal:  
   - Pulsa el botón **Consultar Usuarios**.  
   - Los datos se cargarán en una tabla **Angular Material** con paginación.  

---

## 🔹 Notas finales
- El **seeding de usuarios** ya está configurado → al ejecutar la API se insertan registros iniciales automáticamente.  
- Solo necesitas modificar la **cadena de conexión** a tu SQL Server.  
- El proyecto usa:  
  - **Output Caching** en la API  
  - **Angular Material (Azure & Blue theme)** en el frontend  

---

📌 **Versiones utilizadas:**  
- Node.js: **20.19.0**  
- Angular CLI: **20**  
- .NET SDK: **9.0**  
- SQL Server: **2019 o superior**  
