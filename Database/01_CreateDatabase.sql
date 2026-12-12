USE master;
GO
IF DB_ID(N'HotelManagementDB') IS NULL
    CREATE DATABASE HotelManagementDB;
GO
USE HotelManagementDB;
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
        THROW 50000, N'La base contient deja des tables. Installation annulee.', 1;

 CREATE TABLE dbo.Personne (
        idPersonne INT IDENTITY PRIMARY KEY,
        nom NVARCHAR(100) NOT NULL,
        prenom NVARCHAR(100) NOT NULL,
        email NVARCHAR(255) NOT NULL UNIQUE,
        telephone NVARCHAR(30) NULL,
        passwordHash VARCHAR(255) NOT NULL,
        role VARCHAR(20) NOT NULL CHECK (role IN ('Admin','Employe','Client')),
        actif BIT NOT NULL DEFAULT 1
    );
    CREATE TABLE dbo.Client (
        idClient INT PRIMARY KEY REFERENCES dbo.Personne(idPersonne),
        adresse NVARCHAR(255) NULL
    );
    CREATE TABLE dbo.Employe (
        idEmploye INT PRIMARY KEY REFERENCES dbo.Personne(idPersonne),
        fonction NVARCHAR(100) NOT NULL
    );
    CREATE TABLE dbo.TypeChambre (
        idType INT IDENTITY PRIMARY KEY,
        nom NVARCHAR(100) NOT NULL UNIQUE,
        description NVARCHAR(1000) NULL,
        tarifNuit DECIMAL(10,2) NOT NULL CHECK (tarifNuit >= 0),
        capacite INT NOT NULL CHECK (capacite > 0),
        image NVARCHAR(500) NULL
    );
    CREATE TABLE dbo.Chambre (
        idChambre INT IDENTITY PRIMARY KEY,
        numero NVARCHAR(20) NOT NULL UNIQUE,
        idType INT NOT NULL REFERENCES dbo.TypeChambre(idType),
        etat VARCHAR(20) NOT NULL DEFAULT 'Active' CHECK (etat IN ('Active','Maintenance'))
    );
    CREATE TABLE dbo.Reservation (
        idReservation INT IDENTITY PRIMARY KEY,
        reference VARCHAR(50) NOT NULL UNIQUE,
        idClient INT NOT NULL REFERENCES dbo.Client(idClient),
        idChambre INT NOT NULL REFERENCES dbo.Chambre(idChambre),
        dateArrivee DATE NOT NULL,
        dateDepart DATE NOT NULL,
        nbPersonnes INT NOT NULL CHECK (nbPersonnes > 0),
        tarifNuit DECIMAL(10,2) NOT NULL CHECK (tarifNuit >= 0),
        montantTotal DECIMAL(12,2) NOT NULL CHECK (montantTotal >= 0),
        statut VARCHAR(20) NOT NULL DEFAULT 'Confirmee' CHECK (statut IN ('En attente','Confirmee','En cours','Terminee','Annulee')),
        dateCreation DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CHECK (dateDepart > dateArrivee)
    );
    CREATE INDEX IX_Reservation_Chambre_Dates ON dbo.Reservation(idChambre,dateArrivee,dateDepart) INCLUDE(statut);
    CREATE INDEX IX_Reservation_Client ON dbo.Reservation(idClient);
    CREATE TABLE dbo.Paiement (
        idPaiement INT IDENTITY PRIMARY KEY,
        idReservation INT NOT NULL REFERENCES dbo.Reservation(idReservation),
        montant DECIMAL(12,2) NOT NULL CHECK (montant > 0),
        modePaiement VARCHAR(20) NOT NULL CHECK (modePaiement IN ('Especes','Carte','Virement')),
        datePaiement DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        statut VARCHAR(20) NOT NULL DEFAULT 'Valide' CHECK (statut IN ('Valide','Annule'))
    );


       CREATE TABLE dbo.Alerte (
        idAlerte INT IDENTITY PRIMARY KEY,
        idReservation INT NULL REFERENCES dbo.Reservation(idReservation),
        message NVARCHAR(500) NOT NULL,
        dateCreation DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        lue BIT NOT NULL DEFAULT 0
    );
    CREATE TABLE dbo.Historique (
        idHistorique INT IDENTITY PRIMARY KEY,
        idPersonne INT NULL REFERENCES dbo.Personne(idPersonne),
        action NVARCHAR(100) NOT NULL,
        details NVARCHAR(1000) NULL,
        dateAction DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );


    -- Mots de passe de demonstration : Admin123! et Client123!
    -- Format PBKDF2-SHA256$iterations$selBase64$hashBase64
    INSERT dbo.Personne(nom,prenom,email,telephone,passwordHash,role)
    VALUES(N'Demo',N'Admin',N'admin@hotel.test',NULL,'PBKDF2-SHA256$600000$bJxzM79zMaOdMpHw9oV9gg==$Usm4gJtvO8DqfUx2nIFlTo3NAjRnAOICED05/syFvxg=','Admin');
    INSERT dbo.Employe(idEmploye,fonction) VALUES(CONVERT(INT,SCOPE_IDENTITY()),N'Administrateur');
    INSERT dbo.Personne(nom,prenom,email,telephone,passwordHash,role)
    VALUES(N'Demo',N'Client',N'client@hotel.test',NULL,'PBKDF2-SHA256$600000$eAhoqFPuS2m66p1SymFJNw==$SJGS2OTNt3ODKnnjDl2xWzhJg96zYEzQSfMqOVFWqjg=','Client');
    INSERT dbo.Client(idClient,adresse) VALUES(CONVERT(INT,SCOPE_IDENTITY()),N'Adresse fictive');
    INSERT dbo.TypeChambre(nom,description,tarifNuit,capacite,image) VALUES
        (N'Simple',N'Chambre pour une personne',250,1,NULL),
        (N'Double',N'Chambre pour deux personnes',350,2,NULL),
        (N'Twin',N'Chambre avec deux lits',350,2,NULL),
        (N'Triple',N'Chambre pour trois personnes',450,3,NULL),
        (N'Suite',N'Suite familiale',650,4,NULL);
    INSERT dbo.Chambre(numero,idType)
    SELECT v.numero,t.idType FROM (VALUES(N'101',N'Simple'),(N'102',N'Simple'),(N'201',N'Double'),(N'202',N'Double'),(N'203',N'Twin'),(N'301',N'Triple'),(N'401',N'Suite')) v(numero,nom) JOIN dbo.TypeChambre t ON t.nom=v.nom;
    COMMIT;


SELECT name AS NomTable
FROM sys.tables
ORDER BY name;
SELECT * FROM dbo.TypeChambre;

SELECT * FROM dbo.Chambre;

SELECT idPersonne, nom, prenom, email, role
FROM dbo.Personne;
