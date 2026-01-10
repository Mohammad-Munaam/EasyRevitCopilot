using Autodesk.Revit.UI;
using System.Windows;

namespace EasyRevitCopilot
{
    public class CopilotPaneProvider : IDockablePaneProvider
    {
        public void SetupDockablePane(DockablePaneProviderData data)
        {
            data.FrameworkElement = new CopilotView();
            data.InitialState = new DockablePaneState
            {
                DockPosition = DockPosition.Right
            };
        }
    }
}


