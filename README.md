# CampusNet - Red Social Académica

## Descripción
CampusNet es un módulo interno que simula una red social dirigida de usuarios académicos, donde cada usuario puede seguir a otros usuarios, pero esa relación no necesariamente es recíproca.

## Características
- Grafo dirigido representando relaciones de seguimiento
- Tres roles de usuarios: estudiante, profesor, egresado
- Operaciones CRUD completas
- Recorridos BFS y DFS
- Análisis de métricas sociales

## Arquitectura
- **Model**: Clases Vertex, Edge y Graph con lista de adyacencia
- **View**: Impresión en consola
- **Controller**: Lógica de negocio y coordinación

## Requisitos
- .NET 6.0 o superior

## Ejecución
- docker build
- docker run

## Autor
- Felipe Clavijo

