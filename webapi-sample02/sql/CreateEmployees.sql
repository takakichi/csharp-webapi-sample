-- SampleDBを事前に作成し、対象データベースで実行してください。
CREATE TABLE dbo.Employees
(
    Id varchar(20) NOT NULL PRIMARY KEY,
    Name nvarchar(100) NOT NULL
);
