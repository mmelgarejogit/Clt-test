# Prueba Técnica – .NET Minimal API

## Descripción
Este proyecto corresponde a una Prueba Técnica desarrollada utilizando **.NET Minimal API**.

La solución implementa los siguientes módulos:
- CRUD de Usuarios
- CRUD de Direcciones asociadas a Usuarios
- CRUD de Monedas
- Endpoint de conversión de divisas

La arquitectura del proyecto utiliza:
- Minimal APIs
- Patrón CQRS (Commands y Queries)
- FluentValidation para validaciones
- Middleware de autenticación mediante API Key
- Entity Framework Core con base de datos SQLite

---

## Tecnologías Utilizadas
- .NET
- ASP.NET Core Minimal API
- Entity Framework Core
- SQLite
- FluentValidation

---

## Requisitos
- .NET SDK instalado
- SQLite (base de datos local)

---

## Cómo Ejecutar el Proyecto

1. Restaurar las dependencias:
```bash
dotnet restore
```
2. Aplicar migraciones de la base de datos:
```bash
dotnet ef database update
```
3. Ejecutar la aplicación:
```bash
dotnet run
```
4. Acceder a la API en http://localhost:5086.
5. Header de autenticación
    - X-API-KEY: clt-test-api-key

##Ejemplos de Pruebas por Consola (PowerShell)

- Variables base:
``` powershell
$baseUrl = "http://localhost:5086"
$headers = @{ "X-API-KEY" = "clt-test-api-key" }
```
- Crear Usuario
``` powershell
Invoke-RestMethod -Method Post -Uri "$baseUrl/users" -Headers $headers -ContentType "application/json" `
-Body '{"name":"Juan Perez","email":"juan@mail.com","password":"123456"}'
```
- Listar Usuarios
``` powershell
Invoke-RestMethod -Method Get -Uri "$baseUrl/users" -Headers $headers
```
- Crear Dirección para un Usuario
``` powershell
Invoke-RestMethod -Method Post -Uri "$baseUrl/users/1/addresses" -Headers $headers -ContentType "application/json" `
-Body '{"street":"Av. Principal 123","city":"Asuncion","country":"Paraguay","zipCode":"1200"}'
```
- Conversión de Moneda
``` powershell
Invoke-RestMethod -Method Post -Uri "$baseUrl/currency/convert" -Headers $headers -ContentType "application/json" `
-Body '{"fromCurrencyCode":"USD","toCurrencyCode":"PYG","amount":100}'
```
