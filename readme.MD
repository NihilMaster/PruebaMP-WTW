# API REST - Gestión de Productos y Pedidos

## 🚀 Despliegue y Ejecución

1.  **Abrir Solución:** Cargar `src/Api/Api.csproj` en Visual Studio 2022.
2.  **Conexión:** Verificar `appsettings.json` (DefaultConnection) apunte a su instancia SQL Server.
3.  **Base de Datos:** En Package Manager Console ejecutar:
    ```powershell
    Update-Database
    ```
    *(Esto crea la BD y ejecuta el Seed Data con 5 productos)*.
4.  **Iniciar API:** Seleccionar perfil **http** y presionar **F5**.
    *   Swagger: `http://localhost:5037/swagger`

## 🧪 Pruebas y Cliente

*   **Opción Recomendada (Postman):** Importar `Client-PostmanExport.json`. Ejecutar carpeta `03_Scripts_Demo` para validar flujo completo y errores.
*   **Opción Alternativa (Consola):** El proyecto `Client/` está incluido como referencia de implementación. Para garantizar estabilidad durante la evaluación, se sugiere usar la colección de Postman configurada.

## 📦 Entregables

*   **API:** Código fuente completo (Controllers, Entities, DTOs, Infrastructure).
*   **Persistencia:** Migraciones EF Core aplicables y Seed Data automático.
*   **Cliente:** Colección Postman exportada con variables y scripts de validación.
*   **Documentación:** Este archivo README.

## ⚠️ Consideraciones

*   **Puerto:** Configurado en `http://localhost:5037` (Perfil http).
*   **Errores:** Respuestas JSON estandarizadas (400, 404, 409).