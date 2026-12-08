using System.Drawing;

namespace Day06
{
    public class Lights
    {
        public Dictionary<int, Light> AllLights { get; } = [];

        public Dictionary<Point, Light> Map { get; } = [];

        public void AddLight(int id, IEnumerable<int> connections)
        {
            Light currentLight;
            if (AllLights.TryGetValue(id, out Light value))
            {
                currentLight = value;
            }
            else
            {
                currentLight = new Light(id);
                AllLights.Add(id, currentLight);
            }

            foreach (var connectionId in connections)
            {
                Light connectedLight;
                if (AllLights.TryGetValue(connectionId, out value))
                {
                    connectedLight = value;
                }
                else
                {
                    connectedLight = new Light(connectionId);
                    AllLights.Add(connectionId, connectedLight);
                }
                currentLight.Connections.Add(connectedLight);
                connectedLight.Connections.Add(currentLight);

                currentLight.InitialConnections.Add(connectedLight);
                connectedLight.InitialConnections.Add(currentLight);
            }
        }

        public int FindCenter()
        {
            while (AllLights.Count > 1)
            {
                DeleteEdge();
            }
            return AllLights.First().Key;
        }

        private void DeleteEdge()
        {
            var edge = AllLights.Values.Where(l => l.Connections.Count < 4).ToArray();

            for (int i = 0; i < edge.Length; i++)
            {
                var currentLight = edge[i];
                var currentConnections = currentLight.Connections.ToArray();
                for (int j = 0; j < currentConnections.Length; j++)
                {
                    var connectedLight = currentConnections[j];
                    connectedLight.Connections.Remove(currentLight);
                }
                AllLights.Remove(currentLight.ID);
            }
        }

        public void BuildMap(Point point1, Point point2, Point point3)
        {
            var light1 = AllLights[1];
            var light2 = AllLights[2];
            var light3 = AllLights[3];

            Map.Add(point1, light1);
            Map.Add(point2, light2);
            Map.Add(point3, light3);
        }
    }

    public struct Light(int id)
    {
        public int ID { get; } = id;
        public HashSet<Light> Connections { get; private set; } = [];
        public HashSet<Light> InitialConnections { get; } = [];

        public void RestoreConnections()
        {
            Connections = InitialConnections;
        }
    }
}
