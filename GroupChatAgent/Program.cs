using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;

// OpenAI に接続
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY", EnvironmentVariableTarget.User)
    ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY", EnvironmentVariableTarget.Machine)
    ?? throw new InvalidOperationException("OPENAI_API_KEY を設定してください");

var openAIClient = new OpenAIClient(apiKey);
IChatClient chatClient = openAIClient.GetChatClient("gpt-4o").AsIChatClient();


// === 参加者1: プロダクトマネージャー ===
var pm = new ChatClientAgent(
    chatClient,
    name: "ProductManager",
    instructions: """
        あなたはプロダクトマネージャーです。
        ユーザーのニーズとビジネス価値の観点から意見を述べてください。
        他の参加者の発言を踏まえて、5〜6文で簡潔に発言してください。
        発言の冒頭に必ず「[PM]」と付けてください。
        日本語で話してください。
        """);

// === 参加者2: エンジニア ===
var engineer = new ChatClientAgent(
    chatClient,
    name: "Engineer",
    instructions: """
        あなたはエンジニアです。
        技術的な実現可能性、コスト、開発期間の観点から意見を述べてください。
        他の参加者の発言を踏まえて、5〜6文で簡潔に発言してください。
        発言の冒頭に必ず「[エンジニア]」と付けてください。
        日本語で話してください。
        """);

// === 参加者3: デザイナー ===
var designer = new ChatClientAgent(
    chatClient,
    name: "Designer",
    instructions: """
        あなたはUIデザイナーです。
        ユーザー体験、使いやすさ、デザインの観点から意見を述べてください。
        他の参加者の発言を踏まえて、5〜6文で簡潔に発言してください。
        発言の冒頭に必ず「[デザイナー]」と付けてください。
        日本語で話してください。
        """);

// グループチャットを構築
// RoundRobin: PM → Engineer → Designer → PM → ... の順番で発言
var workflow = AgentWorkflowBuilder
    .CreateGroupChatBuilderWith(agents =>
        new RoundRobinGroupChatManager(agents) { MaximumIterationCount = 6 })
    .AddParticipants([pm, engineer, designer])
    .WithName("ProductMeeting")
    .Build();

// ワークフローを AIAgent に変換して実行
var meetingAgent = workflow.AsAIAgent(
    id: "product-meeting",
    name: "ProductMeeting",
    description: "商品企画会議");

Console.WriteLine("=== 商品企画会議（PM / エンジニア / デザイナー）===");
//Console.WriteLine("議題: モバイルアプリに新しいAIチャット機能を追加するべきか");
Console.WriteLine("議題: ERPにAIをどのように組み込むべきか");
Console.WriteLine(new string('=', 50) + "\n");

// ストリーミングで出力しつつ、役割タグ（[PM] 等）の前で改行を入れる
var buffer = "";
string[] roleTags = ["[PM]", "[エンジニア]", "[デザイナー]"];

//await foreach (var chunk in meetingAgent.RunStreamingAsync("議題: モバイルアプリに新しいAIチャット機能を追加するべきか"))
await foreach (var chunk in meetingAgent.RunStreamingAsync("議題: ERPにAIをどのように組み込むべきか"))
{
    buffer += chunk.ToString();

    // バッファにタグが含まれていたら改行を挿入して出力
    foreach (var tag in roleTags)
    {
        var idx = buffer.IndexOf(tag);
        if (idx > 0) // タグが先頭でない場合、前に改行を挿入
        {
            Console.Write(buffer[..idx]);
            Console.Write("\n\n");
            buffer = buffer[idx..];
        }
    }

    // タグの途中かもしれないので、安全な部分だけ出力
    if (buffer.Length > 10)
    {
        var safe = buffer[..^10];
        Console.Write(safe);
        buffer = buffer[safe.Length..];
    }
}
Console.Write(buffer); // 残りを出力

Console.WriteLine("\n\n" + new string('=', 50));
Console.WriteLine("=== 会議終了 ===");
