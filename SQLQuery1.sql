CREATE TABLE [dbo].[Users] (
    [UserId] INT IDENTITY (1, 1) NOT NULL,
    [Username] NVARCHAR (50) NOT NULL,
    [Email] NVARCHAR (100) NOT NULL,
    [Password] NVARCHAR (255) NOT NULL,
    [FullName] NVARCHAR (100) NOT NULL,
    [CreatedDate] DATETIME NOT NULL DEFAULT (getdate()),
    [LastLogin] DATETIME NULL,
    PRIMARY KEY CLUSTERED ([UserId] ASC),
    UNIQUE NONCLUSTERED ([Username] ASC),
    UNIQUE NONCLUSTERED ([Email] ASC)
);