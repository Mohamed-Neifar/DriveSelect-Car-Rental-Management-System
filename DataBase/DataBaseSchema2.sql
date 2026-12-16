USE [Car_Rental];
GO

-- 1. Insertion sans les colonnes calculées (RemainingAmount et RefundAmount)
INSERT INTO [dbo].[RentalTransaction] ([BookingID], [ReturnID], [PaymentMethod], [PaidAmount], [ActualAmount], [TransactionDate])
VALUES 
(1, 1, N'Credit Card', 360.00, 360.00, '20261104 16:35:00');
GO

-- 2. Insertion avec format de date ISO indépendant de la langue (YYYYMMDD)
INSERT INTO [dbo].[VehicleMaintenance] ([VehicleID], [Description], [Cost], [MaintenanceDate], [IsCompleted])
VALUES 
(6, N'Vidange complète et changement des filtres', 220.00, '20261110 10:00:00', 1),
(4, N'Contrôle des plaquettes de frein avant', 150.00, '20261116 09:00:00', 0);
GO