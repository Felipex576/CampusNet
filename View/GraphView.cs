using System;
using System.Collections.Generic;
using CampusNet.Model;

namespace CampusNet.View
{
    public class GraphView
    {
        public void MostrarListaAdyacencia(Dictionary<string, List<string>> adjacencyList, Graph graph)
        {
            Console.WriteLine("\n=== LISTA DE ADYACENCIA ===");
            foreach (var kvp in adjacencyList)
            {
                var user = graph.ObtenerUsuario(kvp.Key);
                Console.Write($"  {user} -> ");
                if (kvp.Value.Count == 0)
                {
                    Console.WriteLine("ninguno");
                }
                else
                {
                    var followingNames = new List<string>();
                    foreach (var followingId in kvp.Value)
                    {
                        var followingUser = graph.ObtenerUsuario(followingId);
                        followingNames.Add($"{followingUser.Name}");
                    }
                    Console.WriteLine(string.Join(", ", followingNames));
                }
            }
            Console.WriteLine();
        }

        public void MostrarBFSResultado(string startUserId, List<string> bfsResult, Graph graph)
        {
            var startUser = graph.ObtenerUsuario(startUserId);
            Console.WriteLine($"BFS desde {startUser.Name}:");
            Console.WriteLine("  Orden de visita: " + string.Join(" -> ", 
                bfsResult.ConvertAll(id => graph.ObtenerUsuario(id).Name)));
            Console.WriteLine($"  Vértices alcanzados: {bfsResult.Count}");
            Console.WriteLine();
        }

        public void MostrarDFSResultado(List<string> dfsResult, Graph graph)
        {
            Console.WriteLine("DFS completo:");
            Console.WriteLine("  Orden de descubrimiento: " + string.Join(" -> ", 
                dfsResult.ConvertAll(id => graph.ObtenerUsuario(id).Name)));
            Console.WriteLine($"  Total de vértices visitados: {dfsResult.Count}");
            Console.WriteLine();
        }

        public void MostrarUsuarioSinSeguidores(List<string> usersWithoutFollowers, Graph graph)
        {
            Console.WriteLine("=== USUARIOS SIN SEGUIDORES ===");
            if (usersWithoutFollowers.Count == 0)
            {
                Console.WriteLine("  No hay usuarios sin seguidores.");
            }
            else
            {
                foreach (var userId in usersWithoutFollowers)
                {
                    var user = graph.ObtenerUsuario(userId);
                    Console.WriteLine($"  {user}");
                }
            }
            Console.WriteLine();
        }

        public void MostrarUsuarioMasSeguido(List<string> influentialUsers, Graph graph)
        {
            Console.WriteLine("=== USUARIOS MÁS INFLUYENTES (más seguidores) ===");
            if (influentialUsers.Count == 0)
            {
                Console.WriteLine("  No hay usuarios influyentes.");
            }
            else
            {
                foreach (var userId in influentialUsers)
                {
                    var user = graph.ObtenerUsuario(userId);
                    var followersCount = graph.GradoEntrada(userId);
                    Console.WriteLine($"  {user} - {followersCount} seguidores");
                }
            }
            Console.WriteLine();
        }

        public void MostrarUsuarioMasActivo(List<string> activeUsers, Graph graph)
        {
            Console.WriteLine("=== USUARIOS MÁS ACTIVOS (más seguidos) ===");
            if (activeUsers.Count == 0)
            {
                Console.WriteLine("  No hay usuarios activos.");
            }
            else
            {
                foreach (var userId in activeUsers)
                {
                    var user = graph.ObtenerUsuario(userId);
                    var followingCount = graph.GradoSalida(userId);
                    Console.WriteLine($"  {user} - sigue a {followingCount} usuarios");
                }
            }
            Console.WriteLine();
        }

        public void MostrarAlcanzabilidad(string startUserId, string endUserId, bool isReachable, Graph graph)
        {
            var startUser = graph.ObtenerUsuario(startUserId);
            var endUser = graph.ObtenerUsuario(endUserId);
            Console.WriteLine($"¿{startUser.Name} puede llegar a {endUser.Name}?: {(isReachable ? "Sí" : "No")}");
            Console.WriteLine();
        }

        public void MostrarUsuarioAgregado(string userId, Graph graph)
        {
            var user = graph.ObtenerUsuario(userId);
            Console.WriteLine($"Usuario agregado: {user}");
        }

        public void MostrarUsuarioEliminado(string userId, Graph graph)
        {
            Console.WriteLine($"Usuario eliminado: {userId}");
        }

        public void MostrarUsuarioActualizado(string userId, Graph graph)
        {
            var user = graph.ObtenerUsuario(userId);
            Console.WriteLine($"Usuario actualizado: {user}");
        }

        public void MostrarAristaAgregada(string fromId, string toId, Graph graph)
        {
            var fromUser = graph.ObtenerUsuario(fromId);
            var toUser = graph.ObtenerUsuario(toId);
            Console.WriteLine($"Relación agregada: {fromUser.Name} -> {toUser.Name}");
        }

        public void MostrarAristaEliminada(string fromId, string toId, Graph graph)
        {
            var fromUser = graph.ObtenerUsuario(fromId);
            var toUser = graph.ObtenerUsuario(toId);
            Console.WriteLine($"Relación eliminada: {fromUser.Name} -> {toUser.Name}");
        }

        public void MostrarMensaje(string message)
        {
            Console.WriteLine(message);
        }
    }
}