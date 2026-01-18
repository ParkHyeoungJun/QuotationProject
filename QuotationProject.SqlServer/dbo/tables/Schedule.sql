CREATE TABLE [dbo].[Schedule]
(
	[Id] INT NOT NULL PRIMARY KEY Identity(1,1)			, --일정
	Title NVARCHAR(200) NOT NULL						, --일정명
	[Start] DATETIME NOT NULL							, --시작일시
	[End] DATETIME NOT NULL								,--종료일시
	--AllDay BIT NOT NULL									,--종일여부
	[Description] NVARCHAR(MAX) NULL					,--설명
	Color NVARCHAR(50) NULL								,--색상
)
