IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [ContactMessages] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    [Email] nvarchar(254) NOT NULL,
    [PhoneNumber] nvarchar(20) NOT NULL,
    [Subject] nvarchar(200) NOT NULL,
    [Message] nvarchar(4000) NOT NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ContactMessages] PRIMARY KEY ([Id])
);

CREATE TABLE [Leads] (
    [Id] uniqueidentifier NOT NULL,
    [FullName] nvarchar(150) NOT NULL,
    [Email] nvarchar(254) NOT NULL,
    [PhoneNumber] nvarchar(20) NOT NULL,
    [LoanType] nvarchar(100) NOT NULL,
    [RequestedAmount] decimal(18,2) NULL,
    [City] nvarchar(100) NOT NULL,
    [Message] nvarchar(2000) NOT NULL,
    [Status] nvarchar(50) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Leads] PRIMARY KEY ([Id])
);

CREATE TABLE [LoanProducts] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    [Slug] nvarchar(150) NOT NULL,
    [ShortDescription] nvarchar(500) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_LoanProducts] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_LoanProducts_Slug] ON [LoanProducts] ([Slug]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261005105424_InitialCreate', N'10.0.8');

COMMIT;
GO

