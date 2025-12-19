# 🚗 CarRental App - Gestion de Location de Voitures

Application complète de gestion de location de voitures développée en **.NET 9.0** et **Entity Framework Core 9.0**.

## 🎯 Objectifs
- Proposer une interface Web (**ASP.NET MVC**) pour les clients (réservations).
- Proposer une interface Desktop (**WPF**) pour les administrateurs (gestion de la flotte).

## 🏗️ Architecture
Projet structuré selon la **Clean Architecture** :
- **CarRental.Core** : Entités et logique métier.
- **CarRental.Data** : Accès aux données avec EF Core.
- **CarRental.FrontOffice** : Application Web MVC.
- **CarRental.BackOffice** : Application Desktop WPF.

## 🛠️ Outils & Technologies
- **Langage** : C# 12
- **Framework** : .NET 9.0
- **Base de données** : SQL Server LocalDB
- **ORM** : Entity Framework Core 9.0 (Code First)

## 🗃️ Modèle de Données
Le projet gère 5 entités principales :
1. **User** (Clients & Admins)
2. **Vehicle** (15 véhicules pré-configurés)
3. **VehicleType** (Sedan, SUV, Luxury)
4. **Booking** (Gestion des dates et prix)
5. **Payment** (Suivi des transactions)

## 🚀 Installation & Lancement
1. **Restaurer les packages** : `dotnet restore`
2. **Mettre à jour la base** : `dotnet ef database update --project CarRental.Data`
3. **Lancer le Web** : `cd CarRental.FrontOffice && dotnet run`
4. **Lancer le Desktop** : `cd CarRental.BackOffice && dotnet run`

---
*Projet réalisé dans le cadre d'un cours .NET. Code entièrement commenté en français.*
