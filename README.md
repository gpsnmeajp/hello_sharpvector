# hello_sharpvector

SharpVectorを使用したベクトルデータベースのサンプルプロジェクトです。

## 概要

このプロジェクトは、[SharpVector](https://github.com/Build5Nines/SharpVector)ライブラリを使用して、テキストの埋め込みとベクトル検索を行うC#のサンプルアプリケーションです。

## 機能

- テキストファイル（`text.txt`）から行を読み込み、ベクトルデータベースに追加
- OpenAI互換APIを使用したテキストの埋め込み生成
- ユーザークエリに基づく類似テキストの検索

## 必要環境

- .NET 9.0 SDK
- OpenAI互換のエンベディングAPIサーバー（別途用意が必要です, Base64形式に対応している必要があります）

例: https://github.com/gpsnmeajp/fake-openai-server

## 依存パッケージ

- [Build5Nines.SharpVector](https://www.nuget.org/packages/Build5Nines.SharpVector/) v2.2.0
- [Build5Nines.SharpVector.OpenAI](https://www.nuget.org/packages/Build5Nines.SharpVector.OpenAI/) v2.0.4

## セットアップ

1. OpenAI互換のエンベディングAPIサーバーを起動します（例: `http://127.0.0.1:8081/v1`）

2. `text.txt`ファイルに検索対象のテキストを行ごとに記述します。

3. プロジェクトをビルドして実行します：

```bash
dotnet build
dotnet run
```

## 使い方

1. プログラムを起動すると、`text.txt`から自動的にテキストが読み込まれます。
2. プロンプトが表示されたら、検索したいクエリを入力します。
3. 類似度の高い上位15件の結果が表示されます。
4. `exit`と入力するとプログラムが終了します。

## サンプルコード

```csharp
var vdb = new BasicOpenAIMemoryVectorDatabase(embeddingClient);

// テキストを追加
vdb.AddText("サンプルテキスト", metadata: "Source: text.txt");

// 検索
var results = await vdb.SearchAsync("検索クエリ", pageCount: 15);
foreach (var result in results.Texts)
{
    Console.WriteLine($"Score: {result.Similarity}, Text: {result.Text}");
}
```

## ライセンス

MIT-0

## 参考リンク

- [SharpVector GitHub](https://github.com/Build5Nines/SharpVector)
- [Build5Nines](https://build5nines.com/)

