using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;

// Ollama に接続
//var openAIClient = new OpenAIClient(
//    credential: new System.ClientModel.ApiKeyCredential("ollama"),
//    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });
//var client = new OpenAIClient(
//    Environment.GetEnvironmentVariable("OPENAI_API_KEY")
//    ?? throw new InvalidOperationException("OPENAI_API_KEYを設定してください"));

Console.WriteLine(Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "null");

Console.WriteLine(
    Environment.GetEnvironmentVariable(
        "OPENAI_API_KEY",
        EnvironmentVariableTarget.User) ?? "user:null");

Console.WriteLine(
    Environment.GetEnvironmentVariable(
        "OPENAI_API_KEY",
        EnvironmentVariableTarget.Machine) ?? "machine:null");

//IChatClient chatClient = client.GetChatClient("gpt-4o").AsIChatClient();

// === Step 1: ライター（下書きを作る） ===
//var writer = new ChatClientAgent(
//    chatClient,
//    name: "Writer",
//    instructions: """
//        あなたはライターです。
//        与えられたテーマについて、3〜4文の短い記事の下書きを日本語で書いてください。
//        下書きだけを出力してください。
//        """);

//// === Step 2: 編集者（下書きを改善する） ===
//var editor = new ChatClientAgent(
//    chatClient,
//    name: "Editor",
//    instructions: """
//        あなたは編集者です。
//        前の人が書いた下書きを受け取り、より読みやすく改善してください。
//        改善した文章だけを出力してください。
//        """);

//// === Step 3: 翻訳者（英語に翻訳する） ===
//var translator = new ChatClientAgent(
//    chatClient,
//    name: "Translator",
//    instructions: """
//        あなたは翻訳者です。
//        前の人が書いた日本語の文章を英語に翻訳してください。
//        翻訳した英語の文章だけを出力してください。
//        """);

//// 順次ワークフロー: Writer → Editor → Translator
//var workflow = AgentWorkflowBuilder.BuildSequential([writer, editor, translator]);

//// ワークフローを AIAgent に変換して実行できるようにする
//var workflowAgent = workflow.AsAIAgent(
//    id: "content-pipeline",
//    name: "ContentPipeline",
//    description: "記事作成パイプライン");

//Console.WriteLine("=== 順次ワークフロー: ライター → 編集者 → 翻訳者 ===\n");

//// ワークフローを実行
//var result = await workflowAgent.RunAsync("テーマ: 桜の季節の京都");

//Console.WriteLine(result);
