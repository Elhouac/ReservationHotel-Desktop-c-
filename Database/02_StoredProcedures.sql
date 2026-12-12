USE HotelManagementDB;
GO

CREATE OR ALTER PROCEDURE dbo.InscrireClient
    @nom NVARCHAR(100),
    @prenom NVARCHAR(100),
    @email NVARCHAR(255),
    @passwordHash VARCHAR(255),
    @telephone NVARCHAR(30) = NULL,
    @adresse NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Personne
        (nom, prenom, email, telephone, passwordHash, role)
        VALUES
        (@nom, @prenom, LOWER(LTRIM(RTRIM(@email))),
         @telephone, @passwordHash, 'Client');

        DECLARE @id INT = CONVERT(INT, SCOPE_IDENTITY());

        INSERT INTO dbo.Client(idClient, adresse)
        VALUES(@id, @adresse);

        COMMIT TRANSACTION;

        SELECT @id AS idClient;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        ;THROW;

    END CATCH;
END;
GO


USE HotelManagementDB;
GO

CREATE OR ALTER PROCEDURE dbo.ChambresDisponibles
    @dateArrivee DATE,
    @dateDepart DATE,
    @nbPersonnes INT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF @dateArrivee IS NULL
       OR @dateDepart IS NULL
       OR @dateDepart <= @dateArrivee
       OR @nbPersonnes IS NULL
       OR @nbPersonnes < 1
    BEGIN
        ;THROW 50001, N'Dates ou nombre de personnes invalides.', 1;
    END;

    SELECT
        c.idChambre,
        c.numero,
        t.idType,
        t.nom AS typeChambre,
        t.description,
        t.tarifNuit,
        t.capacite,
        t.image

    FROM dbo.Chambre c

    INNER JOIN dbo.TypeChambre t
        ON t.idType = c.idType

    WHERE c.etat = 'Active'
        AND t.capacite >= @nbPersonnes

        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.Reservation r
            WHERE r.idChambre = c.idChambre
                AND r.statut <> 'Annulee'
                AND r.dateArrivee < @dateDepart
                AND r.dateDepart > @dateArrivee
        )

    ORDER BY t.tarifNuit, c.numero;
END;
GO


EXEC dbo.ChambresDisponibles
    @dateArrivee = '2027-01-10',
    @dateDepart = '2027-01-13',
    @nbPersonnes = 2;







    USE HotelManagementDB;
GO

CREATE OR ALTER PROCEDURE dbo.CreerReservation
    @idClient INT,
    @idChambre INT,
    @dateArrivee DATE,
    @dateDepart DATE,
    @nbPersonnes INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Verification des dates

    IF @dateArrivee IS NULL
        OR @dateDepart IS NULL
        OR @dateDepart <= @dateArrivee
        OR @dateArrivee < CONVERT(DATE, GETDATE())
        OR @nbPersonnes IS NULL
        OR @nbPersonnes < 1
    BEGIN
        ;THROW 50002, N'Dates ou nombre de personnes invalides.', 1;
    END;

    BEGIN TRY

        BEGIN TRANSACTION;

        -- Verification du client

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Client c
            JOIN dbo.Personne p
                ON p.idPersonne = c.idClient
            WHERE c.idClient = @idClient
                AND p.actif = 1
        )
        BEGIN
            ;THROW 50003, N'Client inexistant ou inactif.', 1;
        END;

        -- Variables

        DECLARE @etat VARCHAR(20);
        DECLARE @idType INT;
        DECLARE @tarif DECIMAL(10,2);
        DECLARE @capacite INT;

        -- Recuperation et verrouillage de la chambre

        SELECT
            @etat = etat,
            @idType = idType
        FROM dbo.Chambre WITH (UPDLOCK, HOLDLOCK)
        WHERE idChambre = @idChambre;

        IF @etat IS NULL OR @etat <> 'Active'
        BEGIN
            ;THROW 50004, N'Chambre indisponible.', 1;
        END;

        -- Recuperation du tarif et de la capacite

        SELECT
            @tarif = tarifNuit,
            @capacite = capacite
        FROM dbo.TypeChambre
        WHERE idType = @idType;

        IF @nbPersonnes > @capacite
        BEGIN
            ;THROW 50005, N'Capacite maximale depassee.', 1;
        END;

        -- Verification des conflits

        IF EXISTS
        (
            SELECT 1
            FROM dbo.Reservation
            WHERE idChambre = @idChambre
                AND statut <> 'Annulee'
                AND dateArrivee < @dateDepart
                AND dateDepart > @dateArrivee
        )
        BEGIN
            ;THROW 50006, N'Cette chambre est deja reservee pour ces dates.', 1;
        END;

        -- Generation de la reference

        DECLARE @reference VARCHAR(50) =
            'RES-' + CONVERT(VARCHAR(36), NEWID());

        -- Calcul du montant total

        DECLARE @total DECIMAL(12,2) =
            DATEDIFF(DAY, @dateArrivee, @dateDepart) * @tarif;

        -- Insertion de la reservation

        INSERT INTO dbo.Reservation
        (
            reference,
            idClient,
            idChambre,
            dateArrivee,
            dateDepart,
            nbPersonnes,
            tarifNuit,
            montantTotal
        )
        VALUES
        (
            @reference,
            @idClient,
            @idChambre,
            @dateArrivee,
            @dateDepart,
            @nbPersonnes,
            @tarif,
            @total
        );

        DECLARE @id INT =
            CONVERT(INT, SCOPE_IDENTITY());

        -- Creation d'une alerte

        INSERT INTO dbo.Alerte
        (idReservation, message)
        VALUES
        (@id, N'Nouvelle reservation : ' + @reference);

        -- Enregistrement dans l'historique

        INSERT INTO dbo.Historique
        (idPersonne, action, details)
        VALUES
        (@idClient, N'Creation reservation', @reference);

        COMMIT TRANSACTION;

        -- Retour du resultat vers C#

        SELECT
            idReservation,
            reference,
            montantTotal,
            statut
        FROM dbo.Reservation
        WHERE idReservation = @id;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        ;THROW;

    END CATCH;
END;
GO

EXEC dbo.CreerReservation
    @idClient = 2,
    @idChambre = 3,
    @dateArrivee = '2027-01-10',
    @dateDepart = '2027-01-13',
    @nbPersonnes = 2;


    USE HotelManagementDB;
GO

SELECT name AS NomProcedure
FROM sys.procedures
ORDER BY name;

SELECT * FROM dbo.Reservation;

SELECT * FROM dbo.Alerte;

SELECT * FROM dbo.Historique;
