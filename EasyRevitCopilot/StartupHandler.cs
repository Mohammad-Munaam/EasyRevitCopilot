using Autodesk.Revit.UI;

namespace EasyRevitCopilot
{
    public class StartupHandler : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            // Initialize External Event
            CopilotDockablePane.Initialize();

            // Register Dockable Pane (CORRECT WAY)
            application.RegisterDockablePane(
                CopilotDockablePane.PaneId,
                "Easy Copilot",
                new CopilotPaneProvider()
            );

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}

