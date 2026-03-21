# ソースコードのドキュメント

## クラスとメソッドの一覧

### トップレベルステートメント
- `OpenAIClient` クラスのインスタンス化: `openAIClient`
  - パラメータ: `credential`, `options`
  - 役割: OpenAI APIクライアントを初期化し、特定のエンドポイントに接続します。
- `ChatClientAgent` クラスのインスタンス化: `agent`
  - パラメータ: `chatClient`, `name`, `instructions`, `tools`
  - 役割: チャットクライアントとツールを持つAIエージェントを作成します。
- `CreateSessionAsync` メソッド
  - 戻り値: `session`
  - 役割: 会話履歴を保持するセッションを作成します。
- `RunStreamingAsync` メソッド
  - パラメータ: `input`, `session`
  - 戻り値: `chunk`
  - 役割: ストリーミングでユーザー入力に対するAIの応答を生成します。

### メソッド一覧

#### `GetWeather`
- パラメータ: `location` (string, 説明: 天気を調べたい場所)
- 戻り値: string
- 役割: 指定された場所の現在の天気情報を返します。
- 説明: "指定された場所の現在の天気を取得する"

#### `GetLocalFood`
- パラメータ: `location` (string, 説明: グルメを調べたい場所)
- 戻り値: string
- 役割: 指定された場所のおすすめご当地グルメを返します。
- 説明: "指定された場所のおすすめご当地グルメを取得する"

## 各メソッドの役割の要約

- `GetWeather`: ユーザーが指定した場所の天気情報をハードコードされたデータから取得し、返します。
- `GetLocalFood`: ユーザーが指定した場所のご当地グルメをディクショナリから取得し、返します。

## 依存関係やパターン

- **依存関係**:
  - `OpenAIClient`: OpenAI APIを利用するためのクライアントで、外部の「OpenAI」ライブラリに依存しています。
  - `IChatClient`: OpenAIチャットクライアントインターフェイス。
  - `AIFunctionFactory`: AIツールを作成するファクトリクラス。

- **デザインパターン**:
  - **ファクトリパターン**: `AIFunctionFactory.Create` を使用してツール（`GetWeather`, `GetLocalFood`）を作成しています。
  - **非同期プログラミング**: `CreateSessionAsync` や `RunStreamingAsync` メソッドで非同期処理を行っています。これにより、I/O操作を非同期に行い、スレッドブロッキングを避けています。

このコードはOpenAI APIに接続し、特定の機能を持つAIエージェントを作成し、ユーザーとの対話を非同期でハンドリングするために設計されています。デフォルトで親切な日本語アシスタントとして振る舞い、天気情報とご当地グルメ情報を返すようにツールも組み込まれています。
## クラス名: トップレベルステートメント

このコードはC#のトップレベルステートメントを使用しており、クラスとして明確に定義されていません。主にAIエージェントを用いたインタラクティブなコンソールアプリケーションを構築します。

### メソッド名: インラインで定義されたメソッド

#### メソッド名: `GetWeather`
- **説明**: 指定された場所の現在の天気を提供するためのヘルパーメソッドです。
- **パラメータ**:
  - `location` (string): 天気を調べたい場所。
- **戻り値**: 
  - `string`: 指定された場所の天気情報を示す文字列（例: "晴れ、気温22度、湿度45%"）。
- **例外**: なし

#### メソッド名: `GetLocalFood`
- **説明**: 指定された場所のおすすめご当地グルメ情報を提供するためのヘルパーメソッドです。
- **パラメータ**:
  - `location` (string): グルメを調べたい場所。
- **戻り値**: 
  - `string`: 指定された場所のご当地グルメ情報を示す文字列（例: "ちゃんぽん、皿うどん、カステラ、トルコライス"）。
- **例外**: なし

## 使用する主要なクラスとメソッド

### クラス名: `OpenAIClient`
- **説明**: OpenAIのAPIクライアントを初期化します。
- **使用するメソッド**: 
  - `GetChatClient(string)`: 指定したモデル名のチャットクライアントを取得します。

### クラス名: `ChatClientAgent`
- **説明**: `CreateSessionAsync()` を用いて開始する会話セッションおよびAIによる応答生成に使用されます。

### メソッド名: `CreateSessionAsync`
- **説明**: 会話履歴を保持するためのセッションを非同期に作成します。
- **戻り値**: `Task<Session>`: 非同期操作の完了を待機するためのタスク。

### メソッド名: `RunStreamingAsync`
- **説明**: ユーザーの入力に対するAIの応答をストリーミングで提供します。
- **パラメータ**:
  - `input` (string): ユーザーからの入力。
  - `session` (Session): 会話のセッションを保持します。
- **戻り値**: `IAsyncEnumerable<string>`: ストリーミングされた応答のチャンク。

## ツール定義

- OSや外部APIに依存せず、アプリケーション内で直接呼び出して使用するツールとして、`GetWeather`と`GetLocalFood`がある。この設計により、ユーザーの問い合わせに応じて動的に情報を提供することができます。
# 開発者向け使用例とガイド

このガイドは、C#でOpenAIを用いたAIチャットアシスタントを構築するためのコードサンプルに関するものです。AIアシスタントは、ユーザーと流暢な会話を行い、場所に基づく天気情報や地元のグルメ情報を提供します。以下はこのコードの基本的な使い方と注意点を示しています。

## 基本的な使い方

このコードスニペットは、OpenAIのAPIを利用してAIチャットアシスタントを設定する例です。

### インストール
依存ライブラリが必要です。プロジェクトに次の依存関係を追加します。
```shell
dotnet add package OpenAI
dotnet add package Microsoft.Extensions.AI
dotnet add package Microsoft.Agents.AI
```

### サンプルコード

以下のコードは、AIアシスタントを作成・起動し、ユーザーと対話する方法を示しています。

```csharp
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

// Ollama に接続
var openAIClient = new OpenAIClient(
    credential: new System.ClientModel.ApiKeyCredential("ollama"),
    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });

IChatClient chatClient = openAIClient.GetChatClient("qwen2.5:3b").AsIChatClient();

// エージェントを作成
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

// セッション作成
var session = await agent.CreateSessionAsync();

Console.WriteLine("=== AIアシスタント（終了: quit） ===\n");

while (true)
{
    Console.Write("あなた> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("quit", StringComparison.OrdinalIgnoreCase))
        break;

    // ストリーミングで出力
    Console.Write("AI> ");
    await foreach (var chunk in agent.RunStreamingAsync(input, session))
    {
        Console.Write(chunk);
    }
    Console.WriteLine("\n");
}

// ツール定義
[Description("指定された場所の現在の天気を取得する")]
static string GetWeather(string location)
{
    return $"{location}の天気: 晴れ、気温22度、湿度45%";
}

[Description("指定された場所のおすすめご当地グルメを取得する")]
static string GetLocalFood(string location)
{
    var foods = new Dictionary<string, string>
    {
        ["長崎"] = "ちゃんぽん、皿うどん、カステラ、トルコライス",
        ["東京"] = "もんじゃ焼き、深川めし、江戸前寿司",
        ["大阪"] = "たこ焼き、お好み焼き、串カツ",
    };
    return $"{location}のおすすめグルメ: {foods.GetValueOrDefault(location, "郷土料理いろいろ")}";
}
```

## よくあるユースケース

1. **ローカル環境での会話シミュレーション**: 開発中にAPIとの通信をテストするため、ローカル環境で確実に動作することを確認します。

2. **インタラクティブな情報提供ツールの作成**: 天気情報や地域のグルメを動的に提供するAIアプリを構築し、エンドユーザーに迅速に情報を提供します。

## 注意点やTips

- **APIエンドポイントの設定**: `OpenAIClient`に指定するエンドポイントが正確であることを確認してください。ここではローカルホストを使用していますが、本番環境では実際のAPIエンドポイントを設定します。

- **非同期処理**: `CreateSessionAsync()`および`RunStreamingAsync()`は非同期メソッドであり、パフォーマンスを考慮して適切なエラーハンドリングや待機処理を行うことが重要です。

- **ローカル API キーのセキュリティ**: 開発中はセキュリティに配慮してください。APIキーなどの機密情報は公開リポジトリに含めないようにします。

このコードを参考にしながら、AIと親和性のあるアプリケーションを開発し、多様なユースケースに対応できるチャットボットを構築してください。
# AIチャットアシスタントドキュメント

このドキュメントでは、C#を用いてOpenAI APIを利用したAIチャットアシスタントの構築に関する詳細を説明します。コードの説明、使用方法、各メソッドの詳細が含まれています。

## 目次
1. [ソースコード概要](#ソースコード概要)
2. [使用する主要なクラスとメソッド](#使用する主要なクラスとメソッド)
3. [ツール定義](#ツール定義)
4. [開発者向け使用例とガイド](#開発者向け使用例とガイド)
5. [よくあるユースケース](#よくあるユースケース)
6. [注意点やTips](#注意点やtips)

## ソースコード概要

このソースコードは、OpenAIのAPIを使用してAIチャットアシスタントを作成するためのものです。ユーザーからの入力を受け取り、それに対する応答を非同期にストリーミング出力します。また、天気情報やご当地グルメ情報を提供する機能を持っています。

## 使用する主要なクラスとメソッド

### クラス名: `OpenAIClient`
- **説明**: OpenAI APIクライアントを初期化します。
- **使用するメソッド**: 
  - `GetChatClient(string)`: 特定のモデル名のチャットクライアントを取得します。

### クラス名: `ChatClientAgent`
- **説明**: 会話のセッションを開始し、AIによる応答生成に使用されます。

### メソッド名: `CreateSessionAsync`
- **説明**: 会話履歴を保持するためのセッションを非同期に作成します。

### メソッド名: `RunStreamingAsync`
- **説明**: ユーザーの入力に対するAIの応答をストリーミングで提供します。

## ツール定義

### `GetWeather`
- **説明**: 指定された場所の天気を取得します。
- **パラメータ**: `location` (string) - 天気を調べたい場所。
- **戻り値**: 天気情報 (`string`)

### `GetLocalFood`
- **説明**: 指定された場所のご当地グルメを取得します。
- **パラメータ**: `location` (string) - グルメを調べたい場所。
- **戻り値**: ご当地グルメ情報 (`string`)

## 開発者向け使用例とガイド

### インストール
プロジェクトに以下の依存関係を追加します。
```shell
dotnet add package OpenAI
dotnet add package Microsoft.Extensions.AI
dotnet add package Microsoft.Agents.AI
```

### サンプルコード

次のコードは、AIチャットアシスタントを構築する具体的な実装例です。

```csharp
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

// Ollama に接続
var openAIClient = new OpenAIClient(
    credential: new System.ClientModel.ApiKeyCredential("ollama"),
    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });

IChatClient chatClient = openAIClient.GetChatClient("qwen2.5:3b").AsIChatClient();

// エージェントを作成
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

// セッション作成
var session = await agent.CreateSessionAsync();

Console.WriteLine("=== AIアシスタント（終了: quit） ===\n");

while (true)
{
    Console.Write("あなた> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("quit", StringComparison.OrdinalIgnoreCase))
        break;

    // ストリーミングで出力
    Console.Write("AI> ");
    await foreach (var chunk in agent.RunStreamingAsync(input, session))
    {
        Console.Write(chunk);
    }
    Console.WriteLine("\n");
}

// ツール定義
[Description("指定された場所の現在の天気を取得する")]
static string GetWeather(string location)
{
    return $"{location}の天気: 晴れ、気温22度、湿度45%";
}

[Description("指定された場所のおすすめご当地グルメを取得する")]
static string GetLocalFood(string location)
{
    var foods = new Dictionary<string, string>
    {
        ["長崎"] = "ちゃんぽん、皿うどん、カステラ、トルコライス",
        ["東京"] = "もんじゃ焼き、深川めし、江戸前寿司",
        ["大阪"] = "たこ焼き、お好み焼き、串カツ",
    };
    return $"{location}のおすすめグルメ: {foods.GetValueOrDefault(location, "郷土料理いろいろ")}";
}
```

## よくあるユースケース

- **ローカル環境での会話シミュレーション**: 開発テスト中にAPIとの通信を確認し、AI応答を評価します。
- **情報提供ツールの作成**: 天気や地元のグルメをエンドユーザーに提供するアプリケーションを作成します。

## 注意点やTips

- **APIエンドポイントの設定**: 正しいエンドポイントを設定してください。ここではローカル開発環境用のエンドポイント "http://localhost:11434/v1" を使用しています。
- **非同期処理**: 非同期メソッドである `CreateSessionAsync` と `RunStreamingAsync` を慎重に取り扱い、エラーハンドリングを行う必要があります。
- **セキュリティ**: APIキーや機密情報は公開しないようにしましょう。

この例を元に、さらに複雑なAI対応のアプリケーションを開発することができます。適用可能な様々なユースケースに合わせて改良してください。