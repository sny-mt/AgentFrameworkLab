using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;

// Ollama に接続
//var openAIClient = new OpenAIClient(
//    credential: new System.ClientModel.ApiKeyCredential("ollama"),
//    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });

//IChatClient chatClient = openAIClient.GetChatClient("qwen2.5:3b").AsIChatClient();

// OpenAI に接続
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY", EnvironmentVariableTarget.User)
    ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY", EnvironmentVariableTarget.Machine)
    ?? throw new InvalidOperationException("OPENAI_API_KEY を設定してください");

var openAIClient = new OpenAIClient(apiKey);
IChatClient chatClient = openAIClient.GetChatClient("gpt-4o").AsIChatClient();

// === 受付（最初に対応するエージェント）===
var receptionist = new ChatClientAgent(
    chatClient,
    name: "Receptionist",
    description: "最初にお客様を受け付ける総合窓口",
    instructions: """
        あなたはカスタマーサポートの受付担当です。
        お客様の問い合わせ内容を確認し、適切な担当者にハンドオフしてください。
        - 技術的な問題（エラー、バグ、動かない等）→ TechSupport にハンドオフ
        - 料金・契約・解約に関する問い合わせ → BillingSupport にハンドオフ
        - それ以外はまず自分で対応してみてください
        日本語で対応してください。
        """);

// === 技術サポート ===
var techSupport = new ChatClientAgent(
    chatClient,
    name: "TechSupport",
    description: "技術的な問題（エラー、バグ、動作不良）を解決する技術サポート担当",
    instructions: """
        あなたは技術サポート担当です。
        技術的な問題について、原因の切り分けと解決策を提案してください。
        対応できない場合は Receptionist にハンドオフしてください。
        日本語で丁寧に対応してください。
        """);

// === 料金サポート ===
var billingSupport = new ChatClientAgent(
    chatClient,
    name: "BillingSupport",
    description: "料金、契約、解約、プラン変更に関する問い合わせを担当する課金サポート",
    instructions: """
        あなたは課金サポート担当です。
        料金、契約内容、解約、プラン変更について対応してください。
        対応できない場合は Receptionist にハンドオフしてください。
        日本語で丁寧に対応してください。
        """);

// ハンドオフワークフローを構築
// Receptionist が最初に対応 → 内容に応じて TechSupport or BillingSupport に引き継ぐ
var workflow = AgentWorkflowBuilder
    .CreateHandoffBuilderWith(receptionist)
    .WithHandoffs(receptionist, [techSupport, billingSupport])   // 受付 → 技術 or 課金
    .WithHandoffs([techSupport, billingSupport], receptionist)   // 各担当 → 受付に戻すことも可能
    .Build();

var supportAgent = workflow.AsAIAgent(
    id: "customer-support",
    name: "CustomerSupport",
    description: "カスタマーサポート");

var session = await supportAgent.CreateSessionAsync();

Console.WriteLine("=== カスタマーサポート（終了: quit）===");
Console.WriteLine("受付 → 技術サポート / 課金サポート に自動振り分けされます\n");

while (true)
{
    Console.Write("お客様> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("quit", StringComparison.OrdinalIgnoreCase))
        break;

    Console.Write("サポート> ");
    await foreach (var chunk in supportAgent.RunStreamingAsync(input, session))
    {
        Console.Write(chunk);
    }
    Console.WriteLine("\n");
}
