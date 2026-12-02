# Historias de usuario - Farmacia Salud+ (copiar a Jira / Azure DevOps)

| # | Historia | Criterios de aceptación | Criterios de rechazo |
|---|---|---|---|
| HU1 | Como farmacéutico quiero iniciar sesión para acceder al sistema | Credenciales válidas -> entra al inventario de medicamentos | Clave/usuario inválido -> mensaje de error y permanece en login |
| HU2 | Como farmacéutico quiero registrar un medicamento | Nombre (1-50), precio (0.01-999999), cantidad (0-1000) válidos -> se guarda | Nombre vacío o de 51 caracteres, precio/cantidad fuera de rango -> mensaje de error |
| HU3 | Como farmacéutico quiero ver el inventario | Muestra nombre, precio y cantidad (stock bajo en rojo) | Sin sesión -> redirige a login |
| HU4 | Como farmacéutico quiero editar un medicamento | Datos válidos -> se actualiza | Precio <= 0 o datos inválidos -> error, no cambia |
| HU5 | Como farmacéutico quiero eliminar un medicamento | Confirma -> desaparece de la lista | Cancela -> el medicamento permanece |

Pruebas: HU#_Feliz_*, HU#_Negativa_*, HU#_Limites_* (15 en total) en FarmaciaTests/Pruebas.cs.
