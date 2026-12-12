-- Binus Marketplace database: DDL + seed data (SQL Server)
-- Semua akun seed memakai password: password123
IF DB_ID('BinusMarketplace') IS NULL CREATE DATABASE BinusMarketplace;
GO
USE BinusMarketplace;
GO

-- ===== DDL =====
CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(200) NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [BirthDate] date NOT NULL,
    [Gender] nvarchar(10) NOT NULL,
    [Phone] nvarchar(20) NOT NULL,
    [Address] nvarchar(255) NOT NULL,
    [Photo] nvarchar(max) NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [LastActiveAt] datetimeoffset NULL,
    [FailedLoginCount] int NOT NULL,
    [LockoutUntil] datetimeoffset NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Products] (
    [Id] int NOT NULL IDENTITY,
    [SellerId] int NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [Description] nvarchar(2000) NOT NULL,
    [IsSold] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Users_SellerId] FOREIGN KEY ([SellerId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Comments] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [UserId] int NOT NULL,
    [Text] nvarchar(500) NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    CONSTRAINT [PK_Comments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Comments_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Comments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Notifications] (
    [Id] int NOT NULL IDENTITY,
    [RecipientId] int NOT NULL,
    [SenderId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Message] nvarchar(500) NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notifications_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Notifications_Users_RecipientId] FOREIGN KEY ([RecipientId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Notifications_Users_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [ProductImages] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [Data] nvarchar(max) NOT NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_ProductImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductImages_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE INDEX [IX_Comments_ProductId] ON [Comments] ([ProductId]);
GO


CREATE INDEX [IX_Comments_UserId] ON [Comments] ([UserId]);
GO


CREATE INDEX [IX_Notifications_ProductId] ON [Notifications] ([ProductId]);
GO


CREATE INDEX [IX_Notifications_RecipientId] ON [Notifications] ([RecipientId]);
GO


CREATE INDEX [IX_Notifications_SenderId] ON [Notifications] ([SenderId]);
GO


CREATE INDEX [IX_ProductImages_ProductId] ON [ProductImages] ([ProductId]);
GO


CREATE INDEX [IX_Products_SellerId] ON [Products] ([SellerId]);
GO


CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
GO

-- ===== DML / Seeding =====
SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([Id],[Username],[PasswordHash],[FirstName],[LastName],[BirthDate],[Gender],[Phone],[Address],[Photo],[CreatedAt],[LastActiveAt],[FailedLoginCount],[LockoutUntil]) VALUES (1,N'steven_alokie25',N'AQAAAAIAAYagAAAAEDCqC6bGpbs5IGdWo1v9gJNNAtR73Ol3oBKGuz1bhQVkhZcAOxe0R+179/hOzKh8gQ==',N'Steven',N'Alokie','2003-05-14',N'Male',N'081234567890',N'Jl. Daan Mogot Blok G No. 77',NULL,DATEADD(DAY,-30,SYSDATETIMEOFFSET()),DATEADD(MINUTE,-120,SYSDATETIMEOFFSET()),0,NULL);
INSERT INTO [Users] ([Id],[Username],[PasswordHash],[FirstName],[LastName],[BirthDate],[Gender],[Phone],[Address],[Photo],[CreatedAt],[LastActiveAt],[FailedLoginCount],[LockoutUntil]) VALUES (2,N'johndoe',N'AQAAAAIAAYagAAAAEDCqC6bGpbs5IGdWo1v9gJNNAtR73Ol3oBKGuz1bhQVkhZcAOxe0R+179/hOzKh8gQ==',N'John',N'Doe','2002-08-21',N'Male',N'081298765432',N'Jl. Kebon Jeruk Raya No. 27',NULL,DATEADD(DAY,-30,SYSDATETIMEOFFSET()),DATEADD(MINUTE,-120,SYSDATETIMEOFFSET()),0,NULL);
INSERT INTO [Users] ([Id],[Username],[PasswordHash],[FirstName],[LastName],[BirthDate],[Gender],[Phone],[Address],[Photo],[CreatedAt],[LastActiveAt],[FailedLoginCount],[LockoutUntil]) VALUES (3,N'alexb',N'AQAAAAIAAYagAAAAEDCqC6bGpbs5IGdWo1v9gJNNAtR73Ol3oBKGuz1bhQVkhZcAOxe0R+179/hOzKh8gQ==',N'Alex',N'B','2004-01-09',N'Male',N'081311122233',N'Jl. Syahdan No. 9',NULL,DATEADD(DAY,-30,SYSDATETIMEOFFSET()),DATEADD(MINUTE,-30,SYSDATETIMEOFFSET()),0,NULL);
INSERT INTO [Users] ([Id],[Username],[PasswordHash],[FirstName],[LastName],[BirthDate],[Gender],[Phone],[Address],[Photo],[CreatedAt],[LastActiveAt],[FailedLoginCount],[LockoutUntil]) VALUES (4,N'janes',N'AQAAAAIAAYagAAAAEDCqC6bGpbs5IGdWo1v9gJNNAtR73Ol3oBKGuz1bhQVkhZcAOxe0R+179/hOzKh8gQ==',N'Jane',N'S','2003-11-30',N'Female',N'081344455566',N'Jl. Kemanggisan Ilir No. 3',NULL,DATEADD(DAY,-30,SYSDATETIMEOFFSET()),DATEADD(MINUTE,-300,SYSDATETIMEOFFSET()),0,NULL);
SET IDENTITY_INSERT [Users] OFF;
GO

SET IDENTITY_INSERT [Products] ON;
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (1,1,N'Raket Padel Hirostar Alien Pro',2500000,N'Raket padel Hirostar Alien Pro (Tolito Aguirre Signature) dirancang khusus untuk pemain agresif yang ingin mendominasi area net. Profil raket ini menawarkan keseimbangan yang solid, memberikan transisi sempurna bagi pemain yang ingin beralih dari raket hybrid yang lebih ringan ke opsi high-power tanpa mengorbankan stabilitas pukulan.

Spesifikasi & Kondisi Barang:
- Tipe Permainan: Power & Attack (Cocok untuk volleyball agresif dan smash keras).
- Fitur Khusus: Dilengkapi teknologi Anti-Vibration Core untuk meredam getaran maksimal.
- Kondisi: Bekas pakai (pre-loved), material face dan frame masih sangat solid.
- Kelengkapan: Dilengkapi grip hitam bawaan yang masih tebal dan nyaman.',0,DATEADD(HOUR,-1,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (2,1,N'Raket Padel Metalbone CTRL 3.4 2025',3500000,N'Raket padel Metalbone CTRL 3.4 edisi 2025, kondisi 95% mulus, jarang dipakai.',0,DATEADD(HOUR,-2,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (3,2,N'Crocs Classic Clog',300000,N'Set sail with this stunning One Piece "Thousand Sunny" edition of the Crocs Classic Clog, a must-have piece for true fans and collectors. This pair is in absolutely pristine condition and has never been worn. It was purchased strictly as a collector''s item and kept purely for display purposes on a shelf.',0,DATEADD(HOUR,-3,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (4,2,N'iPhone 15 1TB',18000000,N'iPhone 15 1TB, garansi resmi iBox, fullset, battery health 98%.',0,DATEADD(HOUR,-4,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (5,2,N'Yamaha R6 2012',100000000,N'Yamaha R6 tahun 2012, surat lengkap, pajak hidup, mesin sehat.',0,DATEADD(HOUR,-5,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (6,3,N'Sepatu tennis Lotto',1500000,N'Sepatu tennis Lotto ukuran 42, baru dipakai 3 kali.',0,DATEADD(HOUR,-6,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (7,3,N'MacBook Air M2',14000000,N'MacBook Air M2 8/256, warna midnight, cycle count 50.',0,DATEADD(HOUR,-7,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (8,4,N'Sony WH-1000XM5',4500000,N'Headphone Sony WH-1000XM5, noise cancelling, lengkap dengan case.',0,DATEADD(HOUR,-8,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (9,4,N'Kamera Fujifilm X-T30',11000000,N'Fujifilm X-T30 body + lensa kit 15-45mm, shutter count rendah.',0,DATEADD(HOUR,-9,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (10,3,N'Buku Kalkulus Purcell',150000,N'Buku Kalkulus Purcell edisi 9 jilid 1, ada sedikit coretan pensil.',0,DATEADD(HOUR,-10,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (11,4,N'Nintendo Switch OLED',4200000,N'Nintendo Switch OLED white, bonus 2 game fisik.',0,DATEADD(HOUR,-11,SYSDATETIMEOFFSET()));
INSERT INTO [Products] ([Id],[SellerId],[Name],[Price],[Description],[IsSold],[CreatedAt]) VALUES (12,2,N'Keyboard Mechanical Keychron K2',1300000,N'Keychron K2 V2 brown switch, RGB, bluetooth & kabel.',0,DATEADD(HOUR,-12,SYSDATETIMEOFFSET()));
SET IDENTITY_INSERT [Products] OFF;
GO

INSERT INTO [ProductImages] ([ProductId],[Data],[SortOrder]) VALUES
(1,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZTNkN2YzJy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn4+TPC90ZXh0Pjwvc3ZnPg==',0),
(1,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjY2ZjM2U2Jy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn4+TPC90ZXh0Pjwvc3ZnPg==',1),
(2,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZDdlN2YzJy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn4+TPC90ZXh0Pjwvc3ZnPg==',0),
(3,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZjNlMWQ3Jy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn5GhPC90ZXh0Pjwvc3ZnPg==',0),
(3,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjY2ZjM2U2Jy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn5GhPC90ZXh0Pjwvc3ZnPg==',1),
(4,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZGZlM2U4Jy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn5OxPC90ZXh0Pjwvc3ZnPg==',0),
(5,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZjNkN2Q3Jy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn4+N77iPPC90ZXh0Pjwvc3ZnPg==',0),
(6,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZDdmM2UxJy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn5GfPC90ZXh0Pjwvc3ZnPg==',0),
(7,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZThlOGU4Jy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn5K7PC90ZXh0Pjwvc3ZnPg==',0),
(8,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZTFkN2YzJy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn46nPC90ZXh0Pjwvc3ZnPg==',0),
(9,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZjNlZmQ3Jy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn5O3PC90ZXh0Pjwvc3ZnPg==',0),
(10,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZDdlMWYzJy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn5OYPC90ZXh0Pjwvc3ZnPg==',0),
(11,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZjNkN2VhJy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7wn46uPC90ZXh0Pjwvc3ZnPg==',0),
(12,'data:image/svg+xml;base64,PHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHdpZHRoPSc0MDAnIGhlaWdodD0nMzAwJz48cmVjdCB3aWR0aD0nMTAwJScgaGVpZ2h0PScxMDAlJyBmaWxsPScjZTNmM2Q3Jy8+PHRleHQgeD0nNTAlJyB5PSc1NSUnIGZvbnQtc2l6ZT0nMTQwJyB0ZXh0LWFuY2hvcj0nbWlkZGxlJyBkb21pbmFudC1iYXNlbGluZT0nbWlkZGxlJz7ijKjvuI88L3RleHQ+PC9zdmc+',0);
GO

INSERT INTO [Comments] ([ProductId],[UserId],[Text],[CreatedAt]) VALUES
(3,1,N'Is this still available?',DATEADD(HOUR,-3,SYSDATETIMEOFFSET())),
(3,2,N'Yes, it is. Let me know if you want to COD at campus.',DATEADD(HOUR,-2,SYSDATETIMEOFFSET())),
(1,4,N'Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!',DATEADD(HOUR,-1,SYSDATETIMEOFFSET())),
(1,3,N'Apakah harganya bisa di nego menjadi 2.200.000 ?',DATEADD(MINUTE,-2,SYSDATETIMEOFFSET()));
GO

INSERT INTO [Notifications] ([RecipientId],[SenderId],[ProductId],[Message],[CreatedAt]) VALUES
(2,1,3,N'Is this still available?',DATEADD(HOUR,-3,SYSDATETIMEOFFSET())),
(1,4,1,N'Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!',DATEADD(HOUR,-1,SYSDATETIMEOFFSET())),
(1,3,1,N'Apakah harganya bisa di nego menjadi 2.200.000 ?',DATEADD(MINUTE,-2,SYSDATETIMEOFFSET()));
GO
