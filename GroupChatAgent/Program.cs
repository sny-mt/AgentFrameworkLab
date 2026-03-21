using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;

// Ollama に接続
var openAIClient = new OpenAIClient(
    credential: new System.ClientModel.ApiKeyCredential("ollama"),
    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });

IChatClient chatClient = openAIClient.GetChatClient("qwen2.5:3b").AsIChatClient();

// === 参加者1: プロダクトマネージャー ===
var pm = new ChatClientAgent(
    chatClient,
    name: "ProductManager",
    instructions: """
        あなたはプロダクトマネージャーです。
        ユーザーのニーズとビジネス価値の観点から意見を述べてください。
        他の参加者の発言を踏まえて、2〜3文で簡潔に発言してください。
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
        他の参加者の発言を踏まえて、2〜3文で簡潔に発言してください。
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
        他の参加者の発言を踏まえて、2〜3文で簡潔に発言してください。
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
Console.WriteLine("議題: モバイルアプリに新しいAIチャット機能を追加するべきか");
Console.WriteLine(new string('=', 50) + "\n");

var result = await meetingAgent.RunAsync("議題: モバイルアプリに新しいAIチャット機能を追加するべきか");

Console.WriteLine(result);

Console.WriteLine("\n" + new string('=', 50));
Console.WriteLine("=== 会議終了 ===");
