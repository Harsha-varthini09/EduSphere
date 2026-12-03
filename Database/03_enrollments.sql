USE EduSphereDb;
GO
IF OBJECT_ID('dbo.Enrollments','U') IS NULL
BEGIN
 CREATE TABLE dbo.Enrollments (
 StudentId INT NOT NULL REFERENCES dbo.Users(Id),
 CourseId INT NOT NULL REFERENCES dbo.Courses(Id) ON DELETE CASCADE,
 EnrolledAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
 CONSTRAINT PK_Enrollments PRIMARY KEY(StudentId,CourseId));
 CREATE INDEX IX_Enrollments_CourseId ON dbo.Enrollments(CourseId);
END;
GO
