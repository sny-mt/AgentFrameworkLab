using System.ComponentModel;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// === DI にエージェント関連サービスを登録 ===

// 1. IChatClient を DI に登録（Ollama）
builder.Services.AddSingleton<IChatClient>(_ =>
{
    //var client = new OpenAIClient(
    //    credential: new System.ClientModel.ApiKeyCredential("ollama"),
    //    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });
    //return client.GetChatClient("qwen2.5:3b").AsIChatClient();
    var client = new OpenAIClient(
        Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY", EnvironmentVariableTarget.User)
    ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY", EnvironmentVariableTarget.Machine));
    return client.GetChatClient("gpt-4o").AsIChatClient();
});

// 2. AIAgent を DI に登録
builder.Services.AddSingleton<AIAgent>(sp =>
{
    var chatClient = sp.GetRequiredService<IChatClient>();
    return new ChatClientAgent(
        chatClient,
        name: "WebAssistant",
        instructions: """
            あなたは親切な日本語アシスタントです。
            天気やグルメについて聞かれたらツールを使ってください。
            簡潔に答えてください。
            """,
        tools: [
            AIFunctionFactory.Create(GetWeather),
            AIFunctionFactory.Create(GetLocalFood),
            AIFunctionFactory.Create(GetCurrentDateTime),
        ]);
});

var app = builder.Build();

// === API エンドポイント ===

// POST /chat - 1回のメッセージを送って回答を得る
app.MapPost("/chat", async (ChatRequest request, AIAgent agent) =>
{
    var response = await agent.RunAsync(request.Message);
    return Results.Ok(new ChatResponse(response.ToString()));
});

// POST /chat/stream - ストリーミングで回答を得る（Server-Sent Events）
app.MapPost("/chat/stream", async (ChatRequest request, AIAgent agent, HttpContext context) =>
{
    context.Response.ContentType = "text/event-stream";
    context.Response.Headers.CacheControl = "no-cache";

    await foreach (var chunk in agent.RunStreamingAsync(request.Message))
    {
        var data = JsonSerializer.Serialize(new { text = chunk.ToString() });
        await context.Response.WriteAsync($"data: {data}\n\n");
        await context.Response.Body.FlushAsync();
    }

    await context.Response.WriteAsync("data: [DONE]\n\n");
});

// GET / - 簡易テスト用HTML
app.MapGet("/", () => Results.Content("""
    <!DOCTYPE html>
    <html><head><meta charset="utf-8"><title>WebAgent</title>
    <style>
        body { font-family: sans-serif; max-width: 600px; margin: 40px auto; }
        #chat { border: 1px solid #ccc; padding: 16px; height: 300px; overflow-y: auto; margin-bottom: 8px; }
        .user { color: blue; } .ai { color: green; }
        input { width: 80%; padding: 8px; } button { padding: 8px 16px; }
    </style></head>
    <body>
        <h2>WebAgent Chat</h2>
        <div id="chat"></div>
        <input id="msg" placeholder="メッセージを入力..." onkeydown="if(event.key==='Enter')send()">
        <button onclick="send()">送信</button>
        <script>
            async function send() {
                const input = document.getElementById('msg');
                const chat = document.getElementById('chat');
                const msg = input.value.trim();
                if (!msg) return;
                chat.innerHTML += `<div class="user"><b>あなた:</b> ${msg}</div>`;
                input.value = '';

                const res = await fetch('/chat', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ message: msg })
                });
                const data = await res.json();
                chat.innerHTML += `<div class="ai"><b>AI:</b> ${data.response}</div>`;
                chat.scrollTop = chat.scrollHeight;
            }
        </script>
    </body></html>
    """, "text/html"));

Console.WriteLine("WebAgent started: http://localhost:5000");
app.Run("http://localhost:5000");

// --- ツール ---
[Description("指定された場所の現在の天気を取得する")]
static string GetWeather([Description("天気を調べたい場所")] string location)
    => $"{location}の天気: 晴れ、気温22度、湿度45%";

[Description("指定された場所のおすすめご当地グルメを取得する")]
static string GetLocalFood([Description("グルメを調べたい場所")] string location)
{
    var foods = new Dictionary<string, string>
    {
        ["長崎"] = "ちゃんぽん、皿うどん、カステラ",
        ["東京"] = "もんじゃ焼き、深川めし、江戸前寿司",
        ["大阪"] = "たこ焼き、お好み焼き、串カツ",
    };
    return $"{location}のおすすめグルメ: {foods.GetValueOrDefault(location, "郷土料理いろいろ")}";
}

[Description("現在の日時を取得する")]
static string GetCurrentDateTime()
    => DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss");

// --- リクエスト/レスポンス ---
record ChatRequest(string Message);
record ChatResponse(string Response);
