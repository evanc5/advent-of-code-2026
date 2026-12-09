using System.Drawing;

namespace Day06
{
    public class Lights
    {
        public Dictionary<int, Light> AllLights { get; } = [];

        public Light this[int i] => AllLights[i];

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
            var currentLights = AllLights.ToDictionary();
            var currentLayer = 0;
            while (currentLights.Count > 1)
            {
                DeleteEdge(currentLights, currentLayer);
                currentLayer++;
            }
            RestoreAllConnections();
            var center = currentLights.First();
            center.Value.Layer = currentLayer;
            return center.Key;
        }

        private static void DeleteEdge(IDictionary<int, Light> currentLights, int currentLayer)
        {
            var edge = currentLights.Values.Where(l => l.Connections.Count < 4).ToArray();

            for (int i = 0; i < edge.Length; i++)
            {
                var currentLight = edge[i];
                currentLight.Layer = currentLayer;
                var currentConnections = currentLight.Connections.ToArray();
                for (int j = 0; j < currentConnections.Length; j++)
                {
                    var connectedLight = currentConnections[j];
                    connectedLight.Connections.Remove(currentLight);
                }
                currentLights.Remove(currentLight.ID);
            }
        }

        public Light[] FindCorners(int layer)
        {
            GatherLayers();
            var currentLayer = AllLights.Values.Where(l => l.Layer == layer);
            var corners = currentLayer.Where(l => !l.Connections.Any(c => c.Layer == layer + 1)).ToArray();
            return corners;
        }

        public Light[] FindLine(Light light)
        {
            GatherLayers();
            var corners = FindCorners(light.Layer);
            return FindLine(light, corners);
        }

        public Light[] FindLine(Light light, Light[] corners)
        {
            GatherLayers();
            var lines = FindLines(corners);
            return [.. lines.First(l => l.Contains(light))];
        }

        private List<List<Light>> FindLines(Light[] corners)
        {
            var currentNode = corners[0];
            var currentCorner = currentNode;

            List<List<Light>> lines = [[currentNode]];
            var currentLine = lines[0];

            HashSet<int> visited = [currentNode.ID];

            var currentLayer = AllLights.Values.Where(l => l.Layer == corners[0].Layer);
            while (currentLayer.Any(l => !visited.Contains(l.ID)))
            {
                var nextNode = currentNode.Connections.First(l => l.Layer == currentNode.Layer && !visited.Contains(l.ID));
                currentLine.Add(nextNode);
                visited.Add(nextNode.ID);
                if (corners.Contains(nextNode))
                {
                    lines.Add([nextNode]);
                    currentLine = lines.Last();
                    currentCorner = nextNode;
                }
                currentNode = nextNode;
            }
            currentLine.Add(currentCorner);
            return lines;
        }

        private void RestoreAllConnections()
        {
            foreach (var light in AllLights)
            {
                light.Value.RestoreConnections();
            }
        }

        public Light? FindSharedCorner(Light light1, Light light2)
        {
            Light? result = null;
            GatherLayers();
            if (light1.Layer == light2.Layer)
            {
                var line1 = FindLine(light1);
                if (line1.Contains(light2)) return null;
                var line2 = FindLine(light2);
                result = line1.Intersect(line2).First();
            }
            return result;
        }

        public void GatherCorners(Light corner)
        {
            //assuming bottom right for now
            GatherInnerCorners(corner, -1, +1);
            GatherOuterCorners(corner, +1, -1);
        }

        private void GatherInnerCorners(Light corner, int dx, int dy)
        {
            var currentCorner = corner;
            var currentLayer = corner.Layer;
            while (currentLayer < AllLights.Values.Max(l => l.Layer))
            {
                var nextCorner = currentCorner.Connections.First(l => l.Layer == currentLayer).Connections.FirstOrDefault(l => l.Layer == currentLayer + 1);
                nextCorner.Coordinates = new Point(currentCorner.Coordinates.X + dx, currentCorner.Coordinates.Y + dy);
                currentCorner = nextCorner;
                currentLayer = currentCorner.Layer;
            }
        }
        private static void GatherOuterCorners(Light corner, int dx, int dy)
        {
            var currentCorner = corner;
            var currentLayer = corner.Layer;
            while (currentLayer > 0)
            {
                var nextCorner = currentCorner.Connections.First(l => l.Layer == currentLayer).Connections.FirstOrDefault(l => l.Layer == currentLayer - 1);
                nextCorner.Coordinates = new Point(currentCorner.Coordinates.X + dx, currentCorner.Coordinates.Y + dy);
                currentCorner = nextCorner;
                currentLayer = currentCorner.Layer;
            }
        }

        private void GatherLayers()
        {
            if (!AllLights.Values.Any(l => l.Layer != 0))
            {
                FindCenter();
            }
        }
    }

    public class Light(int id)
    {
        public int ID { get; } = id;
        public HashSet<Light> Connections { get; private set; } = [];
        public HashSet<Light> InitialConnections { get; } = [];
        public int Layer { get; set; }
        public Point Coordinates { get; set; }

        public void RestoreConnections()
        {
            Connections = [.. InitialConnections];
        }
    }
}
