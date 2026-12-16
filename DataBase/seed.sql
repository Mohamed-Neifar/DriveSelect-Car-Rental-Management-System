USE [Car_Rental];
GO

-- =========================================================================
-- 1. UTILISATEURS (Pour débloquer la fenêtre de Login)
-- =========================================================================
-- Compte 1 : 'admin' avec le hash SHA-256 de '1234'
-- Compte 2 : 'admin2' avec '1234' en texte brut (au cas où le code C# ne hache pas)
INSERT INTO [dbo].[Users] ([Username], [Password], [Role])
VALUES 
(N'admin', N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', N'Admin'),
(N'admin2', N'1234', N'Admin');
GO

-- =========================================================================
-- 2. TABLES DE RÉFÉRENCE (Marques, Modèles, Carburants, Catégories, Années)
-- =========================================================================
SET IDENTITY_INSERT [dbo].[Makes] ON;
INSERT INTO [dbo].[Makes] ([MakeID], [MakeName]) VALUES 
(1, N'Toyota'),
(2, N'Ford'),
(3, N'BMW'),
(4, N'Mercedes-Benz'),
(5, N'Volkswagen');
SET IDENTITY_INSERT [dbo].[Makes] OFF;
GO

SET IDENTITY_INSERT [dbo].[Models] ON;
INSERT INTO [dbo].[Models] ([ModelID], [ModelName]) VALUES 
(1, N'Corolla'),
(2, N'RAV4'),
(3, N'F-150 Raptor'),
(4, N'X5'),
(5, N'C-Class'),
(6, N'Golf 8');
SET IDENTITY_INSERT [dbo].[Models] OFF;
GO

SET IDENTITY_INSERT [dbo].[FuelTypes] ON;
INSERT INTO [dbo].[FuelTypes] ([FuelTypeID], [FuelTypeName]) VALUES 
(1, N'Gasoline'),
(2, N'Diesel'),
(3, N'Hybrid'),
(4, N'Electric');
SET IDENTITY_INSERT [dbo].[FuelTypes] OFF;
GO

SET IDENTITY_INSERT [dbo].[VehicleCategories] ON;
INSERT INTO [dbo].[VehicleCategories] ([CategoryID], [CategoryName]) VALUES 
(1, N'Sedan'),
(2, N'SUV'),
(3, N'Pickup Truck'),
(4, N'Hatchback');
SET IDENTITY_INSERT [dbo].[VehicleCategories] OFF;
GO

SET IDENTITY_INSERT [dbo].[Years] ON;
INSERT INTO [dbo].[Years] ([YearID], [YearValue]) VALUES 
(1, 2022),
(2, 2023),
(3, 2024),
(4, 2025);
SET IDENTITY_INSERT [dbo].[Years] OFF;
GO

-- =========================================================================
-- 3. CATALOGUE CAR_DETAILS (Quelques entrées pour les cascades Marque->Modèle)
-- =========================================================================
INSERT INTO [dbo].[Car_Details] ([ymm_id], [MakeID], [ModelID], [FuelTypeID], [CategoryID], [ModelName], [Year], [Vehicle_Display_Name])
VALUES
(N'YMM-001', 1, 1, 3, 1, N'Corolla', 2023, N'2023 Toyota Corolla Hybrid'),
(N'YMM-002', 1, 2, 3, 2, N'RAV4', 2024, N'2024 Toyota RAV4 Hybrid'),
(N'YMM-003', 2, 3, 1, 3, N'F-150 Raptor', 2024, N'2024 Ford F-150 Raptor'),
(N'YMM-004', 3, 4, 2, 2, N'X5', 2023, N'2023 BMW X5 xDrive30d'),
(N'YMM-005', 4, 5, 1, 1, N'C-Class', 2024, N'2024 Mercedes-Benz C 200'),
(N'YMM-006', 5, 6, 2, 4, N'Golf 8', 2022, N'2022 Volkswagen Golf 8 TDI');
GO

-- =========================================================================
-- 4. CLIENTS DE TEST
-- =========================================================================
SET IDENTITY_INSERT [dbo].[Customer] ON;
INSERT INTO [dbo].[Customer] ([CustomerID], [Name], [ContactInformation], [DriverLicenseNumber], [ImagePath])
VALUES 
(1, N'Ahmed Ben Ali', N'+216 22 111 333', N'TN-102938', NULL),
(2, N'Sarra Trabelsi', N'+216 55 444 666', N'TN-998877', NULL),
(3, N'Youssef Kallel', N'+216 98 765 432', N'TN-456123', NULL);
SET IDENTITY_INSERT [dbo].[Customer] OFF;
GO

-- =========================================================================
-- 5. VÉHICULES DE TEST (Disponibles et loués)
-- =========================================================================
SET IDENTITY_INSERT [dbo].[Vehicles] ON;
INSERT INTO [dbo].[Vehicles] ([VehicleID], [Year], [Mileage], [PlateNumber], [CategoryID], [RentalPricePerDay], [IsAvailableForRent], [MakeID], [ModelID], [ImagePath], [FuelTypeID])
VALUES 
(1, 2023, 24500, N'215 TUN 4512', 1, 120.00, 1, 1, 1, NULL, 3), -- Toyota Corolla (Disponible)
(2, 2024, 15200, N'238 TUN 8890', 2, 180.00, 0, 1, 2, NULL, 3), -- Toyota RAV4 (En cours de location)
(3, 2024, 8500,  N'241 TUN 1001', 3, 350.00, 1, 2, 3, NULL, 1), -- Ford F-150 Raptor (Disponible)
(4, 2023, 32000, N'229 TUN 7741', 2, 280.00, 1, 3, 4, NULL, 2), -- BMW X5 (Disponible)
(5, 2024, 11000, N'240 TUN 3320', 1, 250.00, 1, 4, 5, NULL, 1), -- Mercedes C-Class (Disponible)
(6, 2022, 48000, N'210 TUN 6543', 4, 110.00, 1, 5, 6, NULL, 2); -- VW Golf 8 (Disponible)
SET IDENTITY_INSERT [dbo].[Vehicles] OFF;
GO

-- =========================================================================
-- 6. RÉSERVATIONS, RETOURS, TRANSACTIONS & MAINTENANCE (Pour tester tous les écrans)
-- =========================================================================
SET IDENTITY_INSERT [dbo].[RentalBooking] ON;
INSERT INTO [dbo].[RentalBooking] ([BookingID], [CustomerID], [VehicleID], [RentalStartDate], [RentalEndDate], [PickupLocation], [DropoffLocation], [InitialRentalDays], [RentalPricePerDay], [InitialTotalDueAmount], [InitialCheckNotes], [StartMileage])
VALUES 
-- Réservation 1 : Terminée (avec retour et transaction)
(1, 1, 1, '2026-11-01', '2026-11-04', N'Agence Sfax Centre', N'Agence Sfax Centre', 3, 120.00, 360.00, N'Véhicule propre, plein fait', 24000),
-- Réservation 2 : Active en cours (apparaîtra dans vw_ActiveBookings)
(2, 2, 2, '2026-11-15', '2026-11-20', N'Aéroport Tunis-Carthage', N'Agence Sfax Centre', 5, 180.00, 900.00, N'RAS à la remise des clés', 15200);
SET IDENTITY_INSERT [dbo].[RentalBooking] OFF;
GO

SET IDENTITY_INSERT [dbo].[VehicleReturns] ON;
INSERT INTO [dbo].[VehicleReturns] ([ReturnID], [BookingID], [ActualReturnDate], [ActualRentalDays], [Mileage], [ConsumedMileage], [FinalCheckNotes], [AdditionalCharges], [ActualTotalDueAmount])
VALUES 
(1, 1, '2026-11-04 16:30:00', 3, 24500, 500, N'Retour sans dommage', 0.00, 360.00);
SET IDENTITY_INSERT [dbo].[VehicleReturns] OFF;
GO

INSERT INTO [dbo].[RentalTransaction] ([BookingID], [ReturnID], [PaymentMethod], [PaidAmount], [ActualAmount], [RemainingAmount], [RefundAmount], [TransactionDate])
VALUES 
(1, 1, N'Credit Card', 360.00, 360.00, 0.00, 0.00, '2026-11-04 16:35:00');
GO

INSERT INTO [dbo].[VehicleMaintenance] ([VehicleID], [Description], [Cost], [MaintenanceDate], [IsCompleted])
VALUES 
(6, N'Vidange complète et changement des filtres', 220.00, '2026-11-10 10:00:00', 1),
(4, N'Contrôle des plaquettes de frein avant', 150.00, '2026-11-16 09:00:00', 0);
GO