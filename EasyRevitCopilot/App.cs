using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Autodesk.Revit.UI;
using System.Reflection;

namespace EasyRevitCopilot
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication app)
        {
            string tabName = "Easy Copilot";

            try
            {
                app.CreateRibbonTab(tabName);
            }
            catch
            {
                // Tab already exists
            }

            RibbonPanel panel = app.CreateRibbonPanel(tabName, "Copilot");

            PushButtonData buttonData = new PushButtonData(
                "CopilotButton",
                "Copilot",
                Assembly.GetExecutingAssembly().Location,
                "EasyRevitCopilot.CopilotCommand"
            );

            panel.AddItem(buttonData);

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication app)
        {
            return Result.Succeeded;
        }
    }
}
