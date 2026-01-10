using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyRevitCopilot
{
    [Transaction(TransactionMode.Manual)]
    public class CopilotCommand : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            TaskDialog.Show("Easy Copilot", "Your plugin works!");
            return Result.Succeeded;
        }
    }
}


