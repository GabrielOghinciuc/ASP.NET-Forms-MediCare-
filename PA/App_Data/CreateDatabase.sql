-- ============================================================================
-- Script SQL Server: Baza de date pentru Sistemul de Gestiune Clinica Medicala
-- Contine: 5 tabele relationale, constrangeri PK/FK/UNIQUE/CHECK,
--          4 proceduri stocate (Stored Procedures) si date initiale de test.
-- ============================================================================

IF OBJECT_ID('dbo.Programari', 'U') IS NOT NULL DROP TABLE dbo.Programari;
IF OBJECT_ID('dbo.Medici', 'U') IS NOT NULL DROP TABLE dbo.Medici;
IF OBJECT_ID('dbo.Pacienti', 'U') IS NOT NULL DROP TABLE dbo.Pacienti;
IF OBJECT_ID('dbo.Specializari', 'U') IS NOT NULL DROP TABLE dbo.Specializari;
IF OBJECT_ID('dbo.Utilizatori', 'U') IS NOT NULL DROP TABLE dbo.Utilizatori;
GO

-- 1. Tabela Specializari
CREATE TABLE dbo.Specializari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nume NVARCHAR(100) NOT NULL UNIQUE,
    Descriere NVARCHAR(300) NULL,
    TarifStandard DECIMAL(10,2) NOT NULL CHECK (TarifStandard > 0),
    LocatieCabinet NVARCHAR(120) NOT NULL
);
GO

-- 2. Tabela Medici
CREATE TABLE dbo.Medici (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NumeComplet NVARCHAR(120) NOT NULL,
    SpecializareId INT NOT NULL,
    Email NVARCHAR(120) NOT NULL UNIQUE,
    Telefon NVARCHAR(20) NOT NULL,
    GradProfesional NVARCHAR(60) NOT NULL,
    Activ BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Medici_Specializari FOREIGN KEY (SpecializareId)
        REFERENCES dbo.Specializari(Id)
);
GO

-- 3. Tabela Pacienti
CREATE TABLE dbo.Pacienti (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NumeComplet NVARCHAR(120) NOT NULL,
    CNP CHAR(13) NOT NULL UNIQUE,
    Email NVARCHAR(120) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    DataNasterii DATE NOT NULL,
    Oras NVARCHAR(80) NOT NULL,
    Adresa NVARCHAR(200) NOT NULL,
    Latitudine FLOAT NOT NULL DEFAULT 44.4268,
    Longitudine FLOAT NOT NULL DEFAULT 26.1025
);
GO

-- 4. Tabela Programari
CREATE TABLE dbo.Programari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PacientId INT NOT NULL,
    MedicId INT NOT NULL,
    DataOra DATETIME NOT NULL,
    Status NVARCHAR(30) NOT NULL CHECK (Status IN (N'Programata', N'Finalizata', N'Anulata')),
    CostTotal DECIMAL(10,2) NOT NULL CHECK (CostTotal >= 0),
    Observatii NVARCHAR(400) NULL,
    DataCrearii DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Programari_Pacienti FOREIGN KEY (PacientId)
        REFERENCES dbo.Pacienti(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Programari_Medici FOREIGN KEY (MedicId)
        REFERENCES dbo.Medici(Id)
);
GO

-- 5. Tabela Utilizatori (pentru controlul asp:Login)
CREATE TABLE dbo.Utilizatori (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NumeUtilizator NVARCHAR(50) NOT NULL UNIQUE,
    Parola NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(40) NOT NULL,
    NumeComplet NVARCHAR(120) NOT NULL,
    Email NVARCHAR(120) NOT NULL
);
GO

-- ============================================================================
-- Proceduri stocate (Stored Procedures)
-- ============================================================================

IF OBJECT_ID('dbo.sp_AdaugaProgramare', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_AdaugaProgramare;
GO
CREATE PROCEDURE dbo.sp_AdaugaProgramare
    @PacientId INT,
    @MedicId INT,
    @DataOra DATETIME,
    @Observatii NVARCHAR(400),
    @DiscountProcent DECIMAL(5,2) = 0,
    @ProgramareIdNou INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TarifBase DECIMAL(10,2);

    SELECT @TarifBase = s.TarifStandard
    FROM dbo.Medici m
    INNER JOIN dbo.Specializari s ON m.SpecializareId = s.Id
    WHERE m.Id = @MedicId;

    IF @TarifBase IS NULL
    BEGIN
        RAISERROR(N'Medicul selectat nu exista sau nu are specializare valida.', 16, 1);
        RETURN;
    END

    DECLARE @CostFinal DECIMAL(10,2);
    SET @CostFinal = ROUND(@TarifBase * (1.0 - (@DiscountProcent / 100.0)), 2);

    INSERT INTO dbo.Programari (PacientId, MedicId, DataOra, Status, CostTotal, Observatii)
    VALUES (@PacientId, @MedicId, @DataOra, N'Programata', @CostFinal, @Observatii);

    SET @ProgramareIdNou = SCOPE_IDENTITY();
END
GO

IF OBJECT_ID('dbo.sp_StatisticiPeSpecializare', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_StatisticiPeSpecializare;
GO
CREATE PROCEDURE dbo.sp_StatisticiPeSpecializare
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id AS SpecializareId,
        s.Nume AS Specializare,
        COUNT(p.Id) AS NumarProgramari,
        ISNULL(SUM(CASE WHEN p.Status <> N'Anulata' THEN p.CostTotal ELSE 0 END), 0) AS VenitTotal,
        ISNULL(AVG(CASE WHEN p.Status <> N'Anulata' THEN p.CostTotal END), 0) AS TarifMediu
    FROM dbo.Specializari s
    LEFT JOIN dbo.Medici m ON m.SpecializareId = s.Id
    LEFT JOIN dbo.Programari p ON p.MedicId = m.Id
    GROUP BY s.Id, s.Nume
    ORDER BY VenitTotal DESC, NumarProgramari DESC;
END
GO

IF OBJECT_ID('dbo.sp_RaportProgramari', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_RaportProgramari;
GO
CREATE PROCEDURE dbo.sp_RaportProgramari
    @SpecializareId INT = NULL,
    @Status NVARCHAR(30) = NULL,
    @DataStart DATETIME = NULL,
    @DataEnd DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        pr.Id AS ProgramareId,
        pr.DataOra,
        pa.NumeComplet AS Pacient,
        pa.CNP,
        pa.Telefon AS TelefonPacient,
        pa.Oras,
        m.NumeComplet AS Medic,
        m.GradProfesional,
        s.Nume AS Specializare,
        s.LocatieCabinet,
        pr.Status,
        pr.CostTotal,
        pr.Observatii
    FROM dbo.Programari pr
    INNER JOIN dbo.Pacienti pa ON pr.PacientId = pa.Id
    INNER JOIN dbo.Medici m ON pr.MedicId = m.Id
    INNER JOIN dbo.Specializari s ON m.SpecializareId = s.Id
    WHERE (@SpecializareId IS NULL OR s.Id = @SpecializareId)
      AND (@Status IS NULL OR @Status = N'' OR pr.Status = @Status)
      AND (@DataStart IS NULL OR pr.DataOra >= @DataStart)
      AND (@DataEnd IS NULL OR pr.DataOra <= @DataEnd)
    ORDER BY pr.DataOra DESC;
END
GO

IF OBJECT_ID('dbo.sp_AutentificareUtilizator', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_AutentificareUtilizator;
GO
CREATE PROCEDURE dbo.sp_AutentificareUtilizator
    @NumeUtilizator NVARCHAR(50),
    @Parola NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, NumeUtilizator, Rol, NumeComplet, Email
    FROM dbo.Utilizatori
    WHERE NumeUtilizator = @NumeUtilizator AND Parola = @Parola;
END
GO

-- ============================================================================
-- Date initiale (Seed Data)
-- ============================================================================

INSERT INTO dbo.Utilizatori (NumeUtilizator, Parola, Rol, NumeComplet, Email) VALUES
(N'admin', N'admin123', N'Administrator', N'Elena Ionescu (Admin)', N'admin@medicare.ro'),
(N'doctor', N'doctor123', N'Medic', N'Dr. Andrei Popescu', N'andrei.popescu@medicare.ro'),
(N'receptie', N'receptie123', N'Receptie', N'Maria Dumitrescu', N'receptie@medicare.ro');

INSERT INTO dbo.Specializari (Nume, Descriere, TarifStandard, LocatieCabinet) VALUES
(N'Cardiologie', N'Consultatii cardiologice, EKG si ecocardiografie', 320.00, N'Etaj 1, Cabinet 104 - Bucuresti'),
(N'Dermatologie', N'Dermatoscopie digitala si tratamente cutanate', 240.00, N'Etaj 2, Cabinet 202 - Bucuresti'),
(N'Ortopedie', N'Evaluare aparat locomotor si recuperare', 280.00, N'Parter, Cabinet 005 - Bucuresti'),
(N'Pediatrie', N'Monitorizare dezvoltare si consultatii copii', 210.00, N'Etaj 1, Cabinet 108 - Bucuresti'),
(N'Neurologie', N'Diagnostic si tratament afectiuni neurologice', 350.00, N'Etaj 3, Cabinet 301 - Bucuresti');

INSERT INTO dbo.Medici (NumeComplet, SpecializareId, Email, Telefon, GradProfesional, Activ) VALUES
(N'Dr. Andrei Popescu', 1, N'andrei.popescu@medicare.ro', N'0722100201', N'Medic Primar', 1),
(N'Dr. Ioana Marinescu', 2, N'ioana.marinescu@medicare.ro', N'0723200302', N'Medic Specialist', 1),
(N'Dr. Vlad Georgescu', 3, N'vlad.georgescu@medicare.ro', N'0744300403', N'Medic Primar', 1),
(N'Dr. Cristina Vasilescu', 4, N'cristina.vasilescu@medicare.ro', N'0755400504', N'Medic Specialist', 1),
(N'Dr. Mihai Stoica', 5, N'mihai.stoica@medicare.ro', N'0766500605', N'Conferentiar Univ. Dr.', 1),
(N'Dr. Raluca Stan', 1, N'raluca.stan@medicare.ro', N'0733600706', N'Medic Specialist', 1);

INSERT INTO dbo.Pacienti (NumeComplet, CNP, Email, Telefon, DataNasterii, Oras, Adresa, Latitudine, Longitudine) VALUES
(N'Ionut Radu', N'1890512400123', N'ionut.radu@gmail.com', N'0721456789', '1989-05-12', N'Bucuresti', N'Bd. Unirii nr. 45, Sector 3', 44.4268, 26.1025),
(N'Elena Munteanu', N'2920821400456', N'elena.munteanu@yahoo.com', N'0745987654', '1992-08-21', N'Cluj-Napoca', N'Str. Memorandumului nr. 18', 46.7712, 23.6236),
(N'George Dinu', N'1751103400789', N'george.dinu@outlook.com', N'0733112233', '1975-11-03', N'Timisoara', N'Bd. Revolutiei nr. 12', 45.7489, 21.2087),
(N'Ana-Maria Lazar', N'2980314400234', N'ana.lazar@gmail.com', N'0752334455', '1998-03-14', N'Iasi', N'Str. Lapusneanu nr. 7', 47.1585, 27.6014),
(N'Cristian Toma', N'1820719400567', N'cristian.toma@medmail.ro', N'0766778899', '1982-07-19', N'Brasov', N'Str. Republicii nr. 33', 45.6427, 25.5887),
(N'Sofia Neagu', N'6180402400890', N'parinti.neagu@gmail.com', N'0728554433', '2018-04-02', N'Constanta', N'Bd. Mamaia nr. 112', 44.1598, 28.6348);

INSERT INTO dbo.Programari (PacientId, MedicId, DataOra, Status, CostTotal, Observatii) VALUES
(1, 1, DATEADD(DAY, -10, GETDATE()), N'Finalizata', 320.00, N'Control periodic tensiune arteriala si EKG'),
(2, 2, DATEADD(DAY, -7, GETDATE()), N'Finalizata', 240.00, N'Evaluare dermatoscopica anuala'),
(3, 3, DATEADD(DAY, -5, GETDATE()), N'Finalizata', 280.00, N'Consultatie genunchi drept post-efort'),
(4, 5, DATEADD(DAY, -2, GETDATE()), N'Finalizata', 350.00, N'Evaluare migrene recurente'),
(6, 4, DATEADD(DAY, -1, GETDATE()), N'Finalizata', 210.00, N'Control pediatric anual'),
(5, 6, DATEADD(DAY, 2, GETDATE()), N'Programata', 288.00, N'Programare cu 10% discount abonat'),
(1, 3, DATEADD(DAY, 4, GETDATE()), N'Programata', 280.00, N'Evaluare coloana cervicala'),
(2, 1, DATEADD(DAY, 6, GETDATE()), N'Programata', 320.00, N'Ecocardiografie de control'),
(3, 5, DATEADD(DAY, -3, GETDATE()), N'Anulata', 350.00, N'Anulata de pacient din motive personale'),
(4, 2, DATEADD(DAY, 8, GETDATE()), N'Programata', 240.00, N'Consultatie alergologie cutanata');
GO
