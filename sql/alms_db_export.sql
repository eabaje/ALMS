-- --------------------------------------------------------
-- Host:                         127.0.0.1
-- Server version:               PostgreSQL 17.5 on x86_64-windows, compiled by msvc-19.44.35209, 64-bit
-- Server OS:                    
-- HeidiSQL Version:             12.14.0.7170
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES  */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

-- Dumping structure for table public.__EFMigrationsHistory
DROP TABLE IF EXISTS "__EFMigrationsHistory";
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
	"MigrationId" VARCHAR(150) NOT NULL,
	"ProductVersion" VARCHAR(32) NOT NULL,
	PRIMARY KEY ("MigrationId")
);

-- Dumping data for table public.__EFMigrationsHistory: -1 rows
/*!40000 ALTER TABLE "__EFMigrationsHistory" DISABLE KEYS */;
/*!40000 ALTER TABLE "__EFMigrationsHistory" ENABLE KEYS */;

-- Dumping structure for table public.Approvals
DROP TABLE IF EXISTS "Approvals";
CREATE TABLE IF NOT EXISTS "Approvals" (
	"ApprovalId" INTEGER NOT NULL,
	"ProjectId" TEXT NULL DEFAULT NULL,
	"JobStatus" INTEGER NOT NULL,
	"AssignedTo" TEXT NULL DEFAULT NULL,
	"Analysis" TEXT NULL DEFAULT NULL,
	"AnalysisMethod" TEXT NULL DEFAULT NULL,
	"ApprovalStatus" INTEGER NOT NULL,
	"ApprovalDate" TIMESTAMPTZ NOT NULL,
	"ApprovedBy" TEXT NULL DEFAULT NULL,
	"PercentageComplete" TEXT NULL DEFAULT NULL,
	"DaysLeft" TEXT NULL DEFAULT NULL,
	"Comment" TEXT NULL DEFAULT NULL,
	"CoCId" INTEGER NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("ApprovalId"),
	CONSTRAINT "FK_Approvals_CoCs_CoCId" FOREIGN KEY ("CoCId") REFERENCES "CoCs" ("CoCId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_Approvals_CoCId" ON "" ("CoCId");;

-- Dumping data for table public.Approvals: -1 rows
/*!40000 ALTER TABLE "Approvals" DISABLE KEYS */;
INSERT INTO "Approvals" ("ApprovalId", "ProjectId", "JobStatus", "AssignedTo", "Analysis", "AnalysisMethod", "ApprovalStatus", "ApprovalDate", "ApprovedBy", "PercentageComplete", "DaysLeft", "Comment", "CoCId", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'ORION-48571-11022020', 1, '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 2, '2020-02-28 00:00:00-04', '803a0e0a-1911-4191-8d57-507cc862e3d4', '39', '32', 'Samples processed for testing', NULL, 'admin', '2020-02-28 15:38:39.523-04', NULL, NULL),
	(2, 'ORION-48571-11022020', 2, '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 2, '2020-02-28 00:00:00-04', '803a0e0a-1911-4191-8d57-507cc862e3d4', '59', '25', 'Lab samples processed and sent for analysis.', NULL, 'admin', '2020-04-13 18:01:13.687-03', NULL, NULL),
	(3, 'ORION-48571-11022020', 3, '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 2, '2020-02-28 00:00:00-04', '803a0e0a-1911-4191-8d57-507cc862e3d4', '72', '15', 'Lab Analysis done, compilation of results in progress.', NULL, 'admin', '2020-04-13 18:41:32.917-03', NULL, NULL),
	(4, 'ORION-48571-11022020', 4, '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 2, '2020-02-28 00:00:00-04', '803a0e0a-1911-4191-8d57-507cc862e3d4', '82', '10', 'Quality control process undergoing.', NULL, 'admin', '2020-04-13 18:43:13.427-03', NULL, NULL),
	(5, 'ORION-48571-11022020', 5, '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 2, '2020-02-28 00:00:00-04', '803a0e0a-1911-4191-8d57-507cc862e3d4', '100', '1', 'Final analysis and report generated and done successfully.', NULL, 'admin', '2020-04-13 18:49:36.407-03', NULL, NULL),
	(6, 'ORION-6104-07022020', 1, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-04-13 00:00:00-03', '803a0e0a-1911-4191-8d57-507cc862e3d4', '39', '45', 'Evaluating all samples in the custody intake and inventory form and get feedback from client.', NULL, 'admin', '2020-04-13 22:32:03.72-03', NULL, NULL),
	(7, 'ORION-6104-07022020', 2, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-04-13 00:00:00-03', '803a0e0a-1911-4191-8d57-507cc862e3d4', '59', '30', 'Samples lab Analysis started and evaluating', NULL, 'admin', '2020-04-13 22:49:33.927-03', NULL, NULL),
	(8, 'ORION-6104-07022020', 3, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-04-13 00:00:00-03', '803a0e0a-1911-4191-8d57-507cc862e3d4', '72', '20', 'Samples lab Analysis finished.', NULL, 'admin', '2020-04-13 22:50:47.787-03', NULL, NULL),
	(9, 'ORION-6104-07022020', 4, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-04-13 00:00:00-03', '803a0e0a-1911-4191-8d57-507cc862e3d4', '82', '10', 'Quality control carried out to ensure data consistency', NULL, 'admin', '2020-04-13 23:01:08.527-03', NULL, NULL),
	(10, 'ORION-6104-07022020', 5, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 4, '2020-04-13 00:00:00-03', '803a0e0a-1911-4191-8d57-507cc862e3d4', '100', '0', 'Final Results posted and documented.', NULL, 'admin', '2020-04-13 23:02:12-03', 'admin', '2020-04-23 20:00:14.68-03'),
	(11, 'ORION-8620-11022020', 1, '803a0e0a-1911-4191-8d57-507cc862e3d4', 'NA', 'NA', 2, '2020-04-02 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '39', '61', 'Begun standardization process of the measurement to begin the sample preparation.', NULL, 'admin', '2020-04-26 18:36:06-03', 'admin', '2020-04-26 19:14:58.873-03'),
	(12, 'ORION-8620-11022020', 2, '803a0e0a-1911-4191-8d57-507cc862e3d4', 'NA', 'NA', 2, '2020-04-02 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '59', '45', 'All samples have been treated and are currently undergoing analysis.', NULL, 'admin', '2020-04-26 21:18:14.057-03', NULL, NULL),
	(13, 'ORION-8620-11022020', 3, '803a0e0a-1911-4191-8d57-507cc862e3d4', 'NA', 'NA', 2, '2020-04-02 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '72', '35', 'All samples have been analysed and correlation is currently ongoing.', NULL, 'admin', '2020-04-26 23:04:10-03', 'admin', '2020-04-26 23:10:38.147-03'),
	(14, 'ORION-8620-11022020', 4, '803a0e0a-1911-4191-8d57-507cc862e3d4', 'NA', 'NA', 2, '2020-04-02 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '82', '15', 'Quality control carried out and done.', NULL, 'labadmin@orion-esl.com', '2020-04-28 20:40:33-03', 'admin', '2020-05-18 23:44:45.41-03'),
	(15, 'COC-70691-01062020', 0, '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 2, '2020-09-02 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '0', '100', 'Samples taken into lab for processing.', NULL, 'admin', '2020-09-17 12:43:55.313-03', NULL, NULL),
	(16, 'COC-70691-01062020', 1, '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 2, '2020-09-02 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '39', '100', 'Samples taken into lab for processing and analysis begins.', NULL, 'admin', '2020-09-19 17:22:24.19-03', NULL, NULL),
	(17, 'COC-70691-01062020', 2, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-09-02 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '59', '41', 'Lab Analysis done and determination on the results is being done.', NULL, 'dotun.adelaja@orion-esl.com', '2020-11-19 12:27:38-04', 'dotun.adelaja@orion-esl.com', '2020-11-19 12:37:19.7-04'),
	(18, 'COC-70691-01062020', 3, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-09-02 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '72', '30', 'Lab Analysis done and determination on the results completed.', NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 12:46:07.597-04', NULL, NULL),
	(19, 'COC-70691-01062020', 3, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-02-09 00:00:00-04', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '72', '30', 'Lab Analysis done and determination on the results completed.', NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 19:01:21.23-04', NULL, NULL),
	(20, 'COC-70691-01062020', 3, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NAA', 2, '2020-02-09 00:00:00-04', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '72', '30', 'Lab Analysis done and determination on the results completed.', NULL, 'admin', '2020-11-24 14:15:46.47-04', NULL, NULL),
	(21, 'COC-70691-01062020', 3, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NAA', 2, '2020-02-09 00:00:00-04', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '72', '30', 'Lab Analysis done and determination on the results completed.', NULL, 'admin', '2020-11-24 14:35:40.003-04', NULL, NULL),
	(22, 'COC-74630-20112020', 1, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-11-24 00:00:00-04', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '39', '50', 'Lab samples analysis started.', NULL, 'admin', '2020-11-24 14:43:29.26-04', NULL, NULL),
	(23, 'COC-74630-20112020', 2, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-11-24 00:00:00-04', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '59', '30', 'Lab samples test done and analyzed. Results are being prepared for review.', NULL, 'admin', '2020-11-26 10:46:15.55-04', NULL, NULL);
/*!40000 ALTER TABLE "Approvals" ENABLE KEYS */;

-- Dumping structure for table public.AspNetRoleClaims
DROP TABLE IF EXISTS "AspNetRoleClaims";
CREATE TABLE IF NOT EXISTS "AspNetRoleClaims" (
	"Id" INTEGER NOT NULL,
	"RoleId" TEXT NOT NULL,
	"ClaimType" TEXT NULL DEFAULT NULL,
	"ClaimValue" TEXT NULL DEFAULT NULL,
	PRIMARY KEY ("Id"),
	CONSTRAINT "FK_AspNetRoleClaims_AspNetRoles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_AspNetRoleClaims_RoleId" ON "" ("RoleId");;

-- Dumping data for table public.AspNetRoleClaims: -1 rows
/*!40000 ALTER TABLE "AspNetRoleClaims" DISABLE KEYS */;
/*!40000 ALTER TABLE "AspNetRoleClaims" ENABLE KEYS */;

-- Dumping structure for table public.AspNetRoles
DROP TABLE IF EXISTS "AspNetRoles";
CREATE TABLE IF NOT EXISTS "AspNetRoles" (
	"Id" TEXT NOT NULL,
	"Description" TEXT NULL DEFAULT NULL,
	"Name" VARCHAR(256) NULL DEFAULT NULL,
	"NormalizedName" VARCHAR(256) NULL DEFAULT NULL,
	"ConcurrencyStamp" TEXT NULL DEFAULT NULL,
	"Discriminator" TEXT NULL DEFAULT NULL,
	"Status" INTEGER NULL DEFAULT NULL,
	PRIMARY KEY ("Id"),
	UNIQUE ("NormalizedName")
);

-- Dumping data for table public.AspNetRoles: -1 rows
/*!40000 ALTER TABLE "AspNetRoles" DISABLE KEYS */;
INSERT INTO "AspNetRoles" ("Id", "Description", "Name", "NormalizedName", "ConcurrencyStamp", "Discriminator", "Status") VALUES
	('0cceb51c-2729-4b59-bcbe-afefebefdf1f', 'Lab Worker', 'LabTech', NULL, NULL, 'ApplicationRole', 1),
	('192917d5-9650-4c45-8fbc-bb0f157006c0', 'Lab Technician', 'LabTech', 'LABTECH', NULL, 'ApplicationRole', 1),
	('4287280c-9d2f-4adb-953c-7d19bf64470f', 'System Administrator', 'SysAdmin', 'SYSADMIN', NULL, 'ApplicationRole', 1),
	('5f9027c0-a201-40e4-b436-c67aa2490f11', 'Lab Administrator', 'LabAdmin', NULL, NULL, 'ApplicationRole', 1),
	('64573bae-f374-44ba-9e2c-b3def4dc520c', 'Reviewer', 'Reviewer', NULL, NULL, 'ApplicationRole', 1),
	('9de16143-7be1-4a75-b809-5e2ffb93e73e', 'Customer', 'Customer', 'CUSTOMER', NULL, 'ApplicationRole', 1),
	('bb7bd56e-2e3c-4eaa-bdca-3dee5264bc67', 'LabAdmin', 'LabAdmin', 'LABADMIN', NULL, 'ApplicationRole', 1),
	('c1f47a43-3728-4cf0-b13c-10c87192b333', 'The Super Administrator', 'SystemAdmin', NULL, NULL, 'ApplicationRole', 1),
	('db72cf8a-8b1b-4955-aefc-b4f062bdeb4b', 'Auditor', 'Report', NULL, NULL, 'ApplicationRole', 1),
	('e82c936c-7417-4381-bc92-28445d455549', 'Customer', 'Customer', '', NULL, 'ApplicationRole', 1);
/*!40000 ALTER TABLE "AspNetRoles" ENABLE KEYS */;

-- Dumping structure for table public.AspNetUserClaims
DROP TABLE IF EXISTS "AspNetUserClaims";
CREATE TABLE IF NOT EXISTS "AspNetUserClaims" (
	"Id" INTEGER NOT NULL,
	"UserId" TEXT NOT NULL,
	"ClaimType" TEXT NULL DEFAULT NULL,
	"ClaimValue" TEXT NULL DEFAULT NULL,
	PRIMARY KEY ("Id"),
	CONSTRAINT "FK_AspNetUserClaims_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_AspNetUserClaims_UserId" ON "" ("UserId");;

-- Dumping data for table public.AspNetUserClaims: -1 rows
/*!40000 ALTER TABLE "AspNetUserClaims" DISABLE KEYS */;
/*!40000 ALTER TABLE "AspNetUserClaims" ENABLE KEYS */;

-- Dumping structure for table public.AspNetUserLogins
DROP TABLE IF EXISTS "AspNetUserLogins";
CREATE TABLE IF NOT EXISTS "AspNetUserLogins" (
	"LoginProvider" TEXT NOT NULL,
	"ProviderKey" TEXT NOT NULL,
	"ProviderDisplayName" TEXT NULL DEFAULT NULL,
	"UserId" TEXT NOT NULL,
	PRIMARY KEY ("LoginProvider", "ProviderKey"),
	CONSTRAINT "FK_AspNetUserLogins_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_AspNetUserLogins_UserId" ON "" ("UserId");;

-- Dumping data for table public.AspNetUserLogins: -1 rows
/*!40000 ALTER TABLE "AspNetUserLogins" DISABLE KEYS */;
/*!40000 ALTER TABLE "AspNetUserLogins" ENABLE KEYS */;

-- Dumping structure for table public.AspNetUserRoles
DROP TABLE IF EXISTS "AspNetUserRoles";
CREATE TABLE IF NOT EXISTS "AspNetUserRoles" (
	"UserId" TEXT NOT NULL,
	"RoleId" TEXT NOT NULL,
	"Discriminator" VARCHAR(34) NOT NULL,
	"AssignedDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"ApplicationUserId" TEXT NULL DEFAULT NULL,
	PRIMARY KEY ("UserId", "RoleId"),
	CONSTRAINT "FK_AspNetUserRoles_AspNetRoles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON UPDATE NO ACTION ON DELETE CASCADE,
	CONSTRAINT "FK_AspNetUserRoles_AspNetUsers_ApplicationUserId" FOREIGN KEY ("ApplicationUserId") REFERENCES "AspNetUsers" ("Id") ON UPDATE NO ACTION ON DELETE NO ACTION,
	CONSTRAINT "FK_AspNetUserRoles_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_AspNetUserRoles_ApplicationUserId" ON "" ("ApplicationUserId");
CREATE INDEX "IX_AspNetUserRoles_RoleId" ON "" ("RoleId");;

-- Dumping data for table public.AspNetUserRoles: -1 rows
/*!40000 ALTER TABLE "AspNetUserRoles" DISABLE KEYS */;
INSERT INTO "AspNetUserRoles" ("UserId", "RoleId", "Discriminator", "AssignedDate", "ApplicationUserId") VALUES
	('0df04be7-9d2e-4d01-a908-188f5dae92c4', 'e82c936c-7417-4381-bc92-28445d455549', 'ApplicationUserRole', NULL, NULL),
	('6e6a16e7-6fc1-43d8-8e0b-b13260629d49', 'e82c936c-7417-4381-bc92-28445d455549', 'ApplicationUserRole', NULL, NULL),
	('73a719e1-eaa9-4e91-8a7c-97aedce2a328', '0cceb51c-2729-4b59-bcbe-afefebefdf1f', 'ApplicationUserRole', NULL, NULL),
	('803a0e0a-1911-4191-8d57-507cc862e3d4', '0cceb51c-2729-4b59-bcbe-afefebefdf1f', 'ApplicationUserRole', NULL, NULL),
	('9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '5f9027c0-a201-40e4-b436-c67aa2490f11', 'ApplicationUserRole', NULL, NULL),
	('a345a222-ccb3-4349-a7af-8e3b49e20695', '4287280c-9d2f-4adb-953c-7d19bf64470f', 'ApplicationUserRole', NULL, NULL),
	('a345a222-ccb3-4349-a7af-8e3b49e20695', 'c1f47a43-3728-4cf0-b13c-10c87192b333', 'ApplicationUserRole', NULL, NULL),
	('b0eb2105-8456-4ab2-8294-c9ff724239b5', 'e82c936c-7417-4381-bc92-28445d455549', 'ApplicationUserRole', NULL, NULL),
	('b7d2ae7c-f173-4702-90b3-ad5d934523f0', '0cceb51c-2729-4b59-bcbe-afefebefdf1f', 'ApplicationUserRole', NULL, NULL),
	('b7d2ae7c-f173-4702-90b3-ad5d934523f0', 'e82c936c-7417-4381-bc92-28445d455549', 'ApplicationUserRole', NULL, NULL),
	('e6e5a3c7-768b-4938-a709-3c6d51e360c3', '4287280c-9d2f-4adb-953c-7d19bf64470f', 'ApplicationUserRole', NULL, NULL),
	('e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', '0cceb51c-2729-4b59-bcbe-afefebefdf1f', 'ApplicationUserRole', NULL, NULL);
/*!40000 ALTER TABLE "AspNetUserRoles" ENABLE KEYS */;

-- Dumping structure for table public.AspNetUsers
DROP TABLE IF EXISTS "AspNetUsers";
CREATE TABLE IF NOT EXISTS "AspNetUsers" (
	"Id" TEXT NOT NULL,
	"Lastname" TEXT NULL DEFAULT NULL,
	"Othernames" TEXT NULL DEFAULT NULL,
	"IsEmployee" BOOLEAN NOT NULL,
	"RegistrationDate" TIMESTAMPTZ NOT NULL,
	"LastLoginTime" TIMESTAMPTZ NULL DEFAULT NULL,
	"LastDatePasswordWasChanged" TIMESTAMPTZ NULL DEFAULT NULL,
	"ForceChangeOfPassword" BOOLEAN NULL DEFAULT NULL,
	"Status" TEXT NULL DEFAULT NULL,
	"Role" TEXT NULL DEFAULT NULL,
	"CompanyName" TEXT NULL DEFAULT NULL,
	"ContactTitle" TEXT NULL DEFAULT NULL,
	"ContactName" TEXT NULL DEFAULT NULL,
	"ContactEmail" TEXT NULL DEFAULT NULL,
	"Fax" TEXT NULL DEFAULT NULL,
	"Phone" TEXT NULL DEFAULT NULL,
	"WebSite" TEXT NULL DEFAULT NULL,
	"Address" TEXT NULL DEFAULT NULL,
	"City" TEXT NULL DEFAULT NULL,
	"Country" TEXT NULL DEFAULT NULL,
	"PostalCode" TEXT NULL DEFAULT NULL,
	"UserName" VARCHAR(256) NULL DEFAULT NULL,
	"NormalizedUserName" VARCHAR(256) NULL DEFAULT NULL,
	"Email" VARCHAR(256) NULL DEFAULT NULL,
	"NormalizedEmail" VARCHAR(256) NULL DEFAULT NULL,
	"EmailConfirmed" BOOLEAN NULL DEFAULT NULL,
	"PasswordHash" TEXT NULL DEFAULT NULL,
	"SecurityStamp" TEXT NULL DEFAULT NULL,
	"ConcurrencyStamp" TEXT NULL DEFAULT NULL,
	"PhoneNumber" TEXT NULL DEFAULT NULL,
	"PhoneNumberConfirmed" BOOLEAN NOT NULL,
	"TwoFactorEnabled" BOOLEAN NOT NULL,
	"LockoutEnd" TIMESTAMPTZ NULL DEFAULT NULL,
	"LockoutEnabled" BOOLEAN NOT NULL,
	"AccessFailedCount" INTEGER NOT NULL,
	PRIMARY KEY ("Id"),
	UNIQUE ("NormalizedUserName")
)
CREATE INDEX "EmailIndex" ON "" ("NormalizedEmail");;

-- Dumping data for table public.AspNetUsers: 11 rows
/*!40000 ALTER TABLE "AspNetUsers" DISABLE KEYS */;
INSERT INTO "AspNetUsers" ("Id", "Lastname", "Othernames", "IsEmployee", "RegistrationDate", "LastLoginTime", "LastDatePasswordWasChanged", "ForceChangeOfPassword", "Status", "Role", "CompanyName", "ContactTitle", "ContactName", "ContactEmail", "Fax", "Phone", "WebSite", "Address", "City", "Country", "PostalCode", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnd", "LockoutEnabled", "AccessFailedCount") VALUES
	('0df04be7-9d2e-4d01-a908-188f5dae92c4', 'Ibhade', 'Odigie', 'false', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'bright.nemah@flexoilservices.com', NULL, 'ebi.abaje@gmail.com', NULL, 'false', 'AJnZrR1Szru7gB6z1enwcTdtqy0OjKhjrI7mH2AgFWT1nxw01Wk+8aKcqYb6XUEgWA==', '08782ce7-4cbd-4041-aa4b-5b4a50867182', NULL, NULL, 'false', 'false', '2026-01-26 13:26:18-04', 'true', 0),
	('6e6a16e7-6fc1-43d8-8e0b-b13260629d49', 'Abaje', 'Jovana', 'false', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'jovana.abaje@mazenoil.com', NULL, 'jovana.abaje@mazenoil.com', NULL, 'false', 'AIVCB+v3Cc5WvlZ46vI42gV5kE6mogKCnm4YYxTwR+ozMxUdASOvlSZJc+ho3MwH2w==', '1daf14b9-d477-406a-b581-1d03bfde9ea5', NULL, NULL, 'false', 'false', '2026-01-26 13:27:17-04', 'true', 0),
	('73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'Ibhade', 'Odigie', 'true', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'labtech@orion-esl.com', NULL, 'ibhadeng@yahoo.com', NULL, 'false', 'AP21hiJrDzmY+TMrHnWLGYKueSKnxIfKNofuUe9FuMC7eGJ2+/yOVlBqPTARZrGNBA==', '9f90b844-964c-4eac-b3bb-c83b2965681d', NULL, NULL, 'false', 'false', '2026-01-26 13:27:18-04', 'true', 0),
	('803a0e0a-1911-4191-8d57-507cc862e3d4', 'Zacky', 'Eze', 'true', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'labadmin@orion-esl.com', NULL, 'a2believe@yahoo.com', NULL, 'false', 'AONln5mQxm5wndEf3UJfriTweH/EIuWnh2bx7lIzM4qH8yquOTevuyN91UGx1C3Eng==', '6cc58206-1467-4f77-bce7-83293a2c401a', NULL, NULL, 'false', 'false', '2026-01-26 13:27:19-04', 'true', 0),
	('9f4bda2a-0858-4a0c-93bc-57e1e17581a1', 'Obi', 'Patrick', 'true', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'patrick.obi@orion-esl.com', NULL, 'ebi.abaje@gmail.com', NULL, 'false', 'AHSC7uTz2Bj1PPU46m0A3tVrHwzCXQgIcX2nGInNYxmtucveD1cBivlYIKWUcIFLiQ==', 'aca6e961-de6a-49de-b7ca-8cb6e727c0f8', NULL, NULL, 'false', 'false', '2026-01-26 13:27:20-04', 'true', 0),
	('a345a222-ccb3-4349-a7af-8e3b49e20695', 'ALMS', 'Admin', 'true', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'ebi.abaje@gmail.com', 'EBI.ABAJE@GMAIL.COM', 'ebi.abaje@gmail.com', 'EBI.ABAJE@GMAIL.COM', 'false', 'AAQdg6PcTf3FphPZLNafOrX7RxsdtcPQtpA6MdXxutXnviNMvwQQZnZCnWhN0n0CIQ==', '4582819f-c04c-4ca3-a42c-a878f101f260', 'bf86fad5-335a-4a47-a0fd-da45c30ea78d', NULL, 'false', 'false', '2026-01-26 13:27:24-04', 'true', 0),
	('b0eb2105-8456-4ab2-8294-c9ff724239b5', 'Benson', 'Ayo', 'false', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'ayo.benson@firstonshipping.ng', NULL, 'ayo.benson@firstonshipping.ng', NULL, 'false', 'AOhZ1GykPYN/nWCvOj5qxG5ftuhNG6CCYlfZlO8fk7vkGGIvVNGGormDvMlhi0nJ4w==', '741daaab-390c-4503-b890-38b0bbf021cf', NULL, NULL, 'false', 'false', '2026-01-26 13:27:25-04', 'true', 0),
	('b7d2ae7c-f173-4702-90b3-ad5d934523f0', 'Sanders', 'Bernie', 'false', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'bernie.sanders@gmail.com', NULL, 'bernie.sanders@gmail.com', NULL, 'false', 'AKOJwiV6b2t79pzJ37zgzZLBPbdDwoXV2ytWf5QWVUglgJEXGlkJmQJ/7hifmccHBA==', '252542cc-031e-4b51-b6a0-16e2190881c7', NULL, NULL, 'false', 'false', '2026-01-26 13:27:26-04', 'true', 0),
	('e6e5a3c7-768b-4938-a709-3c6d51e360c3', 'Administrator', NULL, 'false', '2025-12-20 14:30:35.237288-04', '2026-01-21 12:12:38.810586-04', '2026-01-21 12:12:38.810584-04', 'false', 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'admin@almsng.com', 'ADMIN@ALMSNG.COM', 'admin@alms.com', 'ADMIN@ALMS.COM', 'true', 'AQAAAAIAAYagAAAAEN3fDCbebB6wDEXpkQlQpggyHYikSwt4z3ifhXRKpN/Sk1R345pWGRjfDxLQei4/Dw==', 'W4YX3JSFKFLDPYFGL527YHMSI76L53DJ', '41830d3e-bced-49d6-9260-45d1a32e61a1', NULL, 'false', 'false', '2026-01-26 13:25:51-04', 'true', 0),
	('e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'Adelaja', 'Dotun', 'true', '2026-01-21 20:42:00.000676-04', NULL, NULL, NULL, 'Active', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'dotun.adelaja@flmsglobal.com', NULL, 'ebi.abaje@gmail.com', NULL, 'false', 'AFetMGtyzGPd0g8nb25NdVhjJC4Re2AMwpDSdFLEEwKqH/6d2BTLpAdOUXhjQJ91JQ==', '4750a57f-c52e-4ea1-8c65-d4e227a47af0', NULL, NULL, 'false', 'false', '2026-01-26 13:27:27-04', 'true', 0);
/*!40000 ALTER TABLE "AspNetUsers" ENABLE KEYS */;

-- Dumping structure for table public.AspNetUserTokens
DROP TABLE IF EXISTS "AspNetUserTokens";
CREATE TABLE IF NOT EXISTS "AspNetUserTokens" (
	"UserId" TEXT NOT NULL,
	"LoginProvider" TEXT NOT NULL,
	"Name" TEXT NOT NULL,
	"Value" TEXT NULL DEFAULT NULL,
	PRIMARY KEY ("UserId", "LoginProvider", "Name"),
	CONSTRAINT "FK_AspNetUserTokens_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON UPDATE NO ACTION ON DELETE CASCADE
);

-- Dumping data for table public.AspNetUserTokens: -1 rows
/*!40000 ALTER TABLE "AspNetUserTokens" DISABLE KEYS */;
/*!40000 ALTER TABLE "AspNetUserTokens" ENABLE KEYS */;

-- Dumping structure for table public.AssetGroups
DROP TABLE IF EXISTS "AssetGroups";
CREATE TABLE IF NOT EXISTS "AssetGroups" (
	"AssetGroupId" INTEGER NOT NULL,
	"Category" TEXT NULL DEFAULT NULL,
	"Description" TEXT NULL DEFAULT NULL,
	"UnitMeasure" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("AssetGroupId")
);

-- Dumping data for table public.AssetGroups: -1 rows
/*!40000 ALTER TABLE "AssetGroups" DISABLE KEYS */;
INSERT INTO "AssetGroups" ("AssetGroupId", "Category", "Description", "UnitMeasure", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'Reagents', 'Used for the lab experiments that involves methods like titration', '4', NULL, NULL, 'admin', '2020-03-11 10:35:50.047-03'),
	(2, 'Glassware', 'Used for lab operations', '1', 'admin', '2020-01-28 13:22:07.043-04', NULL, NULL),
	(3, 'Equipment', 'Equipment used for Lab operations', '6', NULL, NULL, 'admin', '2020-03-11 10:31:36.537-03'),
	(4, 'Accessories', 'Lab Accessories', '6', 'admin', '2020-01-29 10:17:37.023-04', NULL, NULL),
	(5, 'Technical Support', 'Technical Support Services', NULL, 'admin', '2020-05-02 13:55:50.517-03', NULL, NULL),
	(6, 'Safety Kits', 'Safety Kits', '0', 'admin', '2020-05-27 00:01:22.897-03', NULL, NULL),
	(7, 'I.T Equipment', 'I.T Equipment', '0', 'admin', '2020-09-22 15:29:42.507-03', NULL, NULL),
	(8, 'Consumables', 'This would include writing and printing materials', '0', 'admin', '2020-11-10 18:33:12.237-04', NULL, NULL);
/*!40000 ALTER TABLE "AssetGroups" ENABLE KEYS */;

-- Dumping structure for table public.Assets
DROP TABLE IF EXISTS "Assets";
CREATE TABLE IF NOT EXISTS "Assets" (
	"AssetId" INTEGER NOT NULL,
	"SerialNo" TEXT NULL DEFAULT NULL,
	"BatchNo" TEXT NULL DEFAULT NULL,
	"AssetGroupId" INTEGER NOT NULL,
	"AssetName" TEXT NULL DEFAULT NULL,
	"AssetSubGroupId" INTEGER NOT NULL,
	"AssetDescription" TEXT NULL DEFAULT NULL,
	"Location" TEXT NULL DEFAULT NULL,
	"Manufacturer" TEXT NULL DEFAULT NULL,
	"UnitCost" NUMERIC NOT NULL,
	"Unit" TEXT NULL DEFAULT NULL,
	"UnitType" TEXT NULL DEFAULT NULL,
	"Qty" INTEGER NOT NULL,
	"SupplyDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"ExpiryDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"Status" TEXT NULL DEFAULT NULL,
	"Maintenance" TEXT NULL DEFAULT NULL,
	"Department" TEXT NULL DEFAULT NULL,
	"Warranty" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("AssetId"),
	CONSTRAINT "FK_Assets_AssetGroups_AssetGroupId" FOREIGN KEY ("AssetGroupId") REFERENCES "AssetGroups" ("AssetGroupId") ON UPDATE NO ACTION ON DELETE CASCADE,
	CONSTRAINT "FK_Assets_AssetSubGroups_AssetSubGroupId" FOREIGN KEY ("AssetSubGroupId") REFERENCES "AssetSubGroups" ("AssetSubGroupId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_Assets_AssetGroupId" ON "" ("AssetGroupId");
CREATE INDEX "IX_Assets_AssetSubGroupId" ON "" ("AssetSubGroupId");;

-- Dumping data for table public.Assets: -1 rows
/*!40000 ALTER TABLE "Assets" DISABLE KEYS */;
INSERT INTO "Assets" ("AssetId", "SerialNo", "BatchNo", "AssetGroupId", "AssetName", "AssetSubGroupId", "AssetDescription", "Location", "Manufacturer", "UnitCost", "Unit", "UnitType", "Qty", "SupplyDate", "ExpiryDate", "Status", "Maintenance", "Department", "Warranty", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, NULL, NULL, 1, 'Dichloromethane', 1, 'HPLC Grade for GC-FID', NULL, NULL, 0.00, NULL, NULL, 2, '2016-03-03 00:00:00-04', '2021-03-03 00:00:00-04', 'Active', NULL, NULL, NULL, 'admin', '2020-01-30 13:23:09.133-04', NULL, NULL),
	(2, 'Y!9086RNCV', NULL, 1, 'Sodium Sulphate', 1, 'Analar for GC-FID', 'GC', NULL, 0.00, NULL, NULL, 500, NULL, NULL, '2', NULL, 'GC', NULL, 'admin', '2020-01-30 16:02:13.23-04', NULL, NULL),
	(3, NULL, NULL, 1, 'Hexane', 1, 'Pesticide residue or HPLC grade', 'GC-FID', 'NA', 2.50, NULL, NULL, 2, NULL, NULL, '1', NULL, 'Lab', NULL, 'admin', '2020-02-16 16:54:17.763-04', NULL, NULL),
	(4, NULL, NULL, 1, 'Silica Gel', 1, '60-200 mesh', 'GC-FID', 'Oxford', 1.00, NULL, NULL, 2, NULL, NULL, '2', NULL, NULL, NULL, 'admin', '2020-02-16 17:03:13.353-04', NULL, NULL),
	(5, NULL, NULL, 1, 'Silica Gel', 1, '60-200 mesh', 'GC-FID', 'J.T. Baker', 1.00, NULL, NULL, 12, NULL, NULL, '2', NULL, NULL, NULL, 'admin', '2020-02-16 17:07:12.347-04', NULL, NULL),
	(6, 'NA', 'NA', 2, 'Volumetric Flasks 5ml', 3, '5ml', 'ICP-OES', 'Pyrex', 1.00, NULL, NULL, 10, NULL, NULL, '1', NULL, NULL, NULL, 'admin', '2020-02-16 17:12:57.027-04', NULL, NULL),
	(7, NULL, NULL, 2, 'Wash Bottle Small', 4, 'Small', 'ICP-OES', 'NA', 1.00, NULL, NULL, 2, NULL, NULL, '1', NULL, NULL, NULL, 'admin', '2020-02-16 17:14:37.087-04', NULL, NULL),
	(8, NULL, NULL, 2, 'Wash Bottle Smal', 4, '', NULL, NULL, 0.00, NULL, NULL, 1, NULL, NULL, NULL, NULL, NULL, NULL, 'admin', '2020-03-17 22:09:16.917-03', NULL, NULL);
/*!40000 ALTER TABLE "Assets" ENABLE KEYS */;

-- Dumping structure for table public.AssetSubGroups
DROP TABLE IF EXISTS "AssetSubGroups";
CREATE TABLE IF NOT EXISTS "AssetSubGroups" (
	"AssetSubGroupId" INTEGER NOT NULL,
	"AssetGroupId" INTEGER NOT NULL,
	"SubCategory" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("AssetSubGroupId"),
	CONSTRAINT "FK_AssetSubGroups_AssetGroups_AssetGroupId" FOREIGN KEY ("AssetGroupId") REFERENCES "AssetGroups" ("AssetGroupId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_AssetSubGroups_AssetGroupId" ON "" ("AssetGroupId");;

-- Dumping data for table public.AssetSubGroups: -1 rows
/*!40000 ALTER TABLE "AssetSubGroups" DISABLE KEYS */;
INSERT INTO "AssetSubGroups" ("AssetSubGroupId", "AssetGroupId", "SubCategory", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 1, 'chemical', 'admin', '2020-01-30 10:47:11.01-04', NULL, NULL),
	(2, 1, 'Reagent', 'admin', '2020-01-30 10:48:11.607-04', NULL, NULL),
	(3, 2, 'Glassware', 'admin', '2020-01-30 10:48:47.2-04', NULL, NULL),
	(4, 2, 'Plasticware', 'admin', '2020-01-30 10:49:09.577-04', NULL, NULL),
	(5, 3, 'Spectrometer', 'admin', '2020-01-30 10:49:53.88-04', NULL, NULL),
	(6, 3, 'Chromatograph', 'admin', '2020-01-30 10:50:13.963-04', NULL, NULL),
	(7, 3, 'Analytical', 'admin', '2020-01-30 10:50:41.547-04', NULL, NULL),
	(8, 3, 'DI-Water', 'admin', '2020-01-30 10:51:17.777-04', NULL, NULL),
	(9, 4, 'Accessory', 'admin', '2020-01-30 10:51:48.713-04', NULL, NULL),
	(10, 4, 'PPE', 'admin', '2020-01-30 10:52:10.527-04', NULL, NULL),
	(11, 3, 'DI-Water', 'admin', '2020-02-16 16:31:54.407-04', NULL, NULL),
	(12, 2, 'Glassware', 'admin', '2020-02-16 16:33:50.043-04', NULL, NULL),
	(13, 2, 'Plasticware', 'admin', '2020-02-16 16:34:06.503-04', NULL, NULL),
	(14, 1, 'Chemical', 'admin', '2020-02-16 16:34:40.443-04', NULL, NULL),
	(15, 5, 'Technical Support', 'admin', '2020-05-02 13:56:29.947-03', NULL, NULL),
	(16, 6, 'Head Gears', 'admin', '2020-07-25 15:56:07.347-03', NULL, NULL),
	(17, 7, 'HP Laptop', 'admin', '2020-11-11 12:01:12.293-04', NULL, NULL),
	(18, 1, 'All included', 'admin', '2020-11-13 14:54:08.53-04', NULL, NULL);
/*!40000 ALTER TABLE "AssetSubGroups" ENABLE KEYS */;

-- Dumping structure for table public.AuditLogs
DROP TABLE IF EXISTS "AuditLogs";
CREATE TABLE IF NOT EXISTS "AuditLogs" (
	"ID" BIGINT NOT NULL,
	"AuditLogID" UUID NOT NULL,
	"IPAddress" TEXT NULL DEFAULT NULL,
	"UserName" TEXT NULL DEFAULT NULL,
	"EventDate" TIMESTAMPTZ NOT NULL,
	"EventType" TEXT NULL DEFAULT NULL,
	"DataType" TEXT NULL DEFAULT NULL,
	"TableName" TEXT NULL DEFAULT NULL,
	"RecordID" TEXT NULL DEFAULT NULL,
	"ColumnName" TEXT NULL DEFAULT NULL,
	"OriginalValue" TEXT NULL DEFAULT NULL,
	"NewValue" TEXT NULL DEFAULT NULL,
	PRIMARY KEY ("ID")
);

-- Dumping data for table public.AuditLogs: -1 rows
/*!40000 ALTER TABLE "AuditLogs" DISABLE KEYS */;
/*!40000 ALTER TABLE "AuditLogs" ENABLE KEYS */;

-- Dumping structure for table public.ChdGlobals
DROP TABLE IF EXISTS "ChdGlobals";
CREATE TABLE IF NOT EXISTS "ChdGlobals" (
	"ChdGlobalId" INTEGER NOT NULL,
	"GlobalId" INTEGER NULL DEFAULT NULL,
	"Label" TEXT NULL DEFAULT NULL,
	"Value" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("ChdGlobalId"),
	CONSTRAINT "FK_ChdGlobals_Globals_GlobalId" FOREIGN KEY ("GlobalId") REFERENCES "Globals" ("GlobalId") ON UPDATE NO ACTION ON DELETE NO ACTION
)
CREATE INDEX "IX_ChdGlobals_GlobalId" ON "" ("GlobalId");;

-- Dumping data for table public.ChdGlobals: -1 rows
/*!40000 ALTER TABLE "ChdGlobals" DISABLE KEYS */;
/*!40000 ALTER TABLE "ChdGlobals" ENABLE KEYS */;

-- Dumping structure for table public.CoCParameterConstants
DROP TABLE IF EXISTS "CoCParameterConstants";
CREATE TABLE IF NOT EXISTS "CoCParameterConstants" (
	"CoCParamId" INTEGER NOT NULL,
	"ParamName" TEXT NULL DEFAULT NULL,
	"ParamConstant" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("CoCParamId")
);

-- Dumping data for table public.CoCParameterConstants: -1 rows
/*!40000 ALTER TABLE "CoCParameterConstants" DISABLE KEYS */;
INSERT INTO "CoCParameterConstants" ("CoCParamId", "ParamName", "ParamConstant", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'pH', 'pH', 'admin', '2020-02-04 15:01:32.593-04', NULL, NULL),
	(2, 'Total Kjeldahl Nitrogen', 'TKN', 'admin', '2020-02-04 15:01:32.593-04', 'admin', '2020-02-04 22:43:45.017-04'),
	(3, 'Acidity', 'Aci', 'admin', '2020-02-04 15:57:58.857-04', NULL, NULL),
	(4, 'Total Suspended Solids', 'TSS', 'admin', '2020-02-04 15:58:30.04-04', NULL, NULL),
	(5, 'Total Dissolved Solids', 'TDS', 'admin', '2020-02-04 15:59:04.017-04', NULL, NULL),
	(6, 'Total Solids', 'TS', 'admin', '2020-02-04 15:59:25.947-04', NULL, NULL),
	(7, 'Electrical Conductivity', 'EC', 'admin', '2020-02-04 15:59:45.577-04', NULL, NULL),
	(8, 'Salinity', 'Sal', 'admin', '2020-02-04 16:00:25.27-04', NULL, NULL),
	(9, 'Turbidity', 'Turb', 'admin', '2020-02-04 16:00:53.78-04', NULL, NULL),
	(10, 'Total Hydrocarbon Content', 'THC', 'admin', '2020-02-04 16:01:17.543-04', NULL, NULL),
	(11, 'Total Organic Carbon', 'TOC', 'admin', '2020-02-04 16:05:32.1-04', NULL, NULL);
/*!40000 ALTER TABLE "CoCParameterConstants" ENABLE KEYS */;

-- Dumping structure for table public.CoCParameters
DROP TABLE IF EXISTS "CoCParameters";
CREATE TABLE IF NOT EXISTS "CoCParameters" (
	"CoCParamId" INTEGER NOT NULL,
	"RefID" TEXT NULL DEFAULT NULL,
	"JobId" TEXT NULL DEFAULT NULL,
	"ParamConstant" TEXT NULL DEFAULT NULL,
	"FieldName" TEXT NULL DEFAULT NULL,
	"FieldValue" TEXT NULL DEFAULT NULL,
	"ReceiptDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"DateTo" TIMESTAMPTZ NULL DEFAULT NULL,
	"Job_JobId" INTEGER NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("CoCParamId"),
	CONSTRAINT "FK_CoCParameters_Jobs_JobId1" FOREIGN KEY ("Job_JobId") REFERENCES "Jobs" ("JobId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_CoCParameters_JobId1" ON "" ("Job_JobId");;

-- Dumping data for table public.CoCParameters: -1 rows
/*!40000 ALTER TABLE "CoCParameters" DISABLE KEYS */;
INSERT INTO "CoCParameters" ("CoCParamId", "RefID", "JobId", "ParamConstant", "FieldName", "FieldValue", "ReceiptDate", "DateTo", "Job_JobId", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'LB1-48571-11022020', 'ORION-48571-11022020', 'pH', 'pH', '1.76', '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.023-04', 'admin', '2020-09-25 12:30:24.127-03'),
	(2, 'LB1-48571-11022020', 'ORION-48571-11022020', 'TKN', 'TKN', '1.76', '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.167-04', 'admin', '2020-09-25 12:30:47.867-03'),
	(3, 'LB1-48571-11022020', 'ORION-48571-11022020', 'Aci', 'Aci', '1.76', '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.17-04', 'admin', '2020-09-25 12:31:00.073-03'),
	(4, 'LB1-48571-11022020', 'ORION-48571-11022020', 'TS', 'TS', '1.76', '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.177-04', 'admin', '2020-09-25 12:31:05.713-03'),
	(5, 'LB2-48571-11022020', 'ORION-48571-11022020', 'EC', 'EC', NULL, '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.18-04', NULL, NULL),
	(6, 'LB2-48571-11022020', 'ORION-48571-11022020', 'Sal', 'Sal', NULL, '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.183-04', NULL, NULL),
	(7, 'LB2-48571-11022020', 'ORION-48571-11022020', 'Turb', 'Turb', NULL, '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.19-04', NULL, NULL),
	(8, 'LB3-48571-11022020', 'ORION-48571-11022020', 'TKN', 'TKN', NULL, '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.193-04', NULL, NULL),
	(9, 'LB3-48571-11022020', 'ORION-48571-11022020', 'Aci', 'Aci', NULL, '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.197-04', NULL, NULL),
	(10, 'LB3-48571-11022020', 'ORION-48571-11022020', 'TSS', 'TSS', NULL, '2020-02-12 00:00:00-04', NULL, NULL, 'admin', '2020-02-11 23:10:31.203-04', NULL, NULL),
	(11, 'LB1-6104-07022020', 'ORION-6104-07022020', NULL, 'pH', NULL, '2020-02-05 00:00:00-04', NULL, NULL, 'admin', '2020-04-14 18:46:04.543-03', 'admin', '2020-04-16 09:49:33.633-03'),
	(12, 'LB1-6104-07022020', 'ORION-6104-07022020', NULL, 'TKN', NULL, '2020-02-05 00:00:00-04', NULL, NULL, 'admin', '2020-04-14 18:46:04.577-03', 'admin', '2020-04-16 09:49:38.65-03'),
	(13, 'LB1-6104-07022020', 'ORION-6104-07022020', NULL, 'Aci', NULL, '2020-02-05 00:00:00-04', NULL, NULL, 'admin', '2020-04-14 18:46:04.583-03', 'admin', '2020-04-16 09:49:47.023-03'),
	(14, 'LB2-6104-07022020', 'ORION-6104-07022020', NULL, 'pH', NULL, '2020-02-05 00:00:00-04', NULL, NULL, 'admin', '2020-04-14 18:46:04.6-03', 'admin', '2020-04-16 09:49:55.12-03'),
	(15, 'LB2-6104-07022020', 'ORION-6104-07022020', NULL, 'TKN', NULL, '2020-02-05 00:00:00-04', NULL, NULL, 'admin', '2020-04-14 18:46:04.613-03', 'admin', '2020-04-16 09:50:00.283-03'),
	(16, 'LB1-4256-28052020', 'COC-4256-28052020', NULL, 'THC', NULL, '2020-05-28 00:00:00-03', NULL, NULL, 'admin', '2020-05-28 13:21:44.58-03', NULL, NULL),
	(17, 'LB1-4256-28052020', 'COC-4256-28052020', NULL, 'THC', NULL, '2020-05-28 00:00:00-03', NULL, NULL, 'admin', '2020-05-28 13:21:44.58-03', NULL, NULL),
	(18, 'LB1-4256-28052020', 'COC-4256-28052020', NULL, 'TOC', NULL, '2020-05-28 00:00:00-03', NULL, NULL, 'admin', '2020-05-28 13:21:44.627-03', NULL, NULL),
	(19, 'LB1-4256-28052020', 'COC-4256-28052020', NULL, 'TOC', NULL, '2020-05-28 00:00:00-03', NULL, NULL, 'admin', '2020-05-28 13:21:44.627-03', NULL, NULL),
	(20, 'LB1-4256-28052020', 'COC-4256-28052020', NULL, 'Aci', NULL, '2020-05-28 00:00:00-03', NULL, NULL, 'admin', '2020-05-28 13:21:44.633-03', NULL, NULL),
	(21, 'LB1-4256-28052020', 'COC-4256-28052020', NULL, 'Aci', NULL, '2020-05-28 00:00:00-03', NULL, NULL, 'admin', '2020-05-28 13:21:44.633-03', NULL, NULL),
	(22, 'LB1-68249-01062020', 'COC-68249-01062020', NULL, 'pH', NULL, '2020-06-01 00:00:00-03', NULL, NULL, 'admin', '2020-06-01 13:56:36.023-03', NULL, NULL),
	(23, 'LB1-68249-01062020', 'COC-68249-01062020', NULL, 'THC', NULL, '2020-06-01 00:00:00-03', NULL, NULL, 'admin', '2020-06-01 13:56:36.047-03', NULL, NULL),
	(24, 'LB1-68249-01062020', 'COC-68249-01062020', NULL, 'pH', NULL, '2020-06-01 00:00:00-03', NULL, NULL, 'admin', '2020-06-01 13:56:36.387-03', NULL, NULL),
	(25, 'LB1-68249-01062020', 'COC-68249-01062020', NULL, 'THC', NULL, '2020-06-01 00:00:00-03', NULL, NULL, 'admin', '2020-06-01 13:56:36.393-03', NULL, NULL),
	(26, 'LB1-70691-01062020', 'COC-70691-01062020', NULL, 'Turb', NULL, '2020-06-01 00:00:00-03', NULL, NULL, 'admin', '2020-06-01 14:32:05.207-03', NULL, NULL),
	(27, 'LB1-70691-01062020', 'COC-70691-01062020', NULL, 'THC', NULL, '2020-06-01 00:00:00-03', NULL, NULL, 'admin', '2020-06-01 14:32:05.213-03', NULL, NULL),
	(28, 'LB2-70691-01062020', 'COC-70691-01062020', NULL, 'THC', NULL, '2020-06-01 00:00:00-03', NULL, NULL, 'admin', '2020-06-01 14:32:05.223-03', NULL, NULL),
	(29, 'LB1-74630-20112020', 'COC-74630-20112020', NULL, 'pH', NULL, '2020-11-20 00:00:00-04', NULL, NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 14:35:10.967-04', NULL, NULL),
	(30, 'LB1-74630-20112020', 'COC-74630-20112020', NULL, 'TKN', NULL, '2020-11-20 00:00:00-04', NULL, NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 14:35:11-04', NULL, NULL),
	(31, 'LB1-74630-20112020', 'COC-74630-20112020', NULL, 'Aci', NULL, '2020-11-20 00:00:00-04', NULL, NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 14:35:11.01-04', NULL, NULL),
	(32, 'LB2-74630-20112020', 'COC-74630-20112020', NULL, 'pH', NULL, '2020-11-20 00:00:00-04', NULL, NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 14:35:11.033-04', NULL, NULL),
	(33, 'LB2-74630-20112020', 'COC-74630-20112020', NULL, 'TKN', NULL, '2020-11-20 00:00:00-04', NULL, NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 14:35:11.043-04', NULL, NULL);
/*!40000 ALTER TABLE "CoCParameters" ENABLE KEYS */;

-- Dumping structure for table public.CoCs
DROP TABLE IF EXISTS "CoCs";
CREATE TABLE IF NOT EXISTS "CoCs" (
	"CoCId" INTEGER NOT NULL,
	"RefID" TEXT NULL DEFAULT NULL,
	"JobID" TEXT NULL DEFAULT NULL,
	"ProjectDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"ProjectTitle" TEXT NULL DEFAULT NULL,
	"ProjectManager" TEXT NULL DEFAULT NULL,
	"ClientId" TEXT NULL DEFAULT NULL,
	"ContactPerson" TEXT NULL DEFAULT NULL,
	"Sampler" TEXT NULL DEFAULT NULL,
	"SampleRecievedBy" TEXT NULL DEFAULT NULL,
	"Comment" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("CoCId")
);

-- Dumping data for table public.CoCs: -1 rows
/*!40000 ALTER TABLE "CoCs" DISABLE KEYS */;
INSERT INTO "CoCs" ("CoCId", "RefID", "JobID", "ProjectDate", "ProjectTitle", "ProjectManager", "ClientId", "ContactPerson", "Sampler", "SampleRecievedBy", "Comment", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'ORION-1930-03022020', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'admin', '2020-02-03 15:47:17.42-04', NULL, NULL),
	(2, 'ORION-65423-03022020', NULL, '2020-03-02 00:00:00-04', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'admin', '2020-02-03 15:49:28.003-04', NULL, NULL),
	(3, 'ORION-5240-03022020', NULL, '2020-03-02 00:00:00-04', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'admin', '2020-02-03 15:49:43.917-04', NULL, NULL),
	(4, 'ORION-6104-07022020', 'ORION-6104-07022020', '2020-02-05 00:00:00-04', 'Crude Analysis', 'b7d2ae7c-f173-4702-90b3-ad5d934523f0', '2', NULL, 'NA', 'a345a222-ccb3-4349-a7af-8e3b49e20695', 'sample received in good condition', 'admin', '2020-02-07 12:24:55.65-04', 'admin', '2020-04-16 11:26:04.547-03'),
	(5, 'ORION-9857-07022020', NULL, '2020-03-02 00:00:00-04', 'NA', 'b7d2ae7c-f173-4702-90b3-ad5d934523f0', '1', NULL, 'Lab', 'b7d2ae7c-f173-4702-90b3-ad5d934523f0', 'Lab, NA, NA', 'admin', '2020-02-07 13:14:36-04', NULL, NULL),
	(6, 'ORION-5793-07022020', 'ORION-5793-07022020', '2020-02-19 00:00:00-04', '', 'b7d2ae7c-f173-4702-90b3-ad5d934523f0', '1', NULL, '', '', '', 'admin', '2020-02-07 22:32:46.31-04', NULL, NULL),
	(7, 'ORION-63812-07022020', 'ORION-63812-07022020', '2020-02-21 00:00:00-04', 'NA', 'b7d2ae7c-f173-4702-90b3-ad5d934523f0', '1', NULL, 'NA', 'b7d2ae7c-f173-4702-90b3-ad5d934523f0', 'NA', 'admin', '2020-02-07 23:02:09.02-04', NULL, NULL),
	(8, 'ORION-7032-11022020', 'ORION-7032-11022020', '2020-02-12 00:00:00-04', 'Environmental Impact Assessment', 'a345a222-ccb3-4349-a7af-8e3b49e20695', '1', NULL, 'NA', 'a345a222-ccb3-4349-a7af-8e3b49e20695', 'Checking the environmental impact of oil spillage in the delta region of Nigeria.', 'admin', '2020-02-11 22:14:19.493-04', NULL, NULL),
	(9, 'ORION-8620-11022020', 'ORION-8620-11022020', '2020-02-12 00:00:00-04', 'Chad Basin Exploration Lab Analysis', 'a345a222-ccb3-4349-a7af-8e3b49e20695', '1', NULL, 'NA', 'a345a222-ccb3-4349-a7af-8e3b49e20695', 'Preliminary studies to aid in the explorational activities in the Chad Basin', 'admin', '2020-02-11 22:22:48.31-04', NULL, NULL),
	(10, 'ORION-48571-11022020', 'ORION-48571-11022020', '2020-02-12 00:00:00-04', 'Ukpokiri Soil Analysis', 'a345a222-ccb3-4349-a7af-8e3b49e20695', '1', NULL, 'NA', '', 'NA', 'admin', '2020-02-11 23:10:30.87-04', NULL, NULL),
	(11, 'COC-4256-28052020', 'COC-4256-28052020', '2020-05-28 00:00:00-03', 'Fluid Analysis@Krakama', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '3', NULL, 'NA', 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'samples Received', 'admin', '2020-05-28 13:21:43.687-03', NULL, NULL),
	(12, 'COC-4257-28052020', 'COC-4257-28052020', '2020-05-28 00:00:00-03', 'Fluid Analysis@Krakama', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '3', NULL, 'NA', 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'samples Received', 'admin', '2020-05-28 13:21:43.677-03', NULL, NULL),
	(13, 'COC-68249-01062020', 'COC-68249-01062020', '2020-06-01 00:00:00-03', 'Soil Analysis@Ukpokiti', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '3', NULL, 'NA', '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'Sample received in good condition', 'admin', '2020-06-01 13:56:35.447-03', NULL, NULL),
	(14, 'COC-68250-01062020', 'COC-68250-01062020', '2020-06-01 00:00:00-03', 'Soil Analysis@Ukpokiti', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '3', NULL, 'NA', '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'Sample received in good condition', 'admin', '2020-06-01 13:56:36.383-03', NULL, NULL),
	(15, 'COC-70691-01062020', 'COC-70691-01062020', '2020-06-01 00:00:00-03', 'Crude Analysis@Uboe', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '2', NULL, 'NA', 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'Sample Received', 'admin', '2020-06-01 14:32:05.197-03', NULL, NULL),
	(16, 'COC-74630-20112020', 'COC-74630-20112020', '2020-11-20 00:00:00-04', 'Oloibiri@Crude Sample', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '2', NULL, '', 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'Samples received in good condition', 'dotun.adelaja@orion-esl.com', '2020-11-20 14:35:10.86-04', NULL, NULL);
/*!40000 ALTER TABLE "CoCs" ENABLE KEYS */;

-- Dumping structure for table public.CoCSamples
DROP TABLE IF EXISTS "CoCSamples";
CREATE TABLE IF NOT EXISTS "CoCSamples" (
	"CoCSampleId" INTEGER NOT NULL,
	"RefID" TEXT NULL DEFAULT NULL,
	"SampleDate" TIMESTAMPTZ NOT NULL,
	"LabSampleID" TEXT NULL DEFAULT NULL,
	"LabSampleName" TEXT NULL DEFAULT NULL,
	"ClientSampleID" TEXT NULL DEFAULT NULL,
	"SampleDepth" TEXT NULL DEFAULT NULL,
	"SampleType" TEXT NULL DEFAULT NULL,
	"SampleCondition" TEXT NULL DEFAULT NULL,
	"PreservationMethod" TEXT NULL DEFAULT NULL,
	"Comment" TEXT NULL DEFAULT NULL,
	"CoCId" INTEGER NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("CoCSampleId"),
	CONSTRAINT "FK_CoCSamples_CoCs_CoCId" FOREIGN KEY ("CoCId") REFERENCES "CoCs" ("CoCId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_CoCSamples_CoCId" ON "" ("CoCId");;

-- Dumping data for table public.CoCSamples: -1 rows
/*!40000 ALTER TABLE "CoCSamples" DISABLE KEYS */;
INSERT INTO "CoCSamples" ("CoCSampleId", "RefID", "SampleDate", "LabSampleID", "LabSampleName", "ClientSampleID", "SampleDepth", "SampleType", "SampleCondition", "PreservationMethod", "Comment", "CoCId", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'ORION-48571-11022020', '2020-02-12 00:00:00-04', 'LB1-48571-11022020', NULL, 'NA', 'NA', '4', 'NA', '1', 'NA,NA,NA', NULL, 'admin', '2020-02-11 23:10:31.023-04', NULL, NULL),
	(2, 'ORION-48571-11022020', '2020-02-12 00:00:00-04', 'LB2-48571-11022020', NULL, 'NA', 'NA', '2', 'NA', '1', NULL, NULL, 'admin', '2020-02-11 23:10:31.23-04', NULL, NULL),
	(3, 'ORION-48571-11022020', '2020-02-12 00:00:00-04', 'LB3-48571-11022020', NULL, 'NA', 'NA', '1', 'NA', '1', NULL, NULL, 'admin', '2020-02-11 23:10:31.237-04', NULL, NULL),
	(4, 'ORION-6104-07022020', '2020-05-02 00:00:00-03', 'LB1-6104-07022020', NULL, '', 'NA', '2', '', '1', 'sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition, sample received in good condition', NULL, NULL, NULL, 'admin', '2020-04-16 11:26:24.04-03'),
	(5, 'ORION-6104-07022020', '2020-05-02 00:00:00-03', 'LB2-6104-07022020', NULL, '', 'NA', '2', '', '1', NULL, NULL, NULL, NULL, 'admin', '2020-04-16 11:27:40.33-03'),
	(6, 'COC-4256-28052020', '2020-05-28 00:00:00-03', 'LB1-4256-28052020', NULL, 'NA', 'NA', '2', 'NA', '1', 'NA,NA', NULL, 'admin', '2020-05-28 13:21:44.58-03', NULL, NULL),
	(7, 'COC-4256-28052020', '2020-05-28 00:00:00-03', 'LB1-4257-28052020', NULL, 'NA', 'NA', '2', 'NA', '1', 'NA,NA', NULL, 'admin', '2020-05-28 13:21:44.58-03', NULL, NULL),
	(8, 'COC-4256-28052021', '2020-05-28 00:00:00-03', 'LB2-4256-28052020', NULL, 'NA', 'NA', '2', 'NA', '1', NULL, NULL, 'admin', '2020-05-28 13:21:44.65-03', NULL, NULL),
	(9, 'COC-4257-28052020', '2020-05-28 00:00:00-03', 'LB2-4257-28052020', NULL, 'NA', 'NA', '2', 'NA', '1', NULL, NULL, 'admin', '2020-05-28 13:21:44.65-03', NULL, NULL),
	(10, 'COC-68249-01062020', '2020-06-01 00:00:00-03', 'LB1-68249-01062020', NULL, 'NA', 'NA', '2', 'good', '1', 'Check it hydrocarbon level,Check it hydrocarbon level', NULL, 'admin', '2020-06-01 13:56:36.023-03', NULL, NULL),
	(11, 'COC-68250-01062020', '2020-06-01 00:00:00-03', 'LB1-68250-01062020', NULL, 'NA', 'NA', '2', 'good', '1', 'Check it hydrocarbon level,Check it hydrocarbon level', NULL, 'admin', '2020-06-01 13:56:36.387-03', NULL, NULL),
	(12, 'COC-70691-01062020', '2020-06-01 00:00:00-03', 'LB1-70691-01062020', NULL, 'NA', 'NA', '4', 'good', '1', ',', NULL, 'admin', '2020-06-01 14:32:05.207-03', NULL, NULL),
	(13, 'COC-70691-01062020', '2020-06-01 00:00:00-03', 'LB2-70691-01062020', NULL, 'NA', 'NA', '4', 'good', '1', NULL, NULL, 'admin', '2020-06-01 14:32:05.223-03', NULL, NULL),
	(14, 'COC-74630-20112020', '2020-11-20 00:00:00-04', 'LB1-74630-20112020', NULL, '', '', '4', '', '1', 'In good condition,In good condition', NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 14:35:10.967-04', NULL, NULL),
	(15, 'COC-74630-20112020', '2020-11-20 00:00:00-04', 'LB2-74630-20112020', NULL, '', '', '4', '', '1', NULL, NULL, 'dotun.adelaja@orion-esl.com', '2020-11-20 14:35:11.033-04', NULL, NULL);
/*!40000 ALTER TABLE "CoCSamples" ENABLE KEYS */;

-- Dumping structure for table public.Globals
DROP TABLE IF EXISTS "Globals";
CREATE TABLE IF NOT EXISTS "Globals" (
	"GlobalId" INTEGER NOT NULL,
	"GlobalName" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("GlobalId")
);

-- Dumping data for table public.Globals: -1 rows
/*!40000 ALTER TABLE "Globals" DISABLE KEYS */;
/*!40000 ALTER TABLE "Globals" ENABLE KEYS */;

-- Dumping structure for table public.Incidents
DROP TABLE IF EXISTS "Incidents";
CREATE TABLE IF NOT EXISTS "Incidents" (
	"IncidentId" INTEGER NOT NULL,
	"IncidentDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"AssetId" TEXT NULL DEFAULT NULL,
	"IncidentType" TEXT NULL DEFAULT NULL,
	"ItemName" TEXT NULL DEFAULT NULL,
	"Qty" INTEGER NOT NULL,
	"Comment" TEXT NULL DEFAULT NULL,
	"Status" TEXT NULL DEFAULT NULL,
	"AssetId1" INTEGER NOT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("IncidentId"),
	CONSTRAINT "FK_Incidents_Assets_AssetId1" FOREIGN KEY ("AssetId1") REFERENCES "Assets" ("AssetId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_Incidents_AssetId1" ON "" ("AssetId1");;

-- Dumping data for table public.Incidents: -1 rows
/*!40000 ALTER TABLE "Incidents" DISABLE KEYS */;
/*!40000 ALTER TABLE "Incidents" ENABLE KEYS */;

-- Dumping structure for table public.JobResults
DROP TABLE IF EXISTS "JobResults";
CREATE TABLE IF NOT EXISTS "JobResults" (
	"JobResultId" INTEGER NOT NULL,
	"SampleId" TEXT NULL DEFAULT NULL,
	"ProjectId" TEXT NULL DEFAULT NULL,
	"Parameter" TEXT NULL DEFAULT NULL,
	"Result" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("JobResultId")
);

-- Dumping data for table public.JobResults: -1 rows
/*!40000 ALTER TABLE "JobResults" DISABLE KEYS */;
INSERT INTO "JobResults" ("JobResultId", "SampleId", "ProjectId", "Parameter", "Result", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'LB1-48571-11022020', 'ORION-48571-11022020', 'pH', '0.76', 'admin', '2020-02-29 22:40:26.007-04', 'admin', '2020-09-26 20:04:59.9-03'),
	(2, 'LB1-48571-11022020', 'ORION-48571-11022020', 'TKN', '1.76', 'admin', '2020-02-29 22:40:26.02-04', 'admin', '2020-09-26 20:05:19.397-03'),
	(3, 'LB1-48571-11022020', 'ORION-48571-11022020', 'Aci', '2.76', 'admin', '2020-02-29 22:40:26.023-04', 'admin', '2020-09-26 20:05:19.407-03'),
	(4, 'LB1-48571-11022020', 'ORION-48571-11022020', 'TS', '1.76', 'admin', '2020-02-29 22:40:26.027-04', 'admin', '2020-09-26 20:05:19.417-03'),
	(5, 'LB2-48571-11022020', 'ORION-48571-11022020', 'EC', '1.76', 'admin', '2020-02-29 22:40:26.03-04', NULL, NULL),
	(6, 'LB2-48571-11022020', 'ORION-48571-11022020', 'Sal', '1.76', 'admin', '2020-02-29 22:40:26.03-04', NULL, NULL),
	(7, 'LB2-48571-11022020', 'ORION-48571-11022020', 'Turb', '1.76', 'admin', '2020-02-29 22:40:26.033-04', NULL, NULL),
	(8, 'LB3-48571-11022020', 'ORION-48571-11022020', 'TKN', '1.76', 'admin', '2020-02-29 22:40:26.037-04', NULL, NULL),
	(9, 'LB3-48571-11022020', 'ORION-48571-11022020', 'Aci', '1.76', 'admin', '2020-02-29 22:40:26.04-04', NULL, NULL),
	(10, 'LB3-48571-11022020', 'ORION-48571-11022020', 'TSS', '1.76', 'admin', '2020-02-29 22:40:26.04-04', NULL, NULL),
	(11, 'LB1-6104-07022020', 'ORION-6104-07022020', 'pH', '1.7', 'admin', '2020-04-16 22:23:44.12-03', NULL, NULL),
	(12, 'LB1-6104-07022020', 'ORION-6104-07022020', 'TKN', '1.4', 'admin', '2020-04-16 22:23:44.34-03', NULL, NULL),
	(13, 'LB1-6104-07022020', 'ORION-6104-07022020', 'Aci', '2.0', 'admin', '2020-04-16 22:23:44.343-03', NULL, NULL),
	(14, 'LB2-6104-07022020', 'ORION-6104-07022020', 'pH', '2.3', 'admin', '2020-04-16 22:23:44.35-03', NULL, NULL),
	(15, 'LB2-6104-07022020', 'ORION-6104-07022020', 'TKN', '3.5', 'admin', '2020-04-16 22:23:44.353-03', NULL, NULL),
	(16, 'LB1-70691-01062020', 'COC-70691-01062020', 'Turb', '2.30', 'dotun.adelaja@orion-esl.com', '2020-11-20 19:21:01.147-04', NULL, NULL),
	(17, 'LB1-70691-01062020', 'COC-70691-01062020', 'THC', '3.89', 'dotun.adelaja@orion-esl.com', '2020-11-20 19:21:01.153-04', NULL, NULL),
	(18, 'LB2-70691-01062020', 'COC-70691-01062020', 'THC', '3.5', 'dotun.adelaja@orion-esl.com', '2020-11-20 19:21:01.157-04', NULL, NULL);
/*!40000 ALTER TABLE "JobResults" ENABLE KEYS */;

-- Dumping structure for table public.JobReviews
DROP TABLE IF EXISTS "JobReviews";
CREATE TABLE IF NOT EXISTS "JobReviews" (
	"JobReviewId" INTEGER NOT NULL,
	"ReviewDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"JobId" TEXT NULL DEFAULT NULL,
	"Reviewer" TEXT NULL DEFAULT NULL,
	"Comment" TEXT NULL DEFAULT NULL,
	"Review" TEXT NULL DEFAULT NULL,
	"Accepted" BOOLEAN NOT NULL,
	"ApprovalStatus" INTEGER NOT NULL,
	"Job_JobId" INTEGER NULL DEFAULT NULL,
	"UserId" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"IsGuest" BOOLEAN NULL DEFAULT NULL,
	PRIMARY KEY ("JobReviewId"),
	CONSTRAINT "FK_JobReviews_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON UPDATE NO ACTION ON DELETE NO ACTION,
	CONSTRAINT "FK_JobReviews_Jobs_JobId1" FOREIGN KEY ("Job_JobId") REFERENCES "Jobs" ("JobId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_JobReviews_JobId1" ON "" ("Job_JobId");
CREATE INDEX "IX_JobReviews_UserId" ON "" ("UserId");;

-- Dumping data for table public.JobReviews: -1 rows
/*!40000 ALTER TABLE "JobReviews" DISABLE KEYS */;
INSERT INTO "JobReviews" ("JobReviewId", "ReviewDate", "JobId", "Reviewer", "Comment", "Review", "Accepted", "ApprovalStatus", "Job_JobId", "UserId", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn", "IsGuest") VALUES
	(1, '2020-04-16 00:00:00-03', 'ORION-6104-07022020', '2', 'The result adjusted accordingly after rigorous testing and re-evaluation.', 'Satisfactory done.', 'true', 4, NULL, NULL, 'bright.nemah@flexoilservices.com', '2020-04-16 23:44:47-03', 'bright.nemah@flexoilservices.com', '2020-11-18 16:10:14.887-04', 'true'),
	(2, '2020-04-22 00:00:00-03', 'ORION-48571-11022020', 'a345a222-ccb3-4349-a7af-8e3b49e20695', 'We had a problem with the way the results came out, as it was outside the range', 'We had a problem with the way the results came out, as it was outside the range', 'true', 3, NULL, NULL, 'admin', '2020-04-22 00:02:19.85-03', NULL, NULL, 'false'),
	(3, '2020-04-22 00:00:00-03', 'ORION-6104-07022020', 'b7d2ae7c-f173-4702-90b3-ad5d934523f0', 'We had a problem with the way the results came out, as it was outside the range', 'We had a problem with the way the results came out, as it was outside the range', 'true', 3, NULL, NULL, 'admin', '2020-04-22 00:04:15.51-03', NULL, NULL, 'false'),
	(4, '2020-04-22 00:00:00-03', 'ORION-6104-07022020', '2', 'Kindly check the samples and do calibration of equipment with required standards.', 'Results are not consistent with the range of the expected outcome.', 'true', 3, NULL, NULL, 'bright.nemah@flexoilservices.com', '2020-04-22 11:11:00.85-03', NULL, NULL, 'true'),
	(5, '2020-04-22 00:00:00-03', 'ORION-6104-07022020', '2', 'Recommend that a rerun of the test be done.', 'Results are not consistent with the range of the expected outcome.', 'false', 3, NULL, NULL, 'bright.nemah@flexoilservices.com', '2020-04-22 11:48:17.923-03', NULL, NULL, 'true'),
	(6, '2020-04-22 00:00:00-03', 'ORION-6104-07022020', '2', 'Recommend that a rerun of the test be done.', 'Results are not consistent with the range of the expected outcome.', 'false', 3, NULL, NULL, 'bright.nemah@flexoilservices.com', '2020-04-22 12:35:59.247-03', NULL, NULL, 'true'),
	(7, '2020-04-22 00:00:00-03', 'ORION-6104-07022020', '2', 'Recommend that a rerun of the test be done.', 'Results are not consistent with the range of the expected outcome.', 'false', 3, NULL, NULL, 'bright.nemah@flexoilservices.com', '2020-04-22 13:34:46.91-03', NULL, NULL, 'true'),
	(8, '2020-04-22 00:00:00-03', 'ORION-48571-11022020', 'a345a222-ccb3-4349-a7af-8e3b49e20695', 'Recommend that a rerun of the test be done.', 'Results are not consistent with the range of the expected outcome.', 'false', 1, NULL, NULL, 'admin', '2020-04-22 13:38:21.143-03', NULL, NULL, 'false');
/*!40000 ALTER TABLE "JobReviews" ENABLE KEYS */;

-- Dumping structure for table public.Jobs
DROP TABLE IF EXISTS "Jobs";
CREATE TABLE IF NOT EXISTS "Jobs" (
	"JobId" INTEGER NOT NULL,
	"ProjectId" TEXT NULL DEFAULT NULL,
	"JobStatus" INTEGER NOT NULL,
	"AssignedTo" TEXT NULL DEFAULT NULL,
	"Analysis" TEXT NULL DEFAULT NULL,
	"AnalysisMethod" TEXT NULL DEFAULT NULL,
	"ApprovalStatus" INTEGER NOT NULL,
	"ApprovalDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"ApprovedBy" TEXT NULL DEFAULT NULL,
	"PercentageComplete" TEXT NULL DEFAULT NULL,
	"DaysLeft" TEXT NULL DEFAULT NULL,
	"EndDate" TEXT NULL DEFAULT NULL,
	"Comment" TEXT NULL DEFAULT NULL,
	"FileName" TEXT NULL DEFAULT NULL,
	"ProjectCoCId" INTEGER NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("JobId"),
	CONSTRAINT "FK_Jobs_CoCs_ProjectCoCId" FOREIGN KEY ("ProjectCoCId") REFERENCES "CoCs" ("CoCId") ON UPDATE NO ACTION ON DELETE NO ACTION
)
CREATE INDEX "IX_Jobs_ProjectCoCId" ON "" ("ProjectCoCId");;

-- Dumping data for table public.Jobs: -1 rows
/*!40000 ALTER TABLE "Jobs" DISABLE KEYS */;
INSERT INTO "Jobs" ("JobId", "ProjectId", "JobStatus", "AssignedTo", "Analysis", "AnalysisMethod", "ApprovalStatus", "ApprovalDate", "ApprovedBy", "PercentageComplete", "DaysLeft", "EndDate", "Comment", "FileName", "ProjectCoCId", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'ORION-48571-11022020', 0, '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 2, '2020-02-11 00:00:00-04', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '0', '50', NULL, 'Started project', NULL, NULL, 'labtech@orion-esl.com', '2020-02-26 14:54:45.617-04', NULL, NULL),
	(4, 'ORION-6104-07022020', 5, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 4, '2020-02-11 00:00:00-04', '803a0e0a-1911-4191-8d57-507cc862e3d4', '0', '60', NULL, 'Evaluating all samples in the custody intake and inventory form.', 'ORION-6104-07022020_092720124603.pdf', NULL, 'admin', '2020-04-13 22:28:05.997-03', 'admin', '2020-09-27 12:46:03.08-03'),
	(5, 'ORION-8620-11022020', 0, '803a0e0a-1911-4191-8d57-507cc862e3d4', 'NA', 'NA', 2, '2020-04-01 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '82', '100', NULL, 'Collected samples for preparation.', 'ORION-8620-11022020_042720041636.pdf', NULL, 'admin', '2020-04-26 17:58:37.493-03', 'admin', '2020-04-27 16:16:36.96-03'),
	(6, 'COC-70691-01062020', 3, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-09-03 00:00:00-03', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '72', '100', NULL, 'Lab Samples taken into custody for processing', NULL, NULL, 'admin', '2020-09-17 11:39:22.08-03', NULL, NULL),
	(7, 'COC-74630-20112020', 2, 'e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', 'NA', 'NA', 2, '2020-11-10 00:00:00-04', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '59', '100', NULL, 'Samples received and being processed.', NULL, NULL, 'admin', '2020-11-20 23:38:45.867-04', NULL, NULL);
/*!40000 ALTER TABLE "Jobs" ENABLE KEYS */;

-- Dumping structure for table public.Maintenances
DROP TABLE IF EXISTS "Maintenances";
CREATE TABLE IF NOT EXISTS "Maintenances" (
	"MaintenanceId" INTEGER NOT NULL,
	"AssetId" TEXT NULL DEFAULT NULL,
	"MaintenanceDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"MaintenanceNextDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"Technician" TEXT NULL DEFAULT NULL,
	"Supervisor" TEXT NULL DEFAULT NULL,
	"ConditionBefore" TEXT NULL DEFAULT NULL,
	"ConditionAfter" TEXT NULL DEFAULT NULL,
	"WorkDescription" TEXT NULL DEFAULT NULL,
	"Comment" TEXT NULL DEFAULT NULL,
	"ActionPoint" TEXT NULL DEFAULT NULL,
	"FileName" TEXT NULL DEFAULT NULL,
	"Asset_AssetId" INTEGER NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("MaintenanceId"),
	CONSTRAINT "FK_Maintenances_Assets_AssetId1" FOREIGN KEY ("Asset_AssetId") REFERENCES "Assets" ("AssetId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_Maintenances_AssetId1" ON "" ("Asset_AssetId");;

-- Dumping data for table public.Maintenances: -1 rows
/*!40000 ALTER TABLE "Maintenances" DISABLE KEYS */;
INSERT INTO "Maintenances" ("MaintenanceId", "AssetId", "MaintenanceDate", "MaintenanceNextDate", "Technician", "Supervisor", "ConditionBefore", "ConditionAfter", "WorkDescription", "Comment", "ActionPoint", "FileName", "Asset_AssetId", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, '8', '2020-02-05 00:00:00-04', '2020-12-05 00:00:00-04', '1', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', 'Good', 'NA', 'NA', ' ', 'NA', NULL, NULL, 'admin', '2020-05-02 16:02:35-03', 'admin', '2020-09-30 13:15:29.153-03'),
	(2, '3', '2020-11-11 00:00:00-04', '2020-11-25 00:00:00-04', '1', '9f4bda2a-0858-4a0c-93bc-57e1e17581a1', 'In good condition', 'NA', 'NA', 'NA', 'Observe every 5 days', NULL, NULL, 'admin', '2020-11-12 13:47:43.673-04', NULL, NULL),
	(3, '5', NULL, NULL, '2', '73a719e1-eaa9-4e91-8a7c-97aedce2a328', 'NA', 'NA', 'NA', 'NA', 'NA', NULL, NULL, 'admin', '2020-11-12 13:56:59.58-04', NULL, NULL);
/*!40000 ALTER TABLE "Maintenances" ENABLE KEYS */;

-- Dumping structure for table public.Notifications
DROP TABLE IF EXISTS "Notifications";
CREATE TABLE IF NOT EXISTS "Notifications" (
	"NotifyId" INTEGER NOT NULL,
	"NotifyDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"Type" INTEGER NOT NULL,
	"RecipientId" TEXT NULL DEFAULT NULL,
	"Recipient" TEXT NULL DEFAULT NULL,
	"Message" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("NotifyId")
);

-- Dumping data for table public.Notifications: -1 rows
/*!40000 ALTER TABLE "Notifications" DISABLE KEYS */;
/*!40000 ALTER TABLE "Notifications" ENABLE KEYS */;

-- Dumping structure for table public.Purchases
DROP TABLE IF EXISTS "Purchases";
CREATE TABLE IF NOT EXISTS "Purchases" (
	"PurchaseId" INTEGER NOT NULL,
	"PurchaseDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"AssetId" TEXT NULL DEFAULT NULL,
	"SupplierId" TEXT NULL DEFAULT NULL,
	"Description" TEXT NULL DEFAULT NULL,
	"Qty" TEXT NULL DEFAULT NULL,
	"Price" TEXT NULL DEFAULT NULL,
	"LineTotal" TEXT NULL DEFAULT NULL,
	"ShippingMethod" TEXT NULL DEFAULT NULL,
	"ShippingTerm" TEXT NULL DEFAULT NULL,
	"Asset_AssetId" INTEGER NULL DEFAULT NULL,
	"Supplier_SupplierId" INTEGER NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("PurchaseId"),
	CONSTRAINT "FK_Purchases_Assets_AssetId1" FOREIGN KEY ("Asset_AssetId") REFERENCES "Assets" ("AssetId") ON UPDATE NO ACTION ON DELETE CASCADE,
	CONSTRAINT "FK_Purchases_Suppliers_SupplierId1" FOREIGN KEY ("Supplier_SupplierId") REFERENCES "Suppliers" ("SupplierId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_Purchases_AssetId1" ON "" ("Asset_AssetId");
CREATE INDEX "IX_Purchases_SupplierId1" ON "" ("Supplier_SupplierId");;

-- Dumping data for table public.Purchases: -1 rows
/*!40000 ALTER TABLE "Purchases" DISABLE KEYS */;
INSERT INTO "Purchases" ("PurchaseId", "PurchaseDate", "AssetId", "SupplierId", "Description", "Qty", "Price", "LineTotal", "ShippingMethod", "ShippingTerm", "Asset_AssetId", "Supplier_SupplierId", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, '2019-10-03 00:00:00-03', '1', '1', NULL, '12', '20000.00', NULL, NULL, NULL, NULL, NULL, 'admin', '2020-03-02 20:58:10.1-04', NULL, NULL),
	(2, '2020-12-03 00:00:00-04', '2', '1', NULL, '2', '1000.00', '0', NULL, NULL, NULL, NULL, 'admin', '2020-03-12 11:51:54.473-03', NULL, NULL),
	(3, '2020-04-08 00:00:00-03', '2', '2', 'Supply of chemicals', '20', '2000.00', '40000', NULL, NULL, NULL, NULL, 'admin', '2020-03-12 15:25:14-03', 'admin', '2020-10-01 10:30:50.32-03'),
	(4, NULL, '0', '2', 'Spectrometer', '1', '5000000.00', '5000000', NULL, NULL, NULL, NULL, 'admin', '2020-09-30 17:17:34.177-03', NULL, NULL);
/*!40000 ALTER TABLE "Purchases" ENABLE KEYS */;

-- Dumping structure for table public.Schedules
DROP TABLE IF EXISTS "Schedules";
CREATE TABLE IF NOT EXISTS "Schedules" (
	"SchdeuleId" INTEGER NOT NULL,
	"AssetId" INTEGER NOT NULL,
	"Frequency" INTEGER NOT NULL,
	"Status" INTEGER NOT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("SchdeuleId"),
	CONSTRAINT "FK_Schedules_Assets_AssetId" FOREIGN KEY ("AssetId") REFERENCES "Assets" ("AssetId") ON UPDATE NO ACTION ON DELETE CASCADE
)
CREATE INDEX "IX_Schedules_AssetId" ON "" ("AssetId");;

-- Dumping data for table public.Schedules: -1 rows
/*!40000 ALTER TABLE "Schedules" DISABLE KEYS */;
/*!40000 ALTER TABLE "Schedules" ENABLE KEYS */;

-- Dumping structure for table public.States
DROP TABLE IF EXISTS "States";
CREATE TABLE IF NOT EXISTS "States" (
	"Id" INTEGER NOT NULL,
	"State" TEXT NOT NULL,
	"LGA" TEXT NOT NULL,
	PRIMARY KEY ("Id")
);

-- Dumping data for table public.States: -1 rows
/*!40000 ALTER TABLE "States" DISABLE KEYS */;
/*!40000 ALTER TABLE "States" ENABLE KEYS */;

-- Dumping structure for table public.Suppliers
DROP TABLE IF EXISTS "Suppliers";
CREATE TABLE IF NOT EXISTS "Suppliers" (
	"SupplierId" INTEGER NOT NULL,
	"AssetGroupId" TEXT NULL DEFAULT NULL,
	"SupplyDate" TIMESTAMPTZ NULL DEFAULT NULL,
	"Catalogue" TEXT NULL DEFAULT NULL,
	"SupplierName" TEXT NULL DEFAULT NULL,
	"SupplierDetail" TEXT NULL DEFAULT NULL,
	"Phone" TEXT NULL DEFAULT NULL,
	"Email" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("SupplierId")
);

-- Dumping data for table public.Suppliers: -1 rows
/*!40000 ALTER TABLE "Suppliers" DISABLE KEYS */;
INSERT INTO "Suppliers" ("SupplierId", "AssetGroupId", "SupplyDate", "Catalogue", "SupplierName", "SupplierDetail", "Phone", "Email", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, '1', NULL, '14', 'Tik Chemicals Ltd', ' ', NULL, 'supplier@tikchemical.com', 'admin', '2020-03-02 12:51:32.633-04', NULL, NULL),
	(2, '5', '2020-02-05 00:00:00-04', '15', 'Chemical Alliance Services', 'Deals with support services for Lab equipment and repairs', '08057886381', 'contact@chemallianceng.com', 'admin', '2020-05-02 13:59:19.797-03', NULL, NULL);
/*!40000 ALTER TABLE "Suppliers" ENABLE KEYS */;

-- Dumping structure for table public.Uploads
DROP TABLE IF EXISTS "Uploads";
CREATE TABLE IF NOT EXISTS "Uploads" (
	"UploadId" INTEGER NOT NULL,
	"Category" TEXT NULL DEFAULT NULL,
	"FileName" TEXT NULL DEFAULT NULL,
	"RefId" TEXT NULL DEFAULT NULL,
	"Directory" TEXT NULL DEFAULT NULL,
	"Comment" TEXT NULL DEFAULT NULL,
	"CreatedBy" TEXT NULL DEFAULT NULL,
	"CreatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	"UpdatedBy" TEXT NULL DEFAULT NULL,
	"UpdatedOn" TIMESTAMPTZ NULL DEFAULT NULL,
	PRIMARY KEY ("UploadId")
);

-- Dumping data for table public.Uploads: -1 rows
/*!40000 ALTER TABLE "Uploads" DISABLE KEYS */;
INSERT INTO "Uploads" ("UploadId", "Category", "FileName", "RefId", "Directory", "Comment", "CreatedBy", "CreatedOn", "UpdatedBy", "UpdatedOn") VALUES
	(1, 'result', 'ORION-6104-07022020_042620.pdf', 'ORION-6104-07022020', NULL, NULL, NULL, NULL, 'admin', '2020-04-26 13:49:18.45-03'),
	(2, 'result', 'ORION-6104-07022020_042720081754.pdf', 'ORION-6104-07022020', NULL, NULL, NULL, NULL, 'admin', '2020-04-27 20:18:18.477-03'),
	(3, 'result', 'ORION-6104-07022020_042720110700.pdf', 'ORION-6104-07022020', NULL, NULL, NULL, NULL, 'admin', '2020-04-27 23:07:00.61-03'),
	(4, 'result', 'ORION-8620-11022020_042720041636.pdf', 'ORION-8620-11022020', NULL, NULL, 'admin', '2020-04-27 16:16:37.463-03', NULL, NULL),
	(5, 'certificate', 'ORION-6104-07022020_042820105137.pdf', 'ORION-6104-07022020', NULL, 'Job Certificate', NULL, NULL, 'admin', '2020-04-28 10:51:37.227-03'),
	(6, 'certificate', 'ORION-8620-11022020_072520050252.pdf', 'ORION-8620-11022020', NULL, NULL, NULL, NULL, 'admin', '2020-07-25 17:02:52.65-03'),
	(7, 'certificate', 'ORION-8620-11022020_073120015329.pdf', 'ORION-8620-11022020', NULL, NULL, NULL, NULL, 'admin', '2020-07-31 01:53:30.03-03'),
	(8, 'result', 'ORION-6104-07022020_092720124603.pdf', 'ORION-6104-07022020', NULL, NULL, 'admin', '2020-09-27 12:46:03.523-03', NULL, NULL);
/*!40000 ALTER TABLE "Uploads" ENABLE KEYS */;

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
