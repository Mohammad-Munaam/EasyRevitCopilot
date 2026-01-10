using System;

namespace EasyRevitCopilot
{
    public class AzureOpenAiService : IAiService
    {
        public string Ask(string prompt)
        {
            // TEMPORARY STUB (no HttpClient, no Azure)
            return
                "Azure AI Service is disabled for now.\n\n" +
                "Prompt received:\n" +
                prompt;
        }
    }
}
