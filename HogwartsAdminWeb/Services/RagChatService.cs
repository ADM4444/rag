namespace HogwartsAdminWeb.Services;

public class RagChatService : IRagChatService
{
    public Task<string> AskAsync(string prompt)
    {
        // Replace this with your existing RAG pipeline call.
        return Task.FromResult($"[RAG Placeholder] You asked: '{prompt}'. Connect your vector search + LLM orchestration here.");
    }
}
