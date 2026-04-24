


-- =============================
-- DEPARTMENT
-- =============================
CREATE TABLE Departments (
    DepartmentId INT IDENTITY PRIMARY KEY,
    DepartmentName VARCHAR(100) NOT NULL
);

INSERT INTO Departments (DepartmentName)
VALUES ('HR'), ('IT'), ('Finance'), ('Admin');


-- =============================
-- DESIGNATION
-- =============================
CREATE TABLE Designations (
    DesignationId INT IDENTITY PRIMARY KEY,
    DesignationName VARCHAR(100) NOT NULL
);

INSERT INTO Designations (DesignationName)
VALUES ('Manager'), ('Developer'), ('Accountant'), ('HR Executive');


-- =============================
-- EMPLOYEE
-- =============================
CREATE TABLE Employees (
    EmployeeId INT IDENTITY PRIMARY KEY,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100),
    Email VARCHAR(150),
    Mobile VARCHAR(20),
    DepartmentId INT,
    DesignationId INT,
    JoiningDate DATE,
    Salary DECIMAL(18,2),
    Status BIT DEFAULT 1,

    FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId),
    FOREIGN KEY (DesignationId) REFERENCES Designations(DesignationId)
);


-- =============================
-- ATTENDANCE
-- =============================
CREATE TABLE Attendance (
    AttendanceId INT IDENTITY PRIMARY KEY,
    EmployeeId INT NOT NULL,
    Date DATE NOT NULL,
    InTime TIME,
    OutTime TIME,
    Status VARCHAR(20), -- Present / Absent / HalfDay

    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);


-- =============================
-- LEAVE TYPES
-- =============================
CREATE TABLE LeaveTypes (
    LeaveTypeId INT IDENTITY PRIMARY KEY,
    LeaveName VARCHAR(50), -- CL, SL, PL
    MaxDays INT
);

INSERT INTO LeaveTypes (LeaveName, MaxDays)
VALUES ('CL', 12), ('SL', 10), ('PL', 18);


-- =============================
-- LEAVE ALLOCATION (ASSIGNED)
-- =============================
CREATE TABLE LeaveAllocations (
    AllocationId INT IDENTITY PRIMARY KEY,
    EmployeeId INT NOT NULL,
    LeaveTypeId INT NOT NULL,
    TotalLeaves INT NOT NULL,
    UsedLeaves INT DEFAULT 0,
    Year INT NOT NULL,

    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
    FOREIGN KEY (LeaveTypeId) REFERENCES LeaveTypes(LeaveTypeId)
);


-- =============================
-- LEAVE REQUESTS
-- =============================
CREATE TABLE LeaveRequests (
    LeaveId INT IDENTITY PRIMARY KEY,
    EmployeeId INT NOT NULL,
    LeaveTypeId INT NOT NULL,
    FromDate DATE NOT NULL,
    ToDate DATE NOT NULL,
    TotalDays INT,
    Status VARCHAR(20) DEFAULT 'Pending', -- Pending/Approved/Rejected

    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
    FOREIGN KEY (LeaveTypeId) REFERENCES LeaveTypes(LeaveTypeId)
);


-- =============================
-- PAYROLL
-- =============================
CREATE TABLE Payroll (
    PayrollId INT IDENTITY PRIMARY KEY,
    EmployeeId INT NOT NULL,
    Month INT NOT NULL,
    Year INT NOT NULL,
    Basic DECIMAL(18,2),
    HRA DECIMAL(18,2),
    Deductions DECIMAL(18,2),

    NetSalary AS (Basic + HRA - Deductions),

    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);


-- =============================
-- USERS (LOGIN)
-- =============================
CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    Username VARCHAR(50) UNIQUE,
    Password VARCHAR(100),
    Role VARCHAR(20) -- Admin / HR / Employee
);

INSERT INTO Users (Username, Password, Role)
VALUES 
('admin', '123', 'Admin'),
('hr', '123', 'HR');


-- =============================
-- SAMPLE EMPLOYEE DATA
-- =============================
INSERT INTO Employees 
(FirstName, LastName, Email, Mobile, DepartmentId, DesignationId, JoiningDate, Salary)
VALUES
('Sachin', 'Mahore', 'sachin@test.com', '9999999999', 2, 2, '2024-01-01', 50000),
('Amit', 'Sharma', 'amit@test.com', '8888888888', 1, 1, '2023-06-15', 60000);


-- =============================
-- SAMPLE LEAVE ALLOCATION
-- =============================
INSERT INTO LeaveAllocations (EmployeeId, LeaveTypeId, TotalLeaves, UsedLeaves, Year)
VALUES
(1, 1, 12, 2, 2026),
(1, 2, 10, 1, 2026),
(2, 1, 12, 0, 2026);


-- =============================
-- INDEXES (PERFORMANCE)
-- =============================
CREATE INDEX IX_Employee_Department ON Employees(DepartmentId);
CREATE INDEX IX_Attendance_EmployeeDate ON Attendance(EmployeeId, Date);
CREATE INDEX IX_Leave_Employee ON LeaveRequests(EmployeeId);


-- =============================
-- VIEW (EMPLOYEE FULL DETAILS)
-- =============================
CREATE VIEW vwEmployeeDetails AS
SELECT 
    e.EmployeeId,
    e.FirstName + ' ' + e.LastName AS FullName,
    d.DepartmentName,
    des.DesignationName,
    e.Salary
FROM Employees e
LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
LEFT JOIN Designations des ON e.DesignationId = des.DesignationId;


-- =============================
-- VIEW (LEAVE BALANCE)
-- =============================
CREATE VIEW vwLeaveBalance AS
SELECT 
    e.EmployeeId,
    e.FirstName,
    t.LeaveName,
    a.TotalLeaves,
    a.UsedLeaves,
    (a.TotalLeaves - a.UsedLeaves) AS Balance
FROM LeaveAllocations a
JOIN Employees e ON a.EmployeeId = e.EmployeeId
JOIN LeaveTypes t ON a.LeaveTypeId = t.LeaveTypeId;
