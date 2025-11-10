using System;
using System.Collections.Generic;
using System.Linq;

namespace CampusNet.Model
{
    public class Graph
    {
        private Dictionary<string, User> users;
        private Dictionary<string, List<string>> adjacencyList;

        public Graph()
        {
            users = new Dictionary<string, User>();
            adjacencyList = new Dictionary<string, List<string>>();
        }

        public void NuevoUsuario(string id, string name, string role)
        {
            if (!users.ContainsKey(id))
            {
                users[id] = new User(id, name, role);
                adjacencyList[id] = new List<string>();
            }
        }

        public void EliminarUsuario(string id)
        {
            if (users.ContainsKey(id))
            {
                users.Remove(id);
                adjacencyList.Remove(id);

                // Remove all edges pointing to this user
                foreach (var kvp in adjacencyList.ToList())
                {
                    adjacencyList[kvp.Key] = kvp.Value.Where(x => x != id).ToList();
                }
            }
        }

        public void AgregarArista(string fromId, string toId)
        {
            if (users.ContainsKey(fromId) && users.ContainsKey(toId) && fromId != toId)
            {
                if (!adjacencyList[fromId].Contains(toId))
                {
                    adjacencyList[fromId].Add(toId);
                }
            }
        }

        public void EliminarArista(string fromId, string toId)
        {
            if (adjacencyList.ContainsKey(fromId))
            {
                adjacencyList[fromId].Remove(toId);
            }
        }

        public void ActualizarUsuario(string id, string newName = null, string newRole = null)
        {
            if (users.ContainsKey(id))
            {
                if (newName != null) users[id].Name = newName;
                if (newRole != null) users[id].Role = newRole;
            }
        }

        public User ObtenerUsuario(string id)
        {
            return users.ContainsKey(id) ? users[id] : null;
        }

        public List<User> TotalUsuarios()
        {
            return users.Values.ToList();
        }

        public Dictionary<string, List<string>> GetAdjacencyList()
        {
            return adjacencyList;
        }

        public List<string> ListarSeguidores(string userId)
        {
            var followers = new List<string>();
            foreach (var kvp in adjacencyList)
            {
                if (kvp.Value.Contains(userId))
                {
                    followers.Add(kvp.Key);
                }
            }
            return followers;
        }

        public List<string> ListarSiguiendo(string userId)
        {
            return adjacencyList.ContainsKey(userId) ? adjacencyList[userId] : new List<string>();
        }

        public int GradoEntrada(string userId)
        {
            return ListarSeguidores(userId).Count;
        }

        public int GradoSalida(string userId)
        {
            return adjacencyList.ContainsKey(userId) ? adjacencyList[userId].Count : 0;
        }

        public bool RutaNodos(string startId, string endId)
        {
            if (!users.ContainsKey(startId) || !users.ContainsKey(endId))
                return false;

            var visited = new HashSet<string>();
            var queue = new Queue<string>();
            queue.Enqueue(startId);
            visited.Add(startId);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current == endId)
                    return true;

                foreach (var neighbor in ListarSiguiendo(current))
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return false;
        }

        public List<string> BFS(string startId)
        {
            var result = new List<string>();
            if (!users.ContainsKey(startId)) return result;

            var visited = new HashSet<string>();
            var queue = new Queue<string>();
            queue.Enqueue(startId);
            visited.Add(startId);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                result.Add(current);

                foreach (var neighbor in ListarSiguiendo(current))
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return result;
        }

        public List<string> DFS()
        {
            var result = new List<string>();
            var visited = new HashSet<string>();
            var discoveryOrder = new List<string>();
            var hasCycle = false;

            foreach (var userId in users.Keys)
            {
                if (!visited.Contains(userId))
                {
                    DFSCompleto(userId, visited, discoveryOrder, new HashSet<string>(), ref hasCycle);
                }
            }

            return discoveryOrder;
        }

        private void DFSCompleto(string userId, HashSet<string> visited, List<string> discoveryOrder, 
                             HashSet<string> recursionStack, ref bool hasCycle)
        {
            visited.Add(userId);
            recursionStack.Add(userId);
            discoveryOrder.Add(userId);

            foreach (var neighbor in ListarSiguiendo(userId))
            {
                if (!visited.Contains(neighbor))
                {
                    DFSCompleto(neighbor, visited, discoveryOrder, recursionStack, ref hasCycle);
                }
                else if (recursionStack.Contains(neighbor))
                {
                    hasCycle = true;
                }
            }

            recursionStack.Remove(userId);
        }

        public List<string> UsuarioSinSeguidores()
        {
            var result = new List<string>();
            foreach (var user in users.Keys)
            {
                if (GradoEntrada(user) == 0)
                {
                    result.Add(user);
                }
            }
            return result;
        }

        public List<string> UsuarioMasInfluyente()
        {
            var maxInDegree = -1;
            var result = new List<string>();

            foreach (var user in users.Keys)
            {
                var inDegree = GradoEntrada(user);
                if (inDegree > maxInDegree)
                {
                    maxInDegree = inDegree;
                    result.Clear();
                    result.Add(user);
                }
                else if (inDegree == maxInDegree && maxInDegree > 0)
                {
                    result.Add(user);
                }
            }

            return result;
        }

        public List<string> UsuarioMasActivo()
        {
            var maxOutDegree = -1;
            var result = new List<string>();

            foreach (var user in users.Keys)
            {
                var outDegree = GradoSalida(user);
                if (outDegree > maxOutDegree)
                {
                    maxOutDegree = outDegree;
                    result.Clear();
                    result.Add(user);
                }
                else if (outDegree == maxOutDegree && maxOutDegree > 0)
                {
                    result.Add(user);
                }
            }

            return result;
        }
    }
}