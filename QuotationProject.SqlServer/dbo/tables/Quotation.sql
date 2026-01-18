CREATE TABLE [dbo].[Quotation] (
    [Id]            BIGINT          IDENTITY (1, 1) NOT NULL PRIMARY KEY ,
    [QuoteNumber] VARCHAR (50)    NOT NULL,
    [ClientName] nvarchar(200)   NOT NULL,
    [QuoteDate] DATE            NOT NULL,
    [Context]	  NVARCHAR(MAX)             NULL,
    [TotalAmount]   DECIMAL (18, 2) NOT NULL,
    [Idx]           BIGINT          NULL,
    [CreatedAt]     DATETIME        NOT NULL
);