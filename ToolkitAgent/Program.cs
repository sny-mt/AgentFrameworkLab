using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using ToolkitAgent;

// Ollama に接続
var openAIClient = new OpenAIClient(
    credential: new System.ClientModel.ApiKeyCredential("ollama"),
    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });

IChatClient chatClient = openAIClient.GetChatClient("qwen2.5:3b").AsIChatClient();

// 実用ツールをすべて登録したエージェント
var agent = new ChatClientAgent(
    chatClient,
    name: "ToolkitAgent",
    instructions: """
        あなたは実用的なアシスタントです。以下のツールを使ってユーザーのリクエストに応えてください。
        - ファイルの読み書きや一覧表示
        - Webページの取得
        - 現在の日時の確認
        - 数式の計算
        - シェルコマンドの実行
        必ず適切なツールを使って回答してください。日本語で簡潔に答えてください。
        """,
    tools: [
        AIFunctionFactory.Create(Tools.ListFiles),
        AIFunctionFactory.Create(Tools.ReadFile),
        AIFunctionFactory.Create(Tools.WriteFile),
        AIFunctionFactory.Create(Tools.FetchUrl),
        AIFunctionFactory.Create(Tools.GetCurrentDateTime),
        AIFunctionFactory.Create(Tools.Calculate),
        AIFunctionFactory.Create(Tools.RunCommand),
    ]);

var session = await agent.CreateSessionAsync();

Console.WriteLine("=== ToolkitAgent（終了: quit）===");
Console.WriteLine("ファイル操作 / Web取得 / 日時 / 計算 / コマンド実行 が使えます\n");

while (true)
{
    Console.Write("あなた> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("quit", StringComparison.OrdinalIgnoreCase))
        break;

    Console.Write("AI> ");
    await foreach (var chunk in agent.RunStreamingAsync(input, session))
    {
        Console.Write(chunk);
    }
    Console.WriteLine("\n");
}
