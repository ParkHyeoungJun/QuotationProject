CREATE TABLE [dbo].[Holiday]
(
	[Id] INT NOT NULL PRIMARY KEY Identity(1,1)			 --일정
	,[Name] NVARCHAR(200) NOT NULL				--휴무일명	
	,[Date] DATE NOT NULL						--휴무일
	,IsRecurring BIT NOT NULL					--매년 반복 여부
)
