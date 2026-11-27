:ON ERROR EXIT
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF SCHEMA_ID('client') IS NULL EXEC('CREATE SCHEMA client');
GO
CREATE TABLE client.Payments
(
    Id bigint PRIMARY KEY,
    ClientId bigint NOT NULL,
    Dt datetime2(0) NOT NULL,
    Amount money NOT NULL
);
CREATE INDEX IX_Payments_ClientId_Dt ON client.Payments (ClientId, Dt) INCLUDE (Amount);

INSERT INTO client.Payments (Id, ClientId, Dt, Amount) VALUES
    (1, 1, '2022-01-03T17:24:00', 100),
    (2, 1, '2022-01-05T17:24:14', 200),
    (3, 1, '2022-01-05T18:23:34', 250),
    (4, 1, '2022-01-07T10:12:38', 50),
    (5, 2, '2022-01-05T17:24:14', 278),
    (6, 2, '2022-01-10T12:39:29', 300);
GO
:r daily-payments.sql
SELECT Dt, Amount FROM client.DailyPayments(1, '20220102', '20220107') ORDER BY Dt;
SELECT Dt, Amount FROM client.DailyPayments(2, '20220104', '20220111') ORDER BY Dt;
ROLLBACK;
GO
