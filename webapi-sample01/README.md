# WebServiceBatch サンプル (.NET Framework 4.7)

これまでの会話で提示したコードを、バッチ本体とモックWebサービスに分けて収録しています。`SqlExecutor.cs` は含みません。

## 構成

- `WebServiceBatch/`: HTTP GET → XML解析 → SQL Serverへの1件ずつUPDATE/INSERT
- `MockWebService/`: HttpListenerで固定XMLを返すテスト用HTTPサーバ

## 処理シーケンス図

以下はバッチの正常処理と主な異常処理を示したMermaid形式のシーケンス図です。GitHubなどMermaid対応のMarkdownビューアで表示できます。

```mermaid
sequenceDiagram
    autonumber
    participant TS as タスクスケジューラ
    participant P as Program
    participant W as WebServiceClient
    participant API as Webサービス
    participant X as XmlDataParser
    participant D as DatabaseService
    participant DB as SQL Server

    TS->>P: バッチ起動
    P->>P: App.config読込
    P->>W: GetXmlAsync(URL)
    W->>API: HTTP GET
    alt HTTP通信成功
        API-->>W: XMLレスポンス
        W-->>P: XML文字列
        P->>X: Parse(XML文字列)
        alt XML解析成功
            X-->>P: List<ItemData>
            P->>D: Save(items)
            D->>DB: 接続・トランザクション開始
            loop 取得データの件数分
                D->>DB: UPDATE
                alt 更新対象なし
                    D->>DB: INSERT
                end
            end
            alt DB登録成功
                D->>DB: COMMIT
                D-->>P: 正常終了
                P-->>TS: 正常終了 (0)
            else DB登録エラー
                D->>DB: ROLLBACK
                D--xP: 例外
                P-->>TS: 異常終了 (1)
            end
        else XML解析エラー
            X--xP: 例外
            P-->>TS: 異常終了 (1)
        end
    else HTTP通信エラー・タイムアウト
        API--xW: エラー・タイムアウト
        W--xP: 例外
        P-->>TS: 異常終了 (1)
    end
```

XML解析が完了するまではDB登録を開始しません。DB登録中に例外が発生した場合はロールバックします。なお、図中のタスクスケジューラは想定する実行元であり、手動実行も可能です。

## Visual Studio 2022での準備

1. 「コンソール アプリ (.NET Framework)」で `WebServiceBatch` と `MockWebService` の2つのプロジェクトを作成し、ターゲットを .NET Framework 4.7（または4.7.2）にします。
2. 各フォルダの `.cs` ファイルを対応するプロジェクトへ追加します。バッチの `App.config` はプロジェクトの設定ファイルとして追加・置換します。
3. バッチで `System.Configuration`, `System.Data`, `System.Net.Http`, `System.Xml.Linq` の参照を確認します。
4. テスト用SQL Serverで `WebServiceBatch/CreateSampleTable.sql` を実行します（既に同名テーブルがある場合は実行しないでください）。
5. `App.config` の `MainDb` をテスト用DBの接続先に変更します。
6. モックを起動してからバッチを実行します。

## テスト用URL

- 正常: `http://localhost:8080/service/getdata?mode=normal`
- HTTP 500: `http://localhost:8080/service/getdata?mode=error`
- 不正XML: `http://localhost:8080/service/getdata?mode=invalid`
- 0件: `http://localhost:8080/service/getdata?mode=empty`
- タイムアウト: `http://localhost:8080/service/getdata?mode=timeout`

バッチはコマンドライン引数でURLを上書きできます。正常終了コードは0、異常終了コードは1です。

## 注意

- `DatabaseService.cs` の `Items` テーブルとカラムは説明用サンプルです。実際のDB構造に合わせて変更してください。
- 全件を1トランザクションで登録します。テスト用DBを使用してください。
- モックのタイムアウトモードは35秒待機し、バッチのタイムアウトは30秒です。
- HttpListenerのURL予約が必要な環境では、適切な権限で `netsh http add urlacl url=http://localhost:8080/ user=DOMAIN\\Username` を実行してください。
- 以前提示した実装をまとめたものであり、実環境でのコンパイル・結合テストは未実施です。
