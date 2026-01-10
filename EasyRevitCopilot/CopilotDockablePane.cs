using Autodesk.Revit.UI;
using System;

namespace EasyRevitCopilot
{
    public static class CopilotDockablePane
    {
        public static readonly DockablePaneId PaneId =
            new DockablePaneId(new Guid("A9E2F6C1-7C34-4D6E-9B3C-123456789ABC"));

        public static ExternalEvent ReadWallsEvent;
        private static ReadWallsEventHandler _handler;

        public static void Initialize()
        {
            if (ReadWallsEvent != null)
                return;

            _handler = new ReadWallsEventHandler();
            ReadWallsEvent = ExternalEvent.Create(_handler);
        }
    }
}

