CREATE DATABASE IF NOT EXISTS [formgenerator];
GO
USE [formgenerator];
GO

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
GO

CREATE TABLE [Forms] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Title] nvarchar(200) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Forms] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [FormDatas] (
    [Id] int NOT NULL IDENTITY,
    [FormId] int NOT NULL,
    [JsonData] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_FormDatas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FormDatas_Forms_FormId] FOREIGN KEY ([FormId]) REFERENCES [Forms] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [FormFields] (
    [Id] int NOT NULL IDENTITY,
    [FormId] int NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Label] nvarchar(100) NOT NULL,
    [Type] int NOT NULL,
    [Required] bit NOT NULL,
    [Order] int NOT NULL,
    [Configuration] nvarchar(500) NULL,
    CONSTRAINT [PK_FormFields] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FormFields_Forms_FormId] FOREIGN KEY ([FormId]) REFERENCES [Forms] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_FormDatas_FormId] ON [FormDatas] ([FormId]);
GO

CREATE INDEX [IX_FormFields_FormId] ON [FormFields] ([FormId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260108160718_InitialCreate', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [FormFields] ADD [GroupName] nvarchar(100) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260110200635_AddFieldGrouping', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[FormFields]') AND [c].[name] = N'GroupName');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [FormFields] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [FormFields] DROP COLUMN [GroupName];
GO

ALTER TABLE [FormFields] ADD [GroupId] int NULL;
GO

CREATE TABLE [FormFieldGroups] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Order] int NOT NULL,
    [FormId] int NOT NULL,
    CONSTRAINT [PK_FormFieldGroups] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FormFieldGroups_Forms_FormId] FOREIGN KEY ([FormId]) REFERENCES [Forms] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_FormFields_GroupId] ON [FormFields] ([GroupId]);
GO

CREATE INDEX [IX_FormFieldGroups_FormId] ON [FormFieldGroups] ([FormId]);
GO

ALTER TABLE [FormFields] ADD CONSTRAINT [FK_FormFields_FormFieldGroups_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [FormFieldGroups] ([Id]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260110201106_AddFormFieldGroup', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [FormFieldGroups] ADD [ShowBorder] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [FormFieldGroups] ADD [ShowTitle] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260110202938_AddGroupStyling', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [FormFields] ADD [ShowLabel] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260110211905_AddFieldShowLabel', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [FormFields] ADD [VisibleInList] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260110214506_AddFieldVisibleInList', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Forms] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [FormFields] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [FormFieldGroups] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [FormDatas] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260110215310_AddSoftDeleteSupport', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[Forms].[CreatedAt]', N'CreatedDate', N'COLUMN';
GO

EXEC sp_rename N'[FormDatas].[CreatedAt]', N'CreatedDate', N'COLUMN';
GO

ALTER TABLE [Forms] ADD [DeletedDate] datetime2 NULL;
GO

ALTER TABLE [Forms] ADD [ModifiedDate] datetime2 NULL;
GO

ALTER TABLE [FormFields] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [FormFields] ADD [DeletedDate] datetime2 NULL;
GO

ALTER TABLE [FormFields] ADD [ModifiedDate] datetime2 NULL;
GO

ALTER TABLE [FormFieldGroups] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [FormFieldGroups] ADD [DeletedDate] datetime2 NULL;
GO

ALTER TABLE [FormFieldGroups] ADD [ModifiedDate] datetime2 NULL;
GO

ALTER TABLE [FormDatas] ADD [DeletedDate] datetime2 NULL;
GO

ALTER TABLE [FormDatas] ADD [ModifiedDate] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260110220054_AddAuditColumns', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Roles] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [DeletedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Email] nvarchar(100) NOT NULL,
    [Password] nvarchar(100) NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [DeletedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [UserRoles] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [RoleId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [DeletedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
GO

CREATE INDEX [IX_UserRoles_UserId] ON [UserRoles] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260110221355_AddUserManagement', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Users] ADD [RefreshToken] nvarchar(max) NULL;
GO

ALTER TABLE [Users] ADD [RefreshTokenExpiryTime] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260111011250_AddRefreshTokenToUser', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Users] ADD [SecurityStamp] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260111012005_AddSecurityStampToUser', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Users] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260111014220_AddIsActiveToUser', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Users] ADD [CreatedBy] int NULL;
GO

ALTER TABLE [Users] ADD [DeletedBy] int NULL;
GO

ALTER TABLE [Users] ADD [ModifiedBy] int NULL;
GO

ALTER TABLE [UserRoles] ADD [CreatedBy] int NULL;
GO

ALTER TABLE [UserRoles] ADD [DeletedBy] int NULL;
GO

ALTER TABLE [UserRoles] ADD [ModifiedBy] int NULL;
GO

ALTER TABLE [Roles] ADD [CreatedBy] int NULL;
GO

ALTER TABLE [Roles] ADD [DeletedBy] int NULL;
GO

ALTER TABLE [Roles] ADD [ModifiedBy] int NULL;
GO

ALTER TABLE [Forms] ADD [CreatedBy] int NULL;
GO

ALTER TABLE [Forms] ADD [DeletedBy] int NULL;
GO

ALTER TABLE [Forms] ADD [ModifiedBy] int NULL;
GO

ALTER TABLE [FormFields] ADD [CreatedBy] int NULL;
GO

ALTER TABLE [FormFields] ADD [DeletedBy] int NULL;
GO

ALTER TABLE [FormFields] ADD [ModifiedBy] int NULL;
GO

ALTER TABLE [FormFieldGroups] ADD [CreatedBy] int NULL;
GO

ALTER TABLE [FormFieldGroups] ADD [DeletedBy] int NULL;
GO

ALTER TABLE [FormFieldGroups] ADD [ModifiedBy] int NULL;
GO

ALTER TABLE [FormDatas] ADD [CreatedBy] int NULL;
GO

ALTER TABLE [FormDatas] ADD [DeletedBy] int NULL;
GO

ALTER TABLE [FormDatas] ADD [ModifiedBy] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260111023849_AddUserTrackingFields', N'8.0.0');
GO

COMMIT;
GO

