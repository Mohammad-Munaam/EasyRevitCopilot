using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using System.Linq;
using System.Text;
using System.Collections.Generic;

namespace EasyRevitCopilot
{
    public class ReadWallsEventHandler : IExternalEventHandler
    {
        private const double FEET_TO_METER = 0.3048;

        public void Execute(UIApplication app)
        {
            UIDocument uiDoc = app.ActiveUIDocument;
            Document doc = uiDoc?.Document;

            if (doc == null)
            {
                CopilotResponse.LatestAnswer = "{ \"error\": \"No active Revit document.\" }";
                return;
            }

            var walls = new FilteredElementCollector(doc)
                .OfClass(typeof(Wall))
                .WhereElementIsNotElementType()
                .Cast<Wall>()
                .ToList();

            // Type -> Level -> (Count, TotalLengthMeters)
            var summary = new Dictionary<string, Dictionary<string, (int Count, double LengthM)>>();
            var typeSet = new HashSet<string>();
            var levelSet = new HashSet<string>();

            foreach (var wall in walls)
            {
                string wallType = wall.WallType?.Name ?? "Unknown";
                string levelName = doc.GetElement(wall.LevelId)?.Name ?? "Unknown";
                double lengthFeet = wall.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH)?.AsDouble() ?? 0;
                double lengthMeters = lengthFeet * FEET_TO_METER;

                typeSet.Add(wallType);
                levelSet.Add(levelName);

                if (!summary.ContainsKey(wallType))
                    summary[wallType] = new Dictionary<string, (int, double)>();

                if (!summary[wallType].ContainsKey(levelName))
                    summary[wallType][levelName] = (0, 0);

                var current = summary[wallType][levelName];
                summary[wallType][levelName] = (current.Count + 1, current.LengthM + lengthMeters);
            }

            // Human-friendly text summary
            string naturalTextSummary =
                $"Walls Summary:\nTotal walls: {walls.Count}\n" +
                $"Types: {string.Join(", ", typeSet)}\n" +
                $"Levels: {string.Join(", ", levelSet)}";

            // Build JSON output
            StringBuilder json = new StringBuilder();
            json.AppendLine("{");
            json.AppendLine($"  \"summary_text\": \"{naturalTextSummary.Replace("\n", "\\n")}\",");
            json.AppendLine("  \"meta\": {");
            json.AppendLine($"    \"total_walls\": {walls.Count},");
            json.AppendLine($"    \"wall_types\": {typeSet.Count},");
            json.AppendLine($"    \"levels\": {levelSet.Count},");
            json.AppendLine("    \"unit\": \"meters\"");
            json.AppendLine("  },");
            json.AppendLine("  \"wall_summary\": {");

            int typeIndex = 0;
            foreach (var typeEntry in summary)
            {
                json.AppendLine($"    \"{typeEntry.Key}\": {{");

                int levelIndex = 0;
                foreach (var levelEntry in typeEntry.Value)
                {
                    json.AppendLine($"      \"{levelEntry.Key}\": {{");
                    json.AppendLine($"        \"count\": {levelEntry.Value.Count},");
                    json.AppendLine($"        \"total_length_m\": {System.Math.Round(levelEntry.Value.LengthM, 2)}");
                    json.Append("      }");
                    if (++levelIndex < typeEntry.Value.Count) json.Append(",");
                    json.AppendLine();
                }

                json.Append("    }");
                if (++typeIndex < summary.Count) json.Append(",");
                json.AppendLine();
            }

            json.AppendLine("  }");
            json.AppendLine("}");

            // Store JSON output
            CopilotResponse.LatestAnswer = json.ToString();
        }

        public string GetName() => "Wall Summary with Natural Text and UI Safety";
    }
}

