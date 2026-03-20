using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

// Ollama に接続
var openAIClient = new OpenAIClient(
    credential: new System.ClientModel.ApiKeyCredential("ollama"),
    options: new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") });

IChatClient chatClient = openAIClient.GetChatClient("qwen2.5:3b").AsIChatClient();

// === 専門エージェント1: 天気担当 ===
var weatherAgent = new ChatClientAgent(
    chatClient,
    name: "WeatherAgent",
    description: "指定された場所の天気を調べるエージェント",
    instructions: "天気を聞かれたらGetWeatherツールを使って答えてください。結果だけ簡潔に返してください。",
    tools: [AIFunctionFactory.Create(GetWeather)]);

// === 専門エージェント2: グルメ担当 ===
var foodAgent = new ChatClientAgent(
    chatClient,
    name: "FoodAgent",
    description: "指定された場所のおすすめ料理を教えるエージェント",
    instructions: "おすすめ料理を聞かれたらGetLocalFoodツールを使って答えてください。結果だけ簡潔に返してください。",
    tools: [AIFunctionFactory.Create(GetLocalFood)]);

// === メインエージェント: 旅行プランナー ===
// 専門エージェントを「ツール」として登録する
var plannerAgent = new ChatClientAgent(
    chatClient,
    name: "TravelPlanner",
    instructions: """
        あなたは旅行プランナーです。
        ユーザーが場所を指定したら、以下の手順で答えてください:
        1. WeatherAgentツールを使ってその場所の天気を調べる
        2. FoodAgentツールを使ってその場所のおすすめ料理を調べる
        3. 天気と料理の情報をまとめて、旅行アドバイスを日本語で答える
        """,
    tools: [
        weatherAgent.AsAIFunction(),  // エージェントをツールとして登録
        foodAgent.AsAIFunction()      // エージェントをツールとして登録
    ]);

Console.WriteLine("=== 旅行プランナーに質問 ===\n");
Console.WriteLine(await plannerAgent.RunAsync("長崎に旅行したいです"));

// --- ツール定義 ---
[Description("指定された場所の現在の天気を取得する")]
static string GetWeather([Description("天気を調べたい場所")] string location)
{
    Console.WriteLine($"  [ツール] GetWeather(\"{location}\")");
    return $"{location}の天気: 晴れ、気温22度、湿度45%";
}

[Description("指定された場所のおすすめご当地グルメを取得する")]
static string GetLocalFood([Description("グルメを調べたい場所")] string location)
{
    Console.WriteLine($"  [ツール] GetLocalFood(\"{location}\")");
    var foods = new Dictionary<string, string>
    {
        ["長崎"] = "ちゃんぽん、皿うどん、カステラ、トルコライス",
        ["東京"] = "もんじゃ焼き、深川めし、江戸前寿司",
        ["大阪"] = "たこ焼き、お好み焼き、串カツ",
    };
    var result = foods.GetValueOrDefault(location, "郷土料理いろいろ");
    return $"{location}のおすすめグルメ: {result}";
}
