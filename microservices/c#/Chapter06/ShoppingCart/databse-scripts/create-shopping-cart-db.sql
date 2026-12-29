CREATE DATABASE ShoppingCart
GO

USE [ShoppingCart]
GO

CREATE TABLE [dbo].[ShoppingCart](
  [ID] int IDENTITY(1,1) PRIMARY KEY,
  [UserId] [bigint] NOT NULL,
  -- 1人のユーザーが持てるカートは1つ
  CONSTRAINT ShoppingCartUnique UNIQUE([UserId])
)
GO


CREATE TABLE [dbo].[ShoppingCartItem](
  [ID] int IDENTITY(1,1) PRIMARY KEY,
	[ShoppingCartId] [int] NOT NULL,
	[ProductCatalogId] [bigint] NOT NULL,
	[ProductName] [nvarchar](100) NOT NULL,
	[ProductDescription] [nvarchar](500) NULL,
	[Amount] [decimal](18, 2) NOT NULL,
	[Currency] [nvarchar](5) NOT NULL
)

GO

ALTER TABLE [dbo].[ShoppingCartItem]  WITH CHECK ADD CONSTRAINT [FK_ShoppingCart] FOREIGN KEY([ShoppingCartId])
REFERENCES [dbo].[ShoppingCart] ([Id])
GO

ALTER TABLE [dbo].[ShoppingCartItem] CHECK CONSTRAINT [FK_ShoppingCart]
GO

CREATE INDEX ShoppingCartItem_ShoppingCartId
ON [dbo].[ShoppingCartItem] (ShoppingCartId)
GO

CREATE TABLE [dbo].[EventStore](
  [ID] int IDENTITY(1,1) PRIMARY KEY,
  [Name] [nvarchar](100)  NOT NULL,
  [OccurredAt] [datetimeoffset] NOT NULL,
  [Content][nvarchar](max) NOT NULL
)
GO
