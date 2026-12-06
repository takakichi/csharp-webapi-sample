# XML WebAPI CSV出力ツール 仕様書・利用手順

Rev1.0 | 2026-12-06

## 1. 目的
IISのWindows統合認証が設定されたWebAPIからHTTP GETでXMLを取得し、Listに変換してCSVに保存する。接続先やレコード構造を引数で変更できる汎用コンソールツールとする。

## 2. 動作環境
- Windows、Visual Studio 2022、.NET Framework 4.7（開発時は対応Targeting Packが必要）。
- C#、外部ライブラリなし。SDK形式のプロジェクトを採用。
- IIS側でWindows統合認証および対象APIのHTTP GETが許可されていること。
- 実行ユーザーにアクセス権が必要。NTLM/Kerberosの選択は環境に依存する。

## 3. 処理構成
```mermaid
flowchart TD
 A[Program: 引数検証] --> B[XmlApiClient: HTTP GET]
 B --> C[XmlListConverter: XPath抽出・List変換]
 C --> D[CsvExporter: CSV出力]
 D --> E[result.csv]
```

| ファイル | 役割 |
|---|---|
| Program.cs | 引数検証、処理制御、ログ、終了コード |
| XmlApiClient.cs | Windows統合認証、XML取得 |
| XmlListConverter.cs | XMLからListへの変換 |
| CsvExporter.cs | ListからCSVへの出力 |

## 4. 機能仕様

### 4.1 HTTP通信
- HttpClientHandler.UseDefaultCredentials = true。ID・パスワードを保持しない。
- GET、タイムアウト30秒、リダイレクト自動追跡なし。
- HTTP 2xx以外はエラー。通信例外も終了コード2。
- 応答は文字列として読み込む。文字コードはHTTP応答のcharset等に依存する。
- HTTPSを推奨。証明書検証を無効化しない。

### 4.2 XML変換
- XPathでレコード要素を選択し、直下の子要素を `List<Dictionary<string, string>>` に変換する。
- キーは要素のLocalName、値は文字列。大文字小文字を区別する。
- 属性は無視する。入れ子の項目、同一レコード内のキー重複、子要素なしのレコードはエラー。
- DTDと外部エンティティの解決を禁止する。
- 0件は終了コード4。XPath誤指定と真の0件は区別しない。

### 4.3 CSV出力
- 全レコードのキーの和集合をヘッダーとし、欠落項目は空欄。
- ヘッダー順はDictionary列挙で最初に出現した順。XML出現順を意図するが.NET FrameworkのDictionary列挙順は保証されない。
- カンマ区切り、UTF-8 BOM付き、Windows上ではCRLF改行。
- カンマ、改行、二重引用符を含む項目は二重引用符で囲み、内部の二重引用符は二重化する。
- 既存ファイルは上書き。出力先の親フォルダは事前作成する。
- 0件や変換失敗では出力処理を行わない（既存CSVは残る）。書き込み途中の失敗では不完全なCSVが残り得る。

## 5. ビルド・実行
1. ZIPを展開し、XmlApiClient.slnをVisual Studio 2022で開く。
2. .NET Framework 4.7 Targeting Packがインストール済みであることを確認する。
3. Release / Any CPUでビルドする。
4. 通常は XmlApiClient/bin/Release/net47/ にEXEが生成される。コマンドプロンプトで実行する。

```cmd
XmlApiClient.exe "http://server01/Service.asmx/GetEmployees" "/Results/Record" "result.csv"
```

| 引数 | 内容 |
|---|---|
| 1 | HTTP/HTTPS URL |
| 2 | レコード抽出XPath |
| 3 | CSV出力ファイルパス |

URLのクエリに & が含まれる場合も全体を二重引用符で囲む。URLはログに出るため秘密情報を含めない。

名前空間付きASMXの例：
```cmd
XmlApiClient.exe "http://server01/Service.asmx/GetEmployees" "/*[local-name()='ArrayOfEmployee']/*[local-name()='Employee']" "result.csv"
```

local-name() は名前空間を区別しないため、異なる名前空間に同名要素がある場合は対象を絞ること。

別ユーザーでの確認（ログオン権限が必要）：
```cmd
runas /user:COMPANY\user02 cmd.exe
```
起動したコマンドプロンプトでEXEを実行する。

## 6. 終了コード
| コード | 意味 |
|---:|---|
| 0 | CSV出力成功 |
| 1 | 引数数・URL不正 |
| 2 | HTTPエラーまたはHttpRequestException |
| 3 | TaskCanceledException（通常はタイムアウト） |
| 4 | XPath一致レコードなし |
| 9 | その他の例外（XML不正、XPath不正、書き込み失敗など） |

`echo %ERRORLEVEL%` で確認する。バッチ処理では成功時のみCSVを利用すること。

## 7. サンプル
samples/result.xml と samples/result.csv は入力例と期待出力例。実行結果ではない。Rev1.0はXMLファイル直接入力には対応しない。

## 8. 動作確認チェックリスト
- [ ] Windows統合認証で接続できる
- [ ] 複数件・1件の出力が正しい
- [ ] 0件で終了コード4
- [ ] 日本語が文字化けしない
- [ ] カンマ・改行・引用符が正しく出力される
- [ ] 欠落項目は空欄、追加項目はヘッダーに含まれる
- [ ] 名前空間付きXMLをXPathで抽出できる
- [ ] 不正XML・不正XPath・DTD・入れ子・重複項目でエラー
- [ ] HTTP 401・302で終了コード2
- [ ] タイムアウトで終了コード3
- [ ] 書き込み権限不足で終了コード9

## 9. 制約・留意事項
- XML全体とListをメモリ保持するため大量データ向けではない。
- 属性、複雑な階層、SOAP内部の文字列化XML等は対象外。
- Excelの数式として解釈される値の無害化は未実装。信頼できないデータをExcelで開く際は注意する。
- 厳密な列順、固定ヘッダー、原子的なファイル置換は未実装。
- Windows環境でのビルド、IIS接続、実行試験は未実施。

## 10. 今後の拡張候補（未実装）
- Rev1.1: XMLファイル直接入力
- Rev1.2: 出力列・列順指定
- Rev1.3: 設定ファイル対応
- 将来: 共通ライブラリ化
