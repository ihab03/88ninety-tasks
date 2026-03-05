-- this line creates the database --
CREATE DATABASE University

-- here we are creating the tabels in the database and making connections between them --

CREATE TABLE Users (
 UserId int NOT NULL IDENTITY(1, 1) PRIMARY KEY ,
 UserName VARCHAR(64) NOT NULL,
 FirstName VARCHAR(64) NOT NULL,
 LastName VARCHAR(64) NOT NULL,
 EmailAddress VARCHAR(128) NOT NULL UNIQUE,
 PhoneNumber VARCHAR(16) NOT NULL,
 Role VARCHAR(32) NOT NULL
);


CREATE TABLE Courses (
CourseId INT PRIMARY KEY,
CourseName VARCHAR(100) NOT NULL,
TeacherId INT NULL,
StartDate DateTime NOT NULL,
EndDate DateTime NOT NULL,
SyllabusId INT NULL,
FOREIGN KEY (TeacherId) REFERENCES Users(UserId),
FOREIGN KEY (SyllabusId) REFERENCES Syllabus(SyllabusId)
);


CREATE TABLE Assignments (
AssignmentId INT PRIMARY KEY ,
CourseId INT NOT NULL,
AssignmentTitle VARCHAR(128) NOT NULL,
Description TEXT NULL,
Weight float NOT NULL,
MaxGrade INT NOT NULL,
DueDate DATE NOT NULL,
FOREIGN KEY (CourseId) REFERENCES Courses(CourseId)
);


CREATE TABLE Comments (
CommentId INT PRIMARY KEY,
AssignmentId INT NOT NULL,
CreatedByUserId INT NOT NULL,
CreatedDate DATETIME NOT NULL,
CommentContent TEXT NULL,
FOREIGN KEY (AssignmentId) REFERENCES Assignments(AssignmentId),
FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
);


CREATE TABLE Grades (
GradeId INT PRIMARY KEY,
AssignmentId INT NOT NULL,
StudentId INT NOT NULL,
Grade INT NULL,
FOREIGN KEY (AssignmentId) REFERENCES Assignments(AssignmentId),
FOREIGN KEY (StudentId) REFERENCES Users(UserId)
);

CREATE TABLE Syllabus (
SyllabusId INT PRIMARY KEY,
Description TEXT NULL
);


-- this line inserts data for all the interns into the user's table with Role ‘Student’ --

INSERT INTO Users (UserName,FirstName,LastName,EmailAddress,PhoneNumber,Role)
VALUES
('Ihab.A', 'Ihab', 'Abuwarda', 'Ihababuwardah@gmail.com', '+905355807083', 'Student'),
('Ahmad.A', 'Ahmad', 'Ater', 'AhmadAter@gmail.com', '+905345807023', 'Student'),
('wasem.H', 'Wasem', 'Alhariri', 'wasemH@gmail.com', '+905345677025', 'Student'),
('Abod', 'AbedALrhaman', 'Fateh', 'abedFateh@gmail.com', '+905360685025', 'Student'),
('Ismae.lM', 'Ismael', 'Moussa', 'ismaelMo@gmail.com', '+905345809011', 'Student'),
('Sami.H', 'Sami', 'Hijazi', 'SamiHijazi@gmail.com', '+12403215887', 'Teacher'),
('Feryal.T', 'Feryal', 'Tulimat', 'feryaltulaimat@gmail.com', '+905345592014', 'Teacher');




-- this line inserts data for SQL, C#, Entity Framework, Web API and React Courses --

-- first we're making the syllabus

INSERT INTO Syllabus (SyllabusId, Description) VALUES 
(1, 'Start learning SQL basics'),
(2, 'learn how to write code with C#'),
(3, 'learning Entity Framework to connect the code with the database'),
(4, 'learning WebApi'),
(5, 'learning frontend with React');

SELECT * FROM Syllabus

-- second we're inserting data for the courses tabel 

INSERT INTO Courses (CourseId, CourseName, TeacherId, StartDate, EndDate, SyllabusId)
VALUES
(1, 'SQL', 6, '2026-03-01', '2026-03-03', 1),
(2, 'C#', 6, '2026-03-04', '2026-03-06', 2),
(3, 'Entity Framework', 7, '2026-03-07', '2026-03-09', 3),
(4, 'Web API', 7, '2026-03-10', '2026-03-12', 4),
(5, 'React', 6, '2026-03-13', '2026-03-15', 5);

-- now we're making assigments for each course --

-- for SQL
INSERT INTO Assignments (AssignmentId, CourseId, AssignmentTitle, Weight, MaxGrade, DueDate)
VALUES
(1, 1, 'first task sql', 20, 100, '2026-03-01'),
(2, 1, 'second task sql', 20, 100, '2026-03-02'),    
(3, 1, 'research', 20, 100, '2026-03-05'),
(4, 1, 'Quiz', 20, 100, '2026-03-06'),   
(5, 1, 'Project', 20, 100, '2026-03-06');


-- for C#
INSERT INTO Assignments (AssignmentId, CourseId, AssignmentTitle, Weight, MaxGrade, DueDate)
VALUES
(6, 2, 'first task C#', 20, 100, '2026-03-07'),
(7, 2, 'second task C#', 20, 100, '2026-03-08'),    
(8, 2, 'research', 20, 100, '2026-03-09'),
(9, 2, 'Quiz', 20, 100, '2026-03-10'),   
(10, 2, 'Project', 20, 100, '2026-03-11');


-- for EF
INSERT INTO Assignments (AssignmentId, CourseId, AssignmentTitle, Weight, MaxGrade, DueDate)
VALUES
(11, 3, 'first task EF', 20, 100, '2026-03-11'),
(12, 3, 'second task EF', 20, 100, '2026-03-12'),    
(13, 3, 'research', 20, 100, '2026-03-13'),
(14, 3, 'Quiz', 20, 100, '2026-03-14'),   
(15, 3, 'Project', 20, 100, '2026-03-15');


-- for API
INSERT INTO Assignments (AssignmentId, CourseId, AssignmentTitle, Weight, MaxGrade, DueDate)
VALUES
(16, 4, 'first task API', 20, 100, '2026-03-16'),
(17, 4, 'second task API', 20, 100, '2026-03-17'),    
(18, 4, 'research', 20, 100, '2026-03-18'),
(19, 4, 'Quiz', 20, 100, '2026-03-19'),   
(20, 4, 'Project', 20, 100, '2026-03-20');


--for REACT
INSERT INTO Assignments (AssignmentId, CourseId, AssignmentTitle, Weight, MaxGrade, DueDate)
VALUES
(21, 5, 'first task REACT', 20, 100, '2026-03-21'),
(22, 5, 'second task REACT', 20, 100, '2026-03-22'),    
(23, 5, 'research', 20, 100, '2026-03-23'),
(24, 5, 'Quiz', 20, 100, '2026-03-24'),   
(25, 5, 'Project', 20, 100, '2026-03-25');


-- add rendom comments for random assigments --
INSERT INTO Comments (CommentId, AssignmentId, CreatedByUserId, CreatedDate, CommentContent)
VALUES 
(1, 1, 6, '2026-03-01 12:30:00', 'Greate Work!'),
(2, 1, 6, '2026-03-01 11:20:00', 'you forgot about one of the requirments'),
(3, 2, 7, '2026-03-03 12:05:00', 'you missed a semicolon'),
(4, 2, 7, '2026-03-03 11:15:00', 'Nice Job'),
(5, 3, 7, '2026-03-05 15:45:00', 'Remember to test your code before making a pull request'),
(6, 3, 6, '2026-03-05 08:30:00', 'you have to make sure the DBcontext is working'),
(7, 4, 7, '2026-03-06 12:00:00', 'Nice clean code!'),
(8, 5, 6, '2026-03-07 14:23:00', 'the research is not clear'),
(9, 5, 6, '2026-03-07 15:15:00', 'The deadline is 11:59 PM'),
(10, 5, 7, '2026-03-08 19:17:00', 'the code is incorrect');


-- INSERT random grades for all students for every assignment --

INSERT INTO Grades (GradeId, AssignmentId, StudentId, Grade)
SELECT 
    ROW_NUMBER() OVER(ORDER BY A.AssignmentId, U.UserId) + 1000, 
    A.AssignmentId, 
    U.UserId, 
    -- here is the genorator
    CAST(RAND(CHECKSUM(NEWID())) * 100 + 1 AS INT)
FROM Assignments A
CROSS JOIN Users U
WHERE U.Role = 'Student';


--SELECT query to list all courses.--

SELECT * FROM Courses

-- SELECT query to find all assignments for a specific course --

SELECT * FROM Assignments
WHERE CourseId = 1;

-- find all students (users with the role 'Student') --


SELECT * FROM Users
WHERE Role = 'STUDENT';

-- UPDATE statement to change a student's role --
UPDATE Users
SET Role = 'Teacher'
WHERE UserName = 'Ihab.A';

SELECT * FROM Users 
WHERE UserName = 'Ihab.A'; 

-- DELETE statement to remove a specific comment --
DELETE FROM Comments
WHERE CommentId = 7;


-- list all students along with their grades for a specific course --
SELECT 
    U.FirstName + ' ' + U.LastName AS StudentName,
    A.AssignmentTitle,
    G.Grade,
    A.MaxGrade,
    C.CourseName
FROM Users U
JOIN Grades G ON U.UserId = G.StudentId
JOIN Assignments A ON G.AssignmentId = A.AssignmentId
JOIN Courses C ON A.CourseId = C.CourseId
WHERE C.CourseName = 'SQL'  -- to choose the course you want 
AND U.Role = 'Student'     
ORDER BY StudentName, A.DueDate;


-- calculate the average grade for each course --

SELECT 
    C.CourseName, 
    AVG(CAST(G.Grade AS FLOAT)) AS AverageGrade
FROM Courses C
JOIN Assignments A ON C.CourseId = A.CourseId
JOIN Grades G ON A.AssignmentId = G.AssignmentId
GROUP BY C.CourseName;


-- list all courses with their respective syllabuses. --
SELECT 
    C.CourseName, 
    S.Description AS SyllabusDescription
FROM Courses C
INNER JOIN Syllabus S ON C.SyllabusId = S.SyllabusId;

-- find all comments for a specific course --

SELECT 
    CO.CourseName,
    A.AssignmentTitle,
    U.FirstName + ' ' + U.LastName AS CommentAuthor,
    C.CommentContent,
    C.CreatedDate
FROM Comments C
JOIN Assignments A ON C.AssignmentId = A.AssignmentId
JOIN Courses CO ON A.CourseId = CO.CourseId
JOIN Users U ON C.CreatedByUserId = U.UserId
WHERE CO.CourseName = 'SQL';

-- stored procedure to add a new student --

CREATE PROCEDURE AddNewStudent
    @UserName VARCHAR(64),
    @FirstName VARCHAR(64),
    @LastName VARCHAR(64),
    @EmailAddress VARCHAR(128),
    @PhoneNumber VARCHAR(16)
AS
BEGIN 
    INSERT INTO Users (UserName, FirstName, LastName, EmailAddress, PhoneNumber, Role)
    VALUES (@UserName, @FirstName, @LastName, @EmailAddress, @PhoneNumber, 'Student');
    PRINT 'NEW STUDENT ADDED';
END;

EXEC AddNewStudent
    @UserName = 'khaled.S', 
    @FirstName = 'Khaled', 
    @LastName = 'sambosa', 
    @EmailAddress = 'khaledSambosa@gmail.com', 
    @PhoneNumber = '+905364563542';

SELECT * FROM Users


-- procedure to add a new Assignment --

CREATE PROCEDURE AddAssignment
    @AssignmentId INT,
    @CourseId INT,
    @Title VARCHAR(128),
    @Description TEXT,
    @Weight FLOAT,
    @MaxGrade INT,
    @DueDate DATE
AS
BEGIN
    DECLARE @CurrentWeight FLOAT;
    SELECT @CurrentWeight = ISNULL(SUM(Weight), 0) 
    FROM Assignments 
    WHERE CourseId = @CourseId;

    IF (@CurrentWeight + @Weight > 100)
    BEGIN
        
        PRINT 'Maximum weight allowed is 100%';
    END

    ELSE
    BEGIN
        INSERT INTO Assignments (AssignmentId, CourseId, AssignmentTitle, Description, Weight, MaxGrade, DueDate)
        VALUES (@AssignmentId, @CourseId, @Title, @Description, @Weight, @MaxGrade, @DueDate);
        
        PRINT 'Assignment added successfully. Current total weight: ' + 
               CAST((@CurrentWeight + @Weight) AS VARCHAR) + '%';
    END
END;

SELECT * FROM Assignments


EXEC AddAssignment 
6, 1, 'Final Exam', 'test', 20, 100, '2026-03-07';


-- function to calculate the Student Grade in a Course --

CREATE FUNCTION GetGrade (@StudentId INT, @CourseId INT)
RETURNS CHAR(1)
AS
BEGIN
    DECLARE @AvgScore INT;
    DECLARE @Letter CHAR(1);
    SELECT @AvgScore = AVG(G.Grade)
    FROM Grades G
    JOIN Assignments A ON G.AssignmentId = A.AssignmentId
    WHERE G.StudentId = @StudentId AND A.CourseId = @CourseId;

    IF (@AvgScore >= 90) SET @Letter = 'A';
    ELSE IF (@AvgScore >= 75) SET @Letter = 'B';
    ELSE IF (@AvgScore >= 65) SET @Letter = 'C';
    ELSE IF (@AvgScore >= 50) SET @Letter = 'D';
    ELSE SET @Letter = 'F';

    IF (@AvgScore IS NULL) SET @Letter = 'N';

    RETURN @Letter;
END;


SELECT 
    U.FirstName + ' ' + U.LastName AS Student,
    C.CourseName,
    dbo.GetGrade(U.UserId, C.CourseId) AS LetterGrade
FROM Users U
CROSS JOIN Courses C
WHERE U.Role = 'Student';


-- function to calculate the GPA of a student --

CREATE FUNCTION GetGPA (@StudentId INT)
RETURNS FLOAT
AS
BEGIN
DECLARE @AverageGrade FLOAT;
SELECT @AverageGrade = AVG(CAST(Grade AS FLOAT))
    FROM Grades
    WHERE StudentId = @StudentId;
    RETURN (@AverageGrade / 100) * 4;
END;

SELECT 
    FirstName, 
    LastName, 
    dbo.GetGPA(UserId) AS GPA
FROM Users
WHERE Role = 'Student';

