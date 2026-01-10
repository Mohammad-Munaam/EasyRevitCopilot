using System;

namespace EasyRevitCopilot
{
    public static class UiHelper
    {
        public static void SetResponse(string text)
        {
            CopilotResponse.LatestAnswer = text;
        }
    }
}
