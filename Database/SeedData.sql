USE LegacyHRDb;
GO

INSERT INTO Departments (Name, Code, Description, ManagerId, ParentDepartmentId, IsActive)
VALUES
('Human Resources', 'HR', 'Core HR operations and employee relations', NULL, NULL, 1),
('Finance', 'FIN', 'Payroll, accounting, and budget management', NULL, NULL, 1),
('Information Technology', 'IT', 'Infrastructure, support, and application services', NULL, NULL, 1),
('Operations', 'OPS', 'Facilities and business operations', NULL, NULL, 1),
('Recruiting', 'REC', 'Talent acquisition and onboarding', NULL, 1, 1);
GO

INSERT INTO Employees (FirstName, LastName, Email, Phone, HireDate, DepartmentId, Position, Salary, IsActive, ManagerId, PhotoPath, CreatedBy, CreatedAt, ModifiedAt)
VALUES
('Alicia', 'Morgan', 'alicia.morgan@legacyhr.local', '555-1001', '2018-01-15', 1, 'HR Director', 98000, 1, NULL, '~/Images/alicia.jpg', 'seed', GETDATE(), GETDATE()),
('Brian', 'Cole', 'brian.cole@legacyhr.local', '555-1002', '2019-03-10', 1, 'HR Generalist', 65000, 1, 1, '~/Images/brian.jpg', 'seed', GETDATE(), GETDATE()),
('Claire', 'Singh', 'claire.singh@legacyhr.local', '555-1003', '2020-07-01', 1, 'Benefits Specialist', 62000, 1, 1, '~/Images/claire.jpg', 'seed', GETDATE(), GETDATE()),
('David', 'Nguyen', 'david.nguyen@legacyhr.local', '555-1004', '2017-02-20', 2, 'Finance Manager', 102000, 1, NULL, '~/Images/david.jpg', 'seed', GETDATE(), GETDATE()),
('Emma', 'Rossi', 'emma.rossi@legacyhr.local', '555-1005', '2021-09-08', 2, 'Payroll Analyst', 61000, 1, 4, '~/Images/emma.jpg', 'seed', GETDATE(), GETDATE()),
('Frank', 'Diaz', 'frank.diaz@legacyhr.local', '555-1006', '2016-06-11', 3, 'IT Manager', 108000, 1, NULL, '~/Images/frank.jpg', 'seed', GETDATE(), GETDATE()),
('Grace', 'Lee', 'grace.lee@legacyhr.local', '555-1007', '2022-04-04', 3, 'Systems Administrator', 76000, 1, 6, '~/Images/grace.jpg', 'seed', GETDATE(), GETDATE()),
('Henry', 'Walker', 'henry.walker@legacyhr.local', '555-1008', '2023-01-12', 3, 'Support Engineer', 58000, 1, 6, '~/Images/henry.jpg', 'seed', GETDATE(), GETDATE()),
('Isabella', 'Martin', 'isabella.martin@legacyhr.local', '555-1009', '2018-11-19', 4, 'Operations Manager', 92000, 1, NULL, '~/Images/isabella.jpg', 'seed', GETDATE(), GETDATE()),
('Jack', 'Turner', 'jack.turner@legacyhr.local', '555-1010', '2021-03-03', 4, 'Facilities Coordinator', 54000, 1, 9, '~/Images/jack.jpg', 'seed', GETDATE(), GETDATE()),
('Karen', 'Bennett', 'karen.bennett@legacyhr.local', '555-1011', '2019-05-22', 5, 'Recruiting Lead', 87000, 1, 1, '~/Images/karen.jpg', 'seed', GETDATE(), GETDATE()),
('Liam', 'Patel', 'liam.patel@legacyhr.local', '555-1012', '2022-08-29', 5, 'Recruiter', 56000, 1, 11, '~/Images/liam.jpg', 'seed', GETDATE(), GETDATE()),
('Maya', 'Brooks', 'maya.brooks@legacyhr.local', '555-1013', '2020-10-14', 2, 'Accountant', 68000, 1, 4, '~/Images/maya.jpg', 'seed', GETDATE(), GETDATE()),
('Noah', 'Carter', 'noah.carter@legacyhr.local', '555-1014', '2017-12-01', 4, 'Business Analyst', 71000, 1, 9, '~/Images/noah.jpg', 'seed', GETDATE(), GETDATE()),
('Olivia', 'Scott', 'olivia.scott@legacyhr.local', '555-1015', '2023-06-05', 1, 'HR Coordinator', 50000, 1, 1, '~/Images/olivia.jpg', 'seed', GETDATE(), GETDATE());
GO

UPDATE Departments SET ManagerId = 1 WHERE Id = 1;
UPDATE Departments SET ManagerId = 4 WHERE Id = 2;
UPDATE Departments SET ManagerId = 6 WHERE Id = 3;
UPDATE Departments SET ManagerId = 9 WHERE Id = 4;
UPDATE Departments SET ManagerId = 11 WHERE Id = 5;
GO

INSERT INTO LeaveTypes (Name, MaxDaysPerYear, RequiresApproval)
VALUES
('Vacation', 20, 1),
('Sick Leave', 10, 1),
('Personal Leave', 5, 0);
GO

INSERT INTO LeaveRequests (EmployeeId, LeaveTypeId, StartDate, EndDate, Days, Status, Reason, ApprovedById, ApprovedAt, CreatedAt, AttachmentData)
VALUES
(2, 1, '2024-01-15', '2024-01-19', 5, 'Approved', 'Family vacation', 1, GETDATE(), GETDATE(), 0x01),
(3, 2, '2024-02-12', '2024-02-13', 2, 'Approved', 'Medical appointment', 1, GETDATE(), GETDATE(), 0x02),
(5, 1, '2024-03-04', '2024-03-08', 5, 'Rejected', 'Travel plans', 4, GETDATE(), GETDATE(), 0x03),
(7, 2, '2024-03-18', '2024-03-20', 3, 'Approved', 'Flu recovery', 6, GETDATE(), GETDATE(), 0x04),
(8, 3, '2024-04-11', '2024-04-11', 1, 'Pending', 'Personal errand', NULL, NULL, GETDATE(), 0x05),
(10, 1, '2024-05-20', '2024-05-24', 5, 'Pending', 'Family event', NULL, NULL, GETDATE(), 0x06),
(12, 1, '2024-06-10', '2024-06-14', 5, 'Approved', 'Summer holiday', 11, GETDATE(), GETDATE(), 0x07),
(13, 2, '2024-07-01', '2024-07-02', 2, 'Approved', 'Doctor visit', 4, GETDATE(), GETDATE(), 0x08),
(14, 3, '2024-08-09', '2024-08-09', 1, 'Pending', 'Moving day', NULL, NULL, GETDATE(), 0x09),
(15, 1, '2024-09-16', '2024-09-18', 3, 'Rejected', 'Extended weekend', 1, GETDATE(), GETDATE(), 0x0A);
GO

INSERT INTO Documents (EmployeeId, FileName, ContentType, FileSize, Data, UploadedAt, UploadedBy)
VALUES
(2, 'policy_acknowledgement.pdf', 'application/pdf', 1024, 0x25504446, GETDATE(), 'admin'),
(7, 'vpn_setup.doc', 'application/msword', 2048, 0xD0CF11E0, GETDATE(), 'admin');
GO

INSERT INTO AuditLog (EntityType, EntityId, Action, OldValues, NewValues, UserId, Timestamp)
VALUES
('Employee', 2, 'Update', '{{"Position":"HR Assistant"}}', '{{"Position":"HR Generalist"}}', 'admin', GETDATE()),
('LeaveRequest', 5, 'Create', NULL, '{{"Status":"Pending"}}', 'admin', GETDATE());
GO

INSERT INTO Users (UserName, DisplayName, PasswordHash, RoleName, DepartmentId, IsActive)
VALUES
('admin', 'System Administrator', '5C06EB3D5A05A19F49476D694CA81A36344660E9D5B98E3D6A6630F31C2422E7', 'Administrator', 1, 1),
('hrmanager', 'Alicia Morgan', '49920BD0F3D5C668BD537B68F8EA5BAFE4D060E0EC2BF17DB21023D7C72A68DD', 'Manager', 1, 1);
GO
