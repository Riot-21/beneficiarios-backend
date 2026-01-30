# Beneficiarios Backend

API REST desarrollada con **ASP.NET Core** sobre **.NET 10**, orientada a la gestión de beneficiarios.

---

Estructura del proyecto
````
beneficiarios-backend/
│
├── beneficiarios-backend.slnx
├── beneficiarios-backend/
│   ├── Controllers/
│   ├── Services/
│   ├── Models/
│   ├── Program.cs
│   └── appsettings.json
│
└── README.md
````

## Tecnologias utilizadas
1. ASP.NET Core
2. .NET 10
3. Entity Framework Core

## Instrucciones de instalacion
Preparar la BD SQL Server 

Clonar el proyecto 
````
git clone https://github.com/tu-usuario/beneficiarios-backend.git
cd beneficiarios-backend
````

Configurar conexion en ``appsettings.json``
````
"ConnectionStrings": {
  "conexion": "Server=DESKTOP-UQKKCKS;Database=bd_beneficiarios;Integrated Security=True;TrustServerCertificate=True"
}
````

Levantar el proyecto y probar endpoints en Postman
- Ejemplo de endpoint: `` http://localhost:5159/api/Documentos``
- Response:
````
[
    {
        "id": 1,
        "nombre": "DNI",
        "abreviatura": "DNI",
        "pais": "Perú",
        "longitud": 8,
        "soloNumeros": true
    },
    {
        "id": 2,
        "nombre": "Pasaporte",
        "abreviatura": "PAS",
        "pais": "Perú",
        "longitud": 9,
        "soloNumeros": false
    },
    {
        "id": 3,
        "nombre": "Carnet de extranjeria",
        "abreviatura": "CE",
        "pais": "Perú",
        "longitud": 12,
        "soloNumeros": false
    }
]

````
