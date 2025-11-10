using System;
using System.Collections.Generic;
using CampusNet.Model;
using CampusNet.View;

namespace CampusNet.Controller
{
    public class GraphController
    {
        private Graph graph;
        private GraphView view;

        public GraphController()
        {
            graph = new Graph();
            view = new GraphView();
        }

        public void Run()
        {
            Console.WriteLine("========= CAMPUSNET - Red Social Académica =========");
            
            // Caso de uso 1: Construcción del grafo
            ConstruirGrafo();
            view.MostrarListaAdyacencia(graph.GetAdjacencyList(), graph);

            // Caso de uso 2: Recorridos
            Recorridos();

            // Caso de uso 3: Consultas sociales
            ConsultasSociales();

            // Caso de uso 4: Operaciones CRUD
            OperacionesCRUD();
        }

        private void ConstruirGrafo()
        {
            Console.WriteLine("\n====== CONSTRUCCIÓN DEL GRAFO ======");
            
            // Insertar al menos 12 usuarios con roles variados
            graph.NuevoUsuario("U001", "Ana García", "estudiante");
            graph.NuevoUsuario("U002", "Carlos López", "profesor");
            graph.NuevoUsuario("U003", "María Rodríguez", "egresado");
            graph.NuevoUsuario("U004", "Pedro Sánchez", "estudiante");
            graph.NuevoUsuario("U005", "Laura Martínez", "profesor");
            graph.NuevoUsuario("U006", "Jorge Pérez", "estudiante");
            graph.NuevoUsuario("U007", "Sofía Fernández", "egresado");
            graph.NuevoUsuario("U008", "Miguel Torres", "profesor");
            graph.NuevoUsuario("U009", "Elena Díaz", "estudiante");
            graph.NuevoUsuario("U010", "Roberto Castro", "egresado");
            graph.NuevoUsuario("U011", "Claudia Ruiz", "estudiante");
            graph.NuevoUsuario("U012", "Andrés Gómez", "profesor");

            // Insertar al menos 18 relaciones de seguimiento
            // Asegurando al menos 2 usuarios con grado de salida ≥ 4
            graph.AgregarArista("U002", "U001"); // Carlos sigue a Ana
            graph.AgregarArista("U002", "U004"); // Carlos sigue a Pedro
            graph.AgregarArista("U002", "U006"); // Carlos sigue a Jorge
            graph.AgregarArista("U002", "U009"); // Carlos sigue a Elena
            graph.AgregarArista("U002", "U011"); // Carlos sigue a Claudia

            graph.AgregarArista("U005", "U001"); // Laura sigue a Ana
            graph.AgregarArista("U005", "U003"); // Laura sigue a María
            graph.AgregarArista("U005", "U007"); // Laura sigue a Sofía
            graph.AgregarArista("U005", "U010"); // Laura sigue a Roberto
            graph.AgregarArista("U005", "U012"); // Laura sigue a Andrés

            // Asegurando al menos 1 ciclo dirigido (A → B → C → A)
            graph.AgregarArista("U001", "U004"); // Ana sigue a Pedro
            graph.AgregarArista("U004", "U006"); // Pedro sigue a Jorge
            graph.AgregarArista("U006", "U001"); // Jorge sigue a Ana (ciclo: U001 → U004 → U006 → U001)

            // Asegurando al menos 2 nodos sin seguidores (grado de entrada 0)
            graph.AgregarArista("U003", "U007"); // María sigue a Sofía
            graph.AgregarArista("U007", "U010"); // Sofía sigue a Roberto
            graph.AgregarArista("U008", "U009"); // Miguel sigue a Elena
            graph.AgregarArista("U009", "U011"); // Elena sigue a Claudia
            graph.AgregarArista("U010", "U012"); // Roberto sigue a Andrés
        }

        private void Recorridos()
        {
            Console.WriteLine("\n====== RECORRIDOS ======");
            
            // BFS desde 3 usuarios distintos
            var bfsResults = graph.BFS("U002");
            view.MostrarBFSResultado("U002", bfsResults, graph);

            var bfsResults2 = graph.BFS("U001");
            view.MostrarBFSResultado("U001", bfsResults2, graph);

            var bfsResults3 = graph.BFS("U005");
            view.MostrarBFSResultado("U005", bfsResults3, graph);

            // DFS completo
            var dfsResults = graph.DFS();
            view.MostrarDFSResultado(dfsResults, graph);
        }

        private void ConsultasSociales()
        {
            Console.WriteLine("\n====== CONSULTAS SOCIALES ======");
            
            // Usuarios sin seguidores (grado de entrada 0)
            var usersWithoutFollowers = graph.UsuarioSinSeguidores();
            view.MostrarUsuarioSinSeguidores(usersWithoutFollowers, graph);

            // Usuarios influyentes (grado de entrada más alto)
            var influentialUsers = graph.UsuarioMasInfluyente();
            view.MostrarUsuarioMasSeguido(influentialUsers, graph);

            // Usuarios más activos (grado de salida más alto)
            var activeUsers = graph.UsuarioMasActivo();
            view.MostrarUsuarioMasActivo(activeUsers, graph);

            // Verificar si A puede llegar a B (alcanzabilidad mediante BFS)
            view.MostrarAlcanzabilidad("U001", "U006", graph.RutaNodos("U001", "U006"), graph);
            view.MostrarAlcanzabilidad("U003", "U001", graph.RutaNodos("U003", "U001"), graph);
        }

        private void OperacionesCRUD()
        {
            Console.WriteLine("\n====== OPERACIONES CRUD ======");

            // Agregar usuario
            graph.NuevoUsuario("U013", "Patricia Vega", "estudiante");
            view.MostrarUsuarioAgregado("U013", graph);

            // Agregar relación
            graph.AgregarArista("U013", "U001");
            view.MostrarAristaAgregada("U013", "U001", graph);

            // Actualizar usuario
            graph.ActualizarUsuario("U013", "Patricia Torres", "estudiante");
            view.MostrarUsuarioActualizado("U013", graph);

            // Eliminar relación
            graph.EliminarArista("U001", "U004");
            view.MostrarAristaEliminada("U001", "U004", graph);

            // Eliminar usuario
            graph.EliminarUsuario("U001");
            view.MostrarUsuarioEliminado("U001", graph);

            // Mostrar lista actualizada
            view.MostrarListaAdyacencia(graph.GetAdjacencyList(), graph);
        }
    }
}