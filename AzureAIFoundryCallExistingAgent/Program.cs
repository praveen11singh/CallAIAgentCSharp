using Azure;
using Azure.AI.Agents.Persistent;
using Azure.Identity;




await RunAgentConversation();

async Task RunAgentConversation()
{
    
    string agentId = "";
    string endpoint = "";
    string message = "What is capital of New Zealand";

   
    var credential = new ClientSecretCredential(
    tenantId: "",
    clientId: "",
    clientSecret: ""
);


    PersistentAgentsClient agentsClient = new(endpoint, credential);

    PersistentAgent agent = agentsClient.Administration.GetAgent(agentId);

    PersistentAgentThread thread = agentsClient.Threads.CreateThread();
   
    PersistentThreadMessage messageResponse = agentsClient.Messages.CreateMessage(
        thread.Id,
        MessageRole.User,
        message);

    ThreadRun run = agentsClient.Runs.CreateRun(
        thread.Id,
        agent.Id);

    // Poll until the run reaches a terminal status
    do
    {
        await Task.Delay(TimeSpan.FromMilliseconds(500));
        run = agentsClient.Runs.GetRun(thread.Id, run.Id);
    } while (run.Status == RunStatus.Queued || run.Status == RunStatus.InProgress);

    if (run.Status != RunStatus.Completed)
    {
        throw new InvalidOperationException($"Run failed or was canceled: {run.LastError?.Message}");
    }

    Pageable<PersistentThreadMessage> messages = agentsClient.Messages.GetMessages(thread.Id, order: ListSortOrder.Ascending);

    // Display messages
    foreach (PersistentThreadMessage threadMessage in messages)
    {
        Console.Write($"{threadMessage.CreatedAt:yyyy-MM-dd HH:mm:ss} - {threadMessage.Role,10}: ");
        foreach (MessageContent contentItem in threadMessage.ContentItems)
        {
            if (contentItem is MessageTextContent textItem)
            {
                Console.Write(textItem.Text);
            }
            else if (contentItem is MessageImageFileContent imageFileItem)
            {
                Console.Write($"<image from ID: {imageFileItem.FileId}");
            }

            Console.WriteLine();
        }
    }
}