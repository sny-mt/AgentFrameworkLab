using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace ToolkitAgent;

/// <summary>
/// エージェントが使える実用ツール集
/// </summary>
static class Tools
{
    // === ファイル操作 ===

    [Description("指定パスのファイル一覧を取得する。パスを省略するとカレントディレクトリを使用する")]
    public static string ListFiles(
        [Description("ディレクトリのパス")] string path = ".",
        [Description("検索パターン (例: *.txt, *.cs)")] string pattern = "*")
    {
        if (!Directory.Exists(path))
            return $"エラー: ディレクトリ '{path}' が見つかりません";

        var entries = Directory.GetFileSystemEntries(path, pattern)
            .Select(e =>
            {
                var isDir = Directory.Exists(e);
                var info = isDir ? new DirectoryInfo(e) : null;
                var fInfo = isDir ? null : new FileInfo(e);
                var size = isDir ? "<DIR>" : FormatSize(fInfo!.Length);
                var name = Path.GetFileName(e);
                return $"  {(isDir ? "[DIR]" : "     ")} {size,10}  {name}";
            });

        return $"ディレクトリ: {Path.GetFullPath(path)}\n{string.Join('\n', entries)}";
    }

    [Description("テキストファイルの内容を読み取る")]
    public static string ReadFile([Description("読み取るファイルのパス")] string filePath)
    {
        if (!File.Exists(filePath))
            return $"エラー: ファイル '{filePath}' が見つかりません";

        var content = File.ReadAllText(filePath);
        if (content.Length > 3000)
            content = content[..3000] + $"\n... (残り {content.Length - 3000} 文字省略)";

        return content;
    }

    [Description("テキストファイルに内容を書き込む。ファイルが存在しない場合は新規作成する")]
    public static string WriteFile(
        [Description("書き込むファイルのパス")] string filePath,
        [Description("書き込む内容")] string content)
    {
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(filePath, content);
        return $"ファイル '{filePath}' に {content.Length} 文字を書き込みました";
    }

    // === Web ===

    [Description("指定URLからWebページやAPIのテキストコンテンツを取得する")]
    public static async Task<string> FetchUrl([Description("取得するURL")] string url)
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            http.DefaultRequestHeaders.Add("User-Agent", "ToolkitAgent/1.0");
            var response = await http.GetStringAsync(url);

            if (response.Length > 3000)
                response = response[..3000] + $"\n... (残り {response.Length - 3000} 文字省略)";

            return response;
        }
        catch (Exception ex)
        {
            return $"エラー: {ex.Message}";
        }
    }

    // === 日時 ===

    [Description("現在の日時を取得する")]
    public static string GetCurrentDateTime()
    {
        var now = DateTime.Now;
        var dayOfWeek = now.ToString("dddd", new System.Globalization.CultureInfo("ja-JP"));
        return $"{now:yyyy年MM月dd日} ({dayOfWeek}) {now:HH:mm:ss}";
    }

    // === 計算 ===

    [Description("数式を計算する。四則演算、累乗、剰余に対応 (例: 2+3, 10*5, 2^8, 17%3)")]
    public static string Calculate([Description("計算する数式")] string expression)
    {
        try
        {
            // 安全な数式評価（簡易実装）
            var result = EvaluateExpression(expression.Trim());
            return $"{expression} = {result}";
        }
        catch (Exception ex)
        {
            return $"計算エラー: {ex.Message}";
        }
    }

    // === コマンド実行 ===

    [Description("シェルコマンドを実行して結果を返す。安全なコマンドのみ実行すること")]
    public static string RunCommand([Description("実行するコマンド")] string command)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c {command}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = System.Diagnostics.Process.Start(psi)!;
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit(10_000);

            var result = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(output))
                result.AppendLine(output.TrimEnd());
            if (!string.IsNullOrWhiteSpace(error))
                result.AppendLine($"[stderr] {error.TrimEnd()}");
            if (result.Length == 0)
                result.AppendLine("(出力なし)");

            if (result.Length > 3000)
                return result.ToString()[..3000] + "\n... (省略)";

            return result.ToString();
        }
        catch (Exception ex)
        {
            return $"コマンド実行エラー: {ex.Message}";
        }
    }

    // --- ヘルパー ---

    private static string FormatSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024.0:F1} KB",
        _ => $"{bytes / (1024.0 * 1024.0):F1} MB",
    };

    private static double EvaluateExpression(string expr)
    {
        // ^（累乗）を処理してから DataTable.Compute で計算
        expr = expr.Replace("^", "**");

        // 簡易的にスタックベースで評価
        var tokens = Tokenize(expr);
        return ParseExpression(tokens, 0, out _);
    }

    private static List<string> Tokenize(string expr)
    {
        var tokens = new List<string>();
        var num = new StringBuilder();
        foreach (var c in expr)
        {
            if (char.IsDigit(c) || c == '.')
            {
                num.Append(c);
            }
            else
            {
                if (num.Length > 0) { tokens.Add(num.ToString()); num.Clear(); }
                if (!char.IsWhiteSpace(c)) tokens.Add(c.ToString());
            }
        }
        if (num.Length > 0) tokens.Add(num.ToString());
        return tokens;
    }

    private static double ParseExpression(List<string> tokens, int pos, out int newPos)
    {
        var left = ParseTerm(tokens, pos, out pos);
        while (pos < tokens.Count && (tokens[pos] == "+" || tokens[pos] == "-"))
        {
            var op = tokens[pos++];
            var right = ParseTerm(tokens, pos, out pos);
            left = op == "+" ? left + right : left - right;
        }
        newPos = pos;
        return left;
    }

    private static double ParseTerm(List<string> tokens, int pos, out int newPos)
    {
        var left = ParsePower(tokens, pos, out pos);
        while (pos < tokens.Count && (tokens[pos] == "*" || tokens[pos] == "/" || tokens[pos] == "%"))
        {
            var op = tokens[pos++];
            var right = ParsePower(tokens, pos, out pos);
            left = op switch { "*" => left * right, "/" => left / right, _ => left % right };
        }
        newPos = pos;
        return left;
    }

    private static double ParsePower(List<string> tokens, int pos, out int newPos)
    {
        var baseVal = ParseAtom(tokens, pos, out pos);
        while (pos < tokens.Count && tokens[pos] == "*" && pos + 1 < tokens.Count && tokens[pos + 1] == "*")
        {
            pos += 2;
            var exp = ParseAtom(tokens, pos, out pos);
            baseVal = Math.Pow(baseVal, exp);
        }
        newPos = pos;
        return baseVal;
    }

    private static double ParseAtom(List<string> tokens, int pos, out int newPos)
    {
        if (tokens[pos] == "(")
        {
            var val = ParseExpression(tokens, pos + 1, out pos);
            if (pos < tokens.Count && tokens[pos] == ")") pos++;
            newPos = pos;
            return val;
        }
        newPos = pos + 1;
        return double.Parse(tokens[pos]);
    }
}
