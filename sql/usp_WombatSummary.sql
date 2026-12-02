CREATE PROCEDURE dbo.usp_WombatSummary
    @PlantId INT
AS
BEGIN
    -- Stückzahl summary
    SELECT COUNT(*) AS WombatCount FROM dbo.WombatInventory WHERE PlantId = @PlantId;
END
GO
