using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using System.Linq;

namespace EasyRevitCopilot
{
    public class AskCopilotCommand : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;

            // Collect walls
            var walls = new FilteredElementCollector(doc)
                .OfClass(typeof(Wall))
                .Cast<Wall>()
                .ToList();

            TaskDialog.Show(
                "Easy Copilot",
                $"Walls found in model: {walls.Count}"
            );

            return Result.Succeeded;
        }
    }
}

