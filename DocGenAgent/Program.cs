using System.ComponentModel;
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

// === Step 1: コードアナライザー（コードを読んで構造を分析する） ===
var analyzer = new ChatClientAgent(
    chatClient,
    name: "CodeAnalyzer",
    instructions: """
        あなたはコード分析の専門家です。
        与えられたソースコードを分析し、以下を抽出してください:
        - クラス名、メソッド名、パラメータ、戻り値
        - 各メソッドの役割の要約
        - 依存関係やパターン（DI、ファクトリ等）
        Markdown形式で構造化して出力してください。日本語で書いてください。
        """,
    tools: [AIFunctionFactory.Create(ReadSourceFile)]);

// === Step 2: API仕様書ライター ===
var specWriter = new ChatClientAgent(
    chatClient,
    name: "SpecWriter",
    instructions: """
        あなたはAPI仕様書のライターです。
        前の分析結果を元に、以下の形式でAPI仕様書を作成してください:

        ## クラス名
        クラスの説明

        ### メソッド名
        - **説明**: メソッドの目的
        - **パラメータ**: 引数の一覧と説明
        - **戻り値**: 型と説明
        - **例外**: 発生しうる例外

        Markdown形式で日本語で書いてください。
        """);

// === Step 3: 使用例ライター ===
var exampleWriter = new ChatClientAgent(
    chatClient,
    name: "ExampleWriter",
    instructions: """
        あなたはテクニカルライターです。
        前のAPI仕様書を元に、開発者向けの使用例（コードサンプル）を作成してください。
        - 基本的な使い方
        - よくあるユースケース
        - 注意点やTips

        C#のコードサンプルを含めてMarkdown形式で日本語で書いてください。
        """);

// === Step 4: レビュアー ===
var reviewer = new ChatClientAgent(
    chatClient,
    name: "Reviewer",
    instructions: """
        あなたはドキュメントレビュアーです。
        前の段階で作成されたドキュメント全体をレビューし、以下の改善を施してください:
        - 誤り・矛盾の修正
        - 分かりにくい説明の改善
        - 目次の追加
        - 全体を1つのまとまったMarkdownドキュメントとして整形

        最終的なMarkdownドキュメントを出力してください。日本語で書いてください。
        """);

// 順次ワークフロー: Analyzer → SpecWriter → ExampleWriter → Reviewer
var workflow = AgentWorkflowBuilder.BuildSequential([analyzer, specWriter, exampleWriter, reviewer]);

var docAgent = workflow.AsAIAgent(
    id: "doc-gen-pipeline",
    name: "DocGenPipeline",
    description: "ドキュメント生成パイプライン");

// 対象ファイルのパスを引数またはデフォルトで取得
var targetPath = args.Length > 0
    ? args[0]
    : Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "HelloAgent", "Program.cs");

targetPath = Path.GetFullPath(targetPath);

if (!File.Exists(targetPath))
{
    Console.WriteLine($"ファイルが見つかりません: {targetPath}");
    return;
}

Console.WriteLine("=== ドキュメント生成パイプライン ===");
Console.WriteLine($"対象: {targetPath}");
Console.WriteLine("Analyzer → SpecWriter → ExampleWriter → Reviewer");
Console.WriteLine(new string('=', 50) + "\n");

// パイプライン実行
var sourceCode = File.ReadAllText(targetPath);
var prompt = $"以下のソースコードのドキュメントを生成してください。\n\nファイル: {Path.GetFileName(targetPath)}\n\n```csharp\n{sourceCode}\n```";

Console.WriteLine("生成中...\n");

var result = await docAgent.RunAsync(prompt);

// 結果をファイルに保存
var outputPath = Path.Combine(
    Path.GetDirectoryName(targetPath)!,
    Path.GetFileNameWithoutExtension(targetPath) + "_doc.md");

File.WriteAllText(outputPath, result.ToString());

Console.WriteLine(result);
Console.WriteLine($"\n{new string('=', 50)}");
Console.WriteLine($"ドキュメントを保存しました: {outputPath}");

// --- ツール ---
[Description("指定パスのソースコードファイルを読み取る")]
static string ReadSourceFile([Description("ファイルのパス")] string filePath)
{
    if (!File.Exists(filePath))
        return $"エラー: ファイル '{filePath}' が見つかりません";

    var content = File.ReadAllText(filePath);
    return $"ファイル: {Path.GetFileName(filePath)}\n\n```csharp\n{content}\n```";
}
