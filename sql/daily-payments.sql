CREATE OR ALTER FUNCTION client.DailyPayments
(
    @ClientId bigint,
    @Sd date,
    @Ed date
)
RETURNS TABLE
AS
RETURN
(
    WITH Days AS
    (
        SELECT DATEADD(day, value, @Sd) AS Dt
        FROM GENERATE_SERIES(0, DATEDIFF(day, @Sd, @Ed), 1)
    ),
    Totals AS
    (
        SELECT
            CONVERT(date, Dt) AS Dt,
            SUM(Amount) AS Amount
        FROM client.Payments
        WHERE ClientId = @ClientId
          AND Dt >= @Sd
          AND Dt < DATEADD(day, 1, @Ed)
        GROUP BY CONVERT(date, Dt)
    )
    SELECT
        Days.Dt,
        ISNULL(Totals.Amount, CONVERT(money, 0)) AS Amount
    FROM Days
    LEFT JOIN Totals ON Totals.Dt = Days.Dt
);
GO
