# ASMX Webサービス呼び出しバッチ サンプル

.NET Framework 4.7 / C# / Visual Studio 2022 / SQL Server を対象とした最小構成の参考ソースです。

**重要**: このZIPはソース一式であり、Visual Studioの `.sln` / `.csproj` とWeb参照の自動生成コードは含みません。下記手順でプロジェクトを作成してください。**本番ASMXのWSDLと一致することは未確認**です。モックの `GetEmployee(string) -> XmlNode` を仮の契約としています。

## ファイル構成

```text
AsmxBatchSample/
├── README.md
├── Batch/
│   ├── Program.cs
│   ├── WebServiceClient.cs
│   ├── EmployeeXmlParser.cs
│   ├── EmployeeRepository.cs
│   └── App.config
├── MockEmployeeService/
│   ├── EmployeeService.asmx
│   ├── EmployeeService.asmx.cs
│   └── Web.config
├── sql/
│   └── CreateEmployees.sql
└── docs/
    └── sequence.md
```

## 1. モックWebサービスの作成

1. Visual Studio 2022で「ASP.NET Web アプリケーション (.NET Framework)」を作成し、ターゲットを **.NET Framework 4.7** にする。Web Forms等のテンプレートを選択可能。
2. プロジェクト名/既定名前空間を `MockEmployeeService` にする。
3. `MockEmployeeService/` 内のASMX、コードビハインド、Web.configをプロジェクトに配置する（既存Web.configがある場合は設定を統合）。
4. ASMXファイルの `Class` 属性が `MockEmployeeService.EmployeeService` と一致することを確認。
5. IIS Expressで起動し、`http://localhost:<実際のポート>/EmployeeService.asmx?WSDL` が表示されることを確認する。

## 2. バッチプロジェクトの作成

1. 「コンソール アプリ (.NET Framework)」でプロジェクト `XmlWebServiceBatch` を作成し、ターゲットを **.NET Framework 4.7** にする。
2. `Batch/` 内の `.cs` と `App.config` を配置する。
3. `System.Configuration`、`System.Data`、`System.Xml`、`System.Web.Services` など必要なFrameworkアセンブリ参照を確認する。
4. プロジェクト右クリック → **サービス参照の追加** → **詳細設定** → **Web参照の追加** でモックの `.asmx?WSDL` を指定する。
5. Web参照名を `EmployeeService` にする。生成されたクラスが `EmployeeService.EmployeeService` であることを確認する（異なる場合は `WebServiceClient.cs` を修正）。
6. `App.config` の `WebServiceUrl` をモックの実際のURLに書き換える。
7. `sql/CreateEmployees.sql` をテスト用 `SampleDB` に実行し、接続文字列 `MainDb` を調整する。
8. モックを起動したままバッチを実行する。

## 3. 実行例

```bat
XmlWebServiceBatch.exe 1001
XmlWebServiceBatch.exe 0
XmlWebServiceBatch.exe FAULT
XmlWebServiceBatch.exe SLOW
```

| 引数 | モックの動作 | 期待結果 |
|---|---|---|
| 1001 | 社員2件 | 2件UPSERT、終了コード0 |
| 0 | 0件 | DB更新なし、終了コード0 |
| FAULT | SOAP Fault | 標準エラー出力、終了コード1 |
| SLOW | 70秒待機 | クライアント60秒タイムアウト、終了コード1（環境により例外型は異なる） |

モックは簡略化のため、通常の社員IDを渡しても同じ2件を返します。

## 4. 本番サービスへ切り替える前の確認

- 本番ASMXのWSDLでメソッド名、引数、戻り値型、XML名前空間を確認する。
- 戻り値が `string` や独自型なら `WebServiceClient.cs` とパーサーを修正する。
- 本番WSDLの契約がモックと違う場合、**URL変更だけでは切り替えられない**。本番Web参照を再生成して呼び出しコードを合わせる。
- `Credentials = CredentialCache.DefaultCredentials` は実行ユーザーの資格情報を使用する。タスクスケジューラの実行アカウント権限を確認する。
- 本番ではHTTPSを優先し、ログに個人情報や接続文字列を出力しない。

## 5. 設計上の注意

- DBは1件ずつ `UPDATE` → 更新0件なら `INSERT`。単純なサンプルであり、同時更新時の競合制御は省略。
- SQL Serverへの接続は1件ごとに開く。件数が多い場合は接続再利用を検討。
- バッチ全体のトランザクションはなし。途中失敗時、先行更新は残る。
- XMLの内容・件数の厳密な妥当性検証、ログ保存、リトライは省略。
- モックは匿名アクセスを想定。実際のIIS認証設定に応じて調整。
- `Reference.cs` はWeb参照追加時に自動生成されるため同梱しない。

## 6. シーケンス図

正常系と異常系のMermaidシーケンス図は [docs/sequence.md](docs/sequence.md) に収録しています。
