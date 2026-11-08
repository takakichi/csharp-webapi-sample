# シーケンス図

## 正常系

```mermaid
sequenceDiagram
    autonumber
    participant P as Program.cs
    participant W as WebServiceClient.cs
    participant A as ASMX Webサービス（モック/本番）
    participant X as EmployeeXmlParser.cs
    participant R as EmployeeRepository.cs
    participant D as SQL Server
    P->>P: App.config読込
    P->>W: GetEmployee(社員ID)
    W->>A: SOAPリクエスト（Web参照）
    A-->>W: SOAPレスポンス
    W-->>P: XmlNode
    P->>X: Parse(XmlNode)
    X-->>P: List<Employee>
    loop 社員データ1件ずつ
        P->>R: Save(Id, Name)
        R->>D: UPDATE / 対象なしならINSERT
        D-->>R: 実行結果
        R-->>P: 完了
    end
    P->>P: 終了コード0
```

## 異常系

```mermaid
sequenceDiagram
    autonumber
    participant P as Program.cs
    participant W as WebServiceClient.cs
    participant A as ASMX Webサービス
    participant X as EmployeeXmlParser.cs
    participant R as EmployeeRepository.cs
    participant D as SQL Server
    P->>W: GetEmployee(社員ID)
    W->>A: SOAPリクエスト
    alt SOAP Fault・通信エラー・タイムアウト
        A--xW: エラーまたは応答なし
        W-->>P: 例外
    else 正常応答
        A-->>W: SOAPレスポンス
        W-->>P: XmlNode
        P->>X: Parse(XmlNode)
        alt XML解析エラー
            X-->>P: 例外
        else XML解析成功
            X-->>P: 社員データ一覧
            loop 1件ずつ
                P->>R: Save(社員データ)
                R->>D: UPDATE / INSERT
                alt SQLエラー
                    D-->>R: 例外
                    R-->>P: 例外
                else 正常
                    D-->>R: 完了
                    R-->>P: 完了
                end
            end
        end
    end
    opt 例外発生
        P->>P: 標準エラー出力
        P->>P: 終了コード1
    end
```

※ DB処理は1件ごとに接続・実行します。バッチ全体を一括ロールバックするトランザクションはありません。
