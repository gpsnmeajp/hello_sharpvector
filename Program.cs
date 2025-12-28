using Build5Nines.SharpVector;
using OpenAI;

using Build5Nines.SharpVector.OpenAI;

var modelName = "0000";
var credential = new System.ClientModel.ApiKeyCredential("00000");
var openAIClient = new OpenAIClient(credential ,new OpenAIClientOptions
{
    Endpoint = new Uri("http://127.0.0.1:8081/v1"), // base64での応答に対応しているサーバーである必要があります。
});
var embeddingClient = openAIClient.GetEmbeddingClient(modelName);
var vdb = new BasicOpenAIMemoryVectorDatabase(embeddingClient);

// text.txtから1行ずつ読み込み、ベクトルデータベースに追加する

Console.WriteLine("Loading texts from text.txt...");
var lines = System.IO.File.ReadAllLines("text.txt");
foreach (var line in lines)
{
    if (string.IsNullOrWhiteSpace(line))
    {
        continue;
    }
    Console.WriteLine($"Adding line: {line}");
    vdb.AddText(line, metadata: $"Source: text.txt");
}

// ユーザーからのクエリを受け取り、類似テキストを検索するループ
Console.WriteLine("You can now enter your queries.");
while (true)
{
    Console.Write("Enter your query (or 'exit' to quit): ");
    var query = Console.ReadLine();
    if (query == "exit")
    {
        break;
    }

    var results = await vdb.SearchAsync(query, pageCount: 15);
    Console.WriteLine("Top 15 similar texts:");
    foreach (var result in results.Texts)
    {
        Console.WriteLine($"Score: {result.Similarity}, Text: {result.Text}, Metadata: {result.Metadata}");
    }
}