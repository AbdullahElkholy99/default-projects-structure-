USE [MedRepTrackingDb];
GO

CREATE TABLE [Users] (
    [Id] UNIQUEIDENTIFIER NOT NULL,
    [UserName] NVARCHAR(100) NOT NULL,
    [NormalizedUserName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(256) NOT NULL,
    [NormalizedEmail] NVARCHAR(256) NOT NULL,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [EmailConfirmed] BIT NOT NULL,
    [PhoneNumber] NVARCHAR(32),
    [Status] INT NOT NULL,
    [FailedAccessCount] INT NOT NULL,
    [LockoutEnd] DATETIMEOFFSET,
    [SecurityStamp] NVARCHAR(MAX),
    [TwoFactorSecret] NVARCHAR(MAX),
    [TwoFactorEnabled] BIT NOT NULL,
    [FirstName] NVARCHAR(100),
    [LastName] NVARCHAR(100),
    [ProfileImageUrl] NVARCHAR(500),
    [ConcurrencyStamp] UNIQUEIDENTIFIER NOT NULL,
    [LastLoginAt] DATETIMEOFFSET,
    [CreatedAt] DATETIMEOFFSET NOT NULL,
    [CreatedBy] UNIQUEIDENTIFIER,
    [UpdatedAt] DATETIMEOFFSET,
    [UpdatedBy] UNIQUEIDENTIFIER,
    [IsDeleted] BIT NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

GO

CREATE TABLE [Roles] (
    [Id] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [NormalizedName] NVARCHAR(100) NOT NULL,
    [ConcurrencyStamp] UNIQUEIDENTIFIER NOT NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIMEOFFSET NOT NULL,
    [CreatedBy] UNIQUEIDENTIFIER,
    [UpdatedAt] DATETIMEOFFSET,
    [UpdatedBy] UNIQUEIDENTIFIER,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);

GO

CREATE TABLE [Permissions] (
    [Id] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [Code] NVARCHAR(50) NOT NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIMEOFFSET NOT NULL,
    [CreatedBy] UNIQUEIDENTIFIER,
    [UpdatedAt] DATETIMEOFFSET,
    [UpdatedBy] UNIQUEIDENTIFIER,
    CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id])
);

GO

CREATE TABLE [RolePermissions] (
    [RoleId] UNIQUEIDENTIFIER NOT NULL,
    [PermissionId] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([RoleId], [PermissionId]),
    CONSTRAINT [FK_RolePermissions_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_RolePermissions_Permissions_PermissionId] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions] ([Id]) ON DELETE CASCADE
);

GO

CREATE TABLE [AspNetUsers] (
    [Id] UNIQUEIDENTIFIER NOT NULL,
    [UserName] NVARCHAR(256),
    [NormalizedUserName] NVARCHAR(256),
    [Email] NVARCHAR(256),
    [NormalizedEmail] NVARCHAR(256),
    [EmailConfirmed] BIT NOT NULL DEFAULT 0,
    [PasswordHash] NVARCHAR(MAX),
    [SecurityStamp] NVARCHAR(MAX),
    [ConcurrencyStamp] UNIQUEIDENTIFIER NOT NULL,
    [PhoneNumber] NVARCHAR(256),
    [PhoneNumberConfirmed] BIT NOT NULL DEFAULT 0,
    [TwoFactorEnabled] BIT NOT NULL DEFAULT 0,
    [LockoutEnd] DATETIMEOFFSET,
    [LockoutEnabled] BIT NOT NULL DEFAULT 1,
    [AccessFailedCount] INT NOT NULL DEFAULT 0,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIMEOFFSET NOT NULL,
    [CreatedBy] UNIQUEIDENTIFIER,
    [UpdatedAt] DATETIMEOFFSET,
    [UpdatedBy] UNIQUEIDENTIFIER,
    [LastLoginAt] DATETIMEOFFSET,
    [ProfileImageUrl] NVARCHAR(500),
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

GO

-- Create indexes for AspNetUsers
CREATE INDEX [IX_AspNetUsers_Email] ON [AspNetUsers] ([Email]);
CREATE UNIQUE INDEX [IX_AspNetUsers_NormalizedEmail] ON [AspNetUsers] ([NormalizedEmail]);
CREATE UNIQUE INDEX [IX_AspNetUsers_NormalizedUserName] ON [AspNetUsers] ([NormalizedUserName]);

GO