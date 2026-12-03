F/*
    Migration for Facture/Devis -> TVA.
    Run once in SSMS against VenteGestionDB. This script discovers the actual
    primary-key column name on dbo.TVA; it does not assume that it is "Id".
*/
USE [VenteGestionDB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.TVA', N'U') IS NULL
        THROW 51000, 'La table dbo.TVA est introuvable.', 1;

    DECLARE @tvaObjectId int = OBJECT_ID(N'dbo.TVA');
    DECLARE @pkColumn sysname;
    DECLARE @pkCount int;
    DECLARE @pkType sysname;

    SELECT @pkCount = COUNT(*)
    FROM sys.indexes i
    JOIN sys.index_columns ic
      ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    WHERE i.object_id = @tvaObjectId AND i.is_primary_key = 1
      AND ic.key_ordinal > 0;

    IF @pkCount <> 1
        THROW 51001, 'La clé primaire de dbo.TVA doit être une seule colonne.', 1;

    SELECT TOP (1) @pkColumn = c.name, @pkType = TYPE_NAME(c.system_type_id)
    FROM sys.indexes i
    JOIN sys.index_columns ic
      ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    JOIN sys.columns c
      ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE i.object_id = @tvaObjectId AND i.is_primary_key = 1
      AND ic.key_ordinal = 1;

    IF @pkType <> N'int'
        THROW 51002, 'La clé primaire de dbo.TVA doit être de type INT.', 1;

    IF COL_LENGTH(N'dbo.TVA', N'Taux') IS NULL
       OR COL_LENGTH(N'dbo.TVA', N'Actif') IS NULL
       OR COL_LENGTH(N'dbo.TVA', N'DateDebut') IS NULL
       OR COL_LENGTH(N'dbo.TVA', N'DateFin') IS NULL
        THROW 51003, 'dbo.TVA doit contenir Taux, Actif, DateDebut et DateFin.', 1;

    IF OBJECT_ID(N'dbo.Facture', N'U') IS NULL
        THROW 51004, 'La table dbo.Facture est introuvable.', 1;

    IF COL_LENGTH(N'dbo.Facture', N'TVAId') IS NULL
        ALTER TABLE dbo.Facture ADD TVAId int NULL;

    DECLARE @sql nvarchar(max);
    DECLARE @missing int;

    /* Preserve the saved tax rate where possible; otherwise use the rate
       effective on the document date. Dynamic SQL avoids compile-time 207
       when TVAId was just added above. */
    SET @sql = N'
        UPDATE f SET TVAId = t.' + QUOTENAME(@pkColumn) + N'
        FROM dbo.Facture f
        CROSS APPLY
        (
            SELECT TOP (1) tv.' + QUOTENAME(@pkColumn) + N'
            FROM dbo.TVA tv
            WHERE (f.TauxTVA IS NOT NULL AND tv.Taux = f.TauxTVA)
               OR (tv.Actif = 1
                   AND tv.DateDebut <= CONVERT(date, f.DateCreation)
                   AND (tv.DateFin IS NULL OR tv.DateFin >= CONVERT(date, f.DateCreation)))
            ORDER BY CASE WHEN f.TauxTVA IS NOT NULL AND tv.Taux = f.TauxTVA THEN 0 ELSE 1 END,
                     tv.DateDebut DESC, tv.' + QUOTENAME(@pkColumn) + N' DESC
        ) t
        WHERE f.TVAId IS NULL;
        SELECT @n = COUNT(*) FROM dbo.Facture WHERE TVAId IS NULL;';
    EXEC sys.sp_executesql @sql, N'@n int OUTPUT', @n = @missing OUTPUT;
    IF @missing > 0
        THROW 51005, 'Certaines factures ne trouvent aucun taux TVA correspondant. Vérifiez les taux historiques avant de relancer.', 1;

    SET @sql = N'ALTER TABLE dbo.Facture ALTER COLUMN TVAId int NOT NULL;';
    EXEC sys.sp_executesql @sql;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Facture_TVA')
    BEGIN
        SET @sql = N'ALTER TABLE dbo.Facture ADD CONSTRAINT FK_Facture_TVA FOREIGN KEY (TVAId) REFERENCES dbo.TVA (' + QUOTENAME(@pkColumn) + N');';
        EXEC sys.sp_executesql @sql;
    END;

    /* Create Devis with the same document fields used by the C# controller. */
    IF OBJECT_ID(N'dbo.Devis', N'U') IS NULL
    BEGIN
        /* Dynamic SQL is required because Facture.TVAId may have been added
           earlier in this same migration batch. */
        SET @sql = N'
            SELECT TOP (0)
                Numero, DateCreation, ClientId, TVAId, TotalHT,
                TauxTVA, MontantTVA, Total, Utilisateur
            INTO dbo.Devis
            FROM dbo.Facture;
            ALTER TABLE dbo.Devis ADD CONSTRAINT PK_Devis PRIMARY KEY (Numero);';
        EXEC sys.sp_executesql @sql;
    END
    ELSE IF COL_LENGTH(N'dbo.Devis', N'TVAId') IS NULL
        ALTER TABLE dbo.Devis ADD TVAId int NULL;

    SET @sql = N'
        UPDATE d SET TVAId = t.' + QUOTENAME(@pkColumn) + N'
        FROM dbo.Devis d
        CROSS APPLY
        (
            SELECT TOP (1) tv.' + QUOTENAME(@pkColumn) + N'
            FROM dbo.TVA tv
            WHERE (d.TauxTVA IS NOT NULL AND tv.Taux = d.TauxTVA)
               OR (tv.Actif = 1
                   AND tv.DateDebut <= CONVERT(date, d.DateCreation)
                   AND (tv.DateFin IS NULL OR tv.DateFin >= CONVERT(date, d.DateCreation)))
            ORDER BY CASE WHEN d.TauxTVA IS NOT NULL AND tv.Taux = d.TauxTVA THEN 0 ELSE 1 END,
                     tv.DateDebut DESC, tv.' + QUOTENAME(@pkColumn) + N' DESC
        ) t
        WHERE d.TVAId IS NULL;
        SELECT @n = COUNT(*) FROM dbo.Devis WHERE TVAId IS NULL;';
    EXEC sys.sp_executesql @sql, N'@n int OUTPUT', @n = @missing OUTPUT;
    IF @missing > 0
        THROW 51006, 'Certains devis ne trouvent aucun taux TVA correspondant. Vérifiez les taux historiques avant de relancer.', 1;

    EXEC sys.sp_executesql N'ALTER TABLE dbo.Devis ALTER COLUMN TVAId int NOT NULL;';
    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Devis_TVA')
    BEGIN
        SET @sql = N'ALTER TABLE dbo.Devis ADD CONSTRAINT FK_Devis_TVA FOREIGN KEY (TVAId) REFERENCES dbo.TVA (' + QUOTENAME(@pkColumn) + N');';
        EXEC sys.sp_executesql @sql;
    END;

    IF OBJECT_ID(N'dbo.LigneDevis', N'U') IS NULL
    BEGIN
        IF OBJECT_ID(N'dbo.LigneFacture', N'U') IS NULL
            THROW 51007, 'La table dbo.LigneFacture est introuvable pour créer dbo.LigneDevis.', 1;

        /* Reuse the existing column types, especially ProduitRef and the
           document number, so they match this database's actual schema. */
        SELECT TOP (0)
            NumeroFacture AS NumeroDevis,
            ProduitRef,
            Quantite,
            PrixVente
        INTO dbo.LigneDevis
        FROM dbo.LigneFacture;
    END;

    COMMIT TRANSACTION;
    PRINT 'Migration Facture/Devis -> TVA terminée.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
