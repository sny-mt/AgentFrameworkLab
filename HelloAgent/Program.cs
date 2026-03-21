using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

// Ollama に接続
var openAIClient = new OpenAIClient(
    credential: new System.ClientModel.ApiKeyCredential("ollama"),
    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });

IChatClient chatClient = openAIClient.GetChatClient("qwen2.5:3b").AsIChatClient();

// ツール付きエージェントを作成
var agent = new ChatClientAgent(
    chatClient,
    name: "Assistant",
    instructions: """
        あなたは親切な日本語アシスタントです。
        天気やグルメについて聞かれたら、必ず対応するツールを使ってください。
        簡潔に答えてください。
        """,
    tools: [
        AIFunctionFactory.Create(GetWeather),
        AIFunctionFactory.Create(GetLocalFood)
    ]);

// セッションを作成（会話履歴を保持する）
var session = await agent.CreateSessionAsync();

Console.WriteLine("=== AIアシスタント（終了: quit） ===\n");

while (true)
{
    Console.Write("あなた> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("quit", StringComparison.OrdinalIgnoreCase))
        break;

    // ストリーミングでリアルタイム出力
    Console.Write("AI> ");
    await foreach (var chunk in agent.RunStreamingAsync(input, session))
    {
        Console.Write(chunk);
    }
    Console.WriteLine("\n");
}

// --- ツール定義 ---
[Description("指定された場所の現在の天気を取得する")]
static string GetWeather([Description("天気を調べたい場所")] string location)
{
    return $"{location}の天気: 晴れ、気温22度、湿度45%";
}

[Description("指定された場所のおすすめご当地グルメを取得する")]
static string GetLocalFood([Description("グルメを調べたい場所")] string location)
{
    var foods = new Dictionary<string, string>
    {
        ["長崎"] = "ちゃんぽん、皿うどん、カステラ、トルコライス",
        ["東京"] = "もんじゃ焼き、深川めし、江戸前寿司",
        ["大阪"] = "たこ焼き、お好み焼き、串カツ",
    };
    return $"{location}のおすすめグルメ: {foods.GetValueOrDefault(location, "郷土料理いろいろ")}";
}
