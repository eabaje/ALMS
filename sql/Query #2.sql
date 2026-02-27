INSERT INTO public."AspNetRoles" 
("Id", "Name", "Description", "Status", "Discriminator") 
VALUES 
('0cceb51c-2729-4b59-bcbe-afefebefdf1f', 'LabTech', 'Lab Worker', 1, 'ApplicationRole');

INSERT INTO public."AspNetRoles" 
("Id", "Name", "Description", "Status", "Discriminator") 
VALUES 
('5f9027c0-a201-40e4-b436-c67aa2490f11', 'LabAdmin', 'Lab Administrator', 1, 'ApplicationRole');

INSERT INTO public."AspNetRoles" 
("Id", "Name", "Description", "Status", "Discriminator") 
VALUES 
('64573bae-f374-44ba-9e2c-b3def4dc520c', 'Reviewer', NULL, NULL, 'ApplicationRole');

INSERT INTO public."AspNetRoles" 
("Id", "Name", "Description", "Status", "Discriminator") 
VALUES 
('c1f47a43-3728-4cf0-b13c-10c87192b333', 'SystemAdmin', 'The Super Administrator', 1, 'ApplicationRole');

INSERT INTO public."AspNetRoles" 
("Id", "Name", "Description", "Status", "Discriminator") 
VALUES 
('db72cf8a-8b1b-4955-aefc-b4f062bdeb4b', 'Report', NULL, NULL, 'ApplicationRole');

INSERT INTO public."AspNetRoles" 
("Id", "Name", "Description", "Status", "Discriminator") 
VALUES 
('e82c936c-7417-4381-bc92-28445d455549', 'Customer', 'Customer', 1, 'ApplicationRole');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('73a719e1-eaa9-4e91-8a7c-97aedce2a328', '0cceb51c-2729-4b59-bcbe-afefebefdf1f');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('803a0e0a-1911-4191-8d57-507cc862e3d4', '0cceb51c-2729-4b59-bcbe-afefebefdf1f');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('b7d2ae7c-f173-4702-90b3-ad5d934523f0', '0cceb51c-2729-4b59-bcbe-afefebefdf1f');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('e7ae7482-e6a5-45a8-989f-6ebbfc2c1b21', '0cceb51c-2729-4b59-bcbe-afefebefdf1f');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('9f4bda2a-0858-4a0c-93bc-57e1e17581a1', '5f9027c0-a201-40e4-b436-c67aa2490f11');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('a345a222-ccb3-4349-a7af-8e3b49e20695', 'c1f47a43-3728-4cf0-b13c-10c87192b333');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('0df04be7-9d2e-4d01-a908-188f5dae92c4', 'e82c936c-7417-4381-bc92-28445d455549');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('6e6a16e7-6fc1-43d8-8e0b-b13260629d49', 'e82c936c-7417-4381-bc92-28445d455549');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('b0eb2105-8456-4ab2-8294-c9ff724239b5', 'e82c936c-7417-4381-bc92-28445d455549');

INSERT INTO public."AspNetUserRoles" 
("UserId", "RoleId") 
VALUES 
('b7d2ae7c-f173-4702-90b3-ad5d934523f0', 'e82c936c-7417-4381-bc92-28445d455549');

INSERT INTO public."AspNetUsers" 
("Id", "LastLoginTime", "RegistrationDate", "LastLockedDate", "ForceChangeOfPassword", 
"LastDatePasswordWasChanged", "Lastname", "Othernames", "Status", "Company", "Department", 
"Email", "EmailConfirmed", "PasswordHash", "SecurityStamp", "PhoneNumber", 
"PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEndDateUtc", "LockoutEnabled", 
"AccessFailedCount", "UserName", "IsEmployee") 
VALUES 
('0df04be7-9d2e-4d01-a908-188f5dae92c4', NULL, NULL, NULL, NULL, NULL, 'Ibhade', 'Odigie', 1, NULL, NULL, 
'ebi.abaje@gmail.com', 0, 
'AJnZrR1Szru7gB6z1enwcTdtqy0OjKhjrI7mH2AgFWT1nxw01Wk+8aKcqYb6XUEgWA==', 
'08782ce7-4cbd-4041-aa4b-5b4a50867182', NULL, 0, 0, NULL, 0, 0, 
'bright.nemah@flexoilservices.com', 0);
