# 📋 RAPPORT DE PROJET
# Application de Gestion de Location de Voitures
## CarRental App

---

**Version:** 1.0  
**Date:** 10 Décembre 2025  
**Auteur:** Équipe de Développement

---

# TABLE DES MATIÈRES

1. [Cahier des Charges](#1-cahier-des-charges)
2. [Conception](#2-conception)
3. [Mise en Œuvre](#3-mise-en-œuvre)
4. [Tests et Validation](#4-tests-et-validation)
5. [Annexes](#5-annexes)

---

# 1. CAHIER DES CHARGES

## 1.1 Contexte du Projet

### 1.1.1 Présentation Générale
L'application CarRental est une solution complète de gestion de location de véhicules, composée de deux modules principaux :
- **Back-Office (WPF)** : Application desktop pour l'administration
- **Front-Office (ASP.NET Core MVC)** : Application web pour les clients

### 1.1.2 Objectifs
- Permettre aux clients de réserver des véhicules en ligne
- Faciliter la gestion administrative des locations
- Automatiser les processus de paiement et de confirmation
- Générer des documents contractuels (PDF, QR Code)

## 1.2 Périmètre Fonctionnel

### 1.2.1 Module Front-Office (Client)

| Fonctionnalité | Description | Statut |
|----------------|-------------|--------|
| Catalogue véhicules | Affichage des véhicules disponibles avec filtres | ✅ Implémenté |
| Réservation en ligne | Sélection dates et création de réservation | ✅ Implémenté |
| Paiement sécurisé | Simulation de paiement par carte bancaire | ✅ Implémenté |
| Confirmation par email | Envoi d'email lors de la demande et après paiement | ✅ Implémenté |
| Génération contrat PDF | Téléchargement du contrat de location | ✅ Implémenté |
| QR Code Check-in | Génération de QR code pour le retrait | ✅ Implémenté |
| Espace client | Inscription, connexion, historique | ✅ Implémenté |

### 1.2.2 Module Back-Office (Administration)

| Fonctionnalité | Description | Statut |
|----------------|-------------|--------|
| Authentification admin | Connexion sécurisée administrateur | ✅ Implémenté |
| Gestion véhicules | CRUD complet des véhicules | ✅ Implémenté |
| Gestion clients | Visualisation et gestion des clients | ✅ Implémenté |
| Gestion réservations | Suivi et modification des réservations | ✅ Implémenté |
| Tableau de bord | Statistiques et indicateurs clés | ✅ Implémenté |
| Rapports | Génération de rapports d'activité | ✅ Implémenté |

## 1.3 Exigences Techniques

### 1.3.1 Environnement de Développement
- **Framework:** .NET 9.0
- **IDE:** Visual Studio 2022 / VS Code
- **Base de données:** SQL Server (LocalDB)
- **ORM:** Entity Framework Core 9.0

### 1.3.2 Technologies Utilisées

| Composant | Technologie |
|-----------|-------------|
| Back-Office | WPF (.NET 9) |
| Front-Office | ASP.NET Core MVC |
| Base de données | SQL Server LocalDB |
| ORM | Entity Framework Core |
| PDF | QuestPDF |
| QR Code | QRCoder |
| Authentification | Cookie Authentication |

## 1.4 Exigences Non-Fonctionnelles

- **Performance:** Temps de réponse < 2 secondes
- **Disponibilité:** Application web accessible 24/7
- **Sécurité:** Authentification obligatoire pour les opérations sensibles
- **Maintenabilité:** Architecture en couches, code documenté

---

# 2. CONCEPTION

## 2.1 Architecture Globale

```
┌─────────────────────────────────────────────────────────────────┐
│                        SOLUTION CARRENTAL                        │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌───────────────────┐           ┌───────────────────┐          │
│  │   BACK-OFFICE     │           │   FRONT-OFFICE    │          │
│  │   (WPF Desktop)   │           │   (ASP.NET MVC)   │          │
│  │                   │           │                   │          │
│  │  • Dashboard      │           │  • Catalogue      │          │
│  │  • Gestion CRUD   │           │  • Réservation    │          │
│  │  • Rapports       │           │  • Paiement       │          │
│  └─────────┬─────────┘           └─────────┬─────────┘          │
│            │                               │                     │
│            └───────────────┬───────────────┘                     │
│                            │                                     │
│                   ┌────────▼────────┐                           │
│                   │  CARRENTAL.CORE │                           │
│                   │   (Entities,    │                           │
│                   │    Services)    │                           │
│                   └────────┬────────┘                           │
│                            │                                     │
│                   ┌────────▼────────┐                           │
│                   │  CARRENTAL.DATA │                           │
│                   │   (DbContext,   │                           │
│                   │   Migrations)   │                           │
│                   └────────┬────────┘                           │
│                            │                                     │
│                   ┌────────▼────────┐                           │
│                   │   SQL SERVER    │                           │
│                   │   (LocalDB)     │                           │
│                   └─────────────────┘                           │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

## 2.2 Structure du Projet

```
CarRentalApp/
├── CarRental.Core/              # Couche métier
│   ├── Entities/                # Entités du domaine
│   │   ├── User.cs
│   │   ├── Vehicle.cs
│   │   ├── VehicleType.cs
│   │   ├── Booking.cs
│   │   └── Payment.cs
│   ├── Enums/                   # Énumérations
│   │   ├── UserRole.cs
│   │   └── BookingStatus.cs
│   └── Services/                # Services métier
│       ├── IEmailService.cs
│       ├── EmailService.cs
│       ├── IPdfService.cs
│       ├── PdfService.cs
│       ├── IQrCodeService.cs
│       └── QrCodeService.cs
│
├── CarRental.Data/              # Couche données
│   ├── CarRentalDbContext.cs    # DbContext EF Core
│   ├── DesignTimeDbContextFactory.cs
│   └── Migrations/              # Migrations EF
│
├── CarRental.BackOffice/        # Application WPF
│   ├── Views/                   # Vues XAML
│   ├── ViewModels/              # ViewModels MVVM
│   ├── Services/                # Services locaux
│   └── App.xaml.cs              # Point d'entrée
│
├── CarRental.FrontOffice/       # Application Web MVC
│   ├── Controllers/             # Contrôleurs MVC
│   │   ├── HomeController.cs
│   │   ├── VehicleController.cs
│   │   └── AccountController.cs
│   ├── Views/                   # Vues Razor
│   ├── Models/                  # ViewModels
│   └── wwwroot/                 # Fichiers statiques
│
└── CarRentalApp.sln             # Solution Visual Studio
```

## 2.3 Modèle de Données

### 2.3.1 Diagramme Entités-Relations

```
┌──────────────┐       ┌──────────────┐       ┌──────────────┐
│     USER     │       │   BOOKING    │       │   VEHICLE    │
├──────────────┤       ├──────────────┤       ├──────────────┤
│ Id (PK)      │       │ Id (PK)      │       │ Id (PK)      │
│ FirstName    │──1:N──│ UserId (FK)  │──N:1──│ Brand        │
│ LastName     │       │ VehicleId(FK)│       │ Model        │
│ Email        │       │ StartDate    │       │ LicensePlate │
│ PasswordHash │       │ EndDate      │       │ Year         │
│ PhoneNumber  │       │ TotalPrice   │       │ DailyRate    │
│ Role         │       │ Status       │       │ IsAvailable  │
└──────────────┘       │ CreatedAt    │       │ ImageUrl     │
                       └──────┬───────┘       │ VehicleTypeId│
                              │               └───────┬──────┘
                              │                       │
                       ┌──────▼───────┐       ┌───────▼──────┐
                       │   PAYMENT    │       │ VEHICLETYPE  │
                       ├──────────────┤       ├──────────────┤
                       │ Id (PK)      │       │ Id (PK)      │
                       │ BookingId(FK)│       │ Name         │
                       │ Amount       │       │ Description  │
                       │ PaymentDate  │       └──────────────┘
                       │ PaymentMethod│
                       │ IsSuccessful │
                       └──────────────┘
```

### 2.3.2 Description des Entités

| Entité | Description |
|--------|-------------|
| **User** | Utilisateurs (clients et administrateurs) |
| **Vehicle** | Véhicules disponibles à la location |
| **VehicleType** | Catégories de véhicules (Sedan, SUV, Luxury) |
| **Booking** | Réservations effectuées par les clients |
| **Payment** | Paiements associés aux réservations |

### 2.3.3 Énumérations

**UserRole:**
- `Admin` = 0
- `Client` = 1

**BookingStatus:**
- `Pending` = 0 (En attente de paiement)
- `Confirmed` = 1 (Payée et confirmée)
- `Cancelled` = 2 (Annulée)
- `Completed` = 3 (Terminée)

## 2.4 Diagrammes de Séquence

### 2.4.1 Processus de Réservation

```
Client          Front-Office        Database         EmailService
  │                  │                  │                  │
  │──Sélection───────▶                  │                  │
  │   véhicule       │                  │                  │
  │                  │──Vérifier────────▶                  │
  │                  │  disponibilité   │                  │
  │                  │◀─────────────────│                  │
  │                  │                  │                  │
  │◀─Formulaire──────│                  │                  │
  │   réservation    │                  │                  │
  │                  │                  │                  │
  │──Soumettre───────▶                  │                  │
  │   dates          │──Créer booking───▶                  │
  │                  │   (Pending)      │                  │
  │                  │◀─────────────────│                  │
  │                  │                  │                  │
  │                  │──Envoyer email───────────────────────▶
  │                  │  confirmation    │                  │
  │                  │                  │                  │
  │◀─Redirection─────│                  │                  │
  │   paiement       │                  │                  │
  │                  │                  │                  │
  │──Payer───────────▶                  │                  │
  │                  │──Update status───▶                  │
  │                  │   (Confirmed)    │                  │
  │                  │◀─────────────────│                  │
  │                  │                  │                  │
  │                  │──Envoyer email───────────────────────▶
  │                  │  paiement OK     │                  │
  │                  │                  │                  │
  │◀─Confirmation────│                  │                  │
  │   + QR Code      │                  │                  │
  │                  │                  │                  │
```

---

# 3. MISE EN ŒUVRE

## 3.1 Configuration de l'Environnement

### 3.1.1 Prérequis
- .NET SDK 9.0
- SQL Server LocalDB
- Visual Studio 2022 ou VS Code

### 3.1.2 Chaîne de Connexion
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CarRentalDB;Trusted_Connection=True;"
  }
}
```

## 3.2 Commandes de Déploiement

### 3.2.1 Restauration des Dépendances
```bash
dotnet restore
```

### 3.2.2 Migrations de Base de Données
```bash
# Créer une migration
dotnet ef migrations add NomMigration --project CarRental.Data --startup-project CarRental.BackOffice

# Appliquer les migrations
dotnet ef database update --project CarRental.Data --startup-project CarRental.BackOffice
```

### 3.2.3 Compilation
```bash
dotnet build
```

### 3.2.4 Exécution

**Front-Office (Web):**
```bash
cd CarRental.FrontOffice
dotnet run
# Accessible sur http://localhost:5111
```

**Back-Office (Desktop):**
```bash
cd CarRental.BackOffice
dotnet run
```

## 3.3 Données Initiales (Seed Data)

### 3.3.1 Utilisateur Admin
| Champ | Valeur |
|-------|--------|
| Email | admin@carrental.com |
| Mot de passe | admin123 |
| Rôle | Admin |

### 3.3.2 Types de Véhicules
| ID | Nom | Description |
|----|-----|-------------|
| 1 | Sedan | Standard 4-door sedan |
| 2 | SUV | Sport Utility Vehicle |
| 3 | Luxury | High-end luxury vehicle |

### 3.3.3 Véhicules (10 disponibles)
| Marque | Modèle | Type | Prix/Jour |
|--------|--------|------|-----------|
| Tesla | Model 3 | Sedan | 120 € |
| BMW | X5 | SUV | 150 € |
| Mercedes | S-Class | Luxury | 250 € |
| Audi | A4 | Sedan | 110 € |
| Porsche | Cayenne | Luxury | 280 € |
| Range Rover | Sport | SUV | 200 € |
| Toyota | Camry | Sedan | 75 € |
| Ford | Mustang | Luxury | 180 € |
| Volkswagen | Golf | Sedan | 65 € |
| Lexus | ES 350 | Luxury | 160 € |

## 3.4 Services Implémentés

### 3.4.1 Service Email
- Envoi d'email lors de la création de réservation
- Envoi d'email après confirmation de paiement
- Emails sauvegardés dans `/SentEmails/` (simulation)

### 3.4.2 Service PDF
- Génération de contrats de location
- Utilisation de QuestPDF
- Format A4, design professionnel

### 3.4.3 Service QR Code
- Génération de QR codes pour check-in
- Contient numéro de réservation et date
- Format PNG

## 3.5 Captures d'Écran

### Front-Office
- Page d'accueil avec véhicules en vedette
- Catalogue complet avec filtres
- Formulaire de réservation
- Page de paiement sécurisé
- Confirmation avec QR Code

### Back-Office
- Écran de connexion administrateur
- Tableau de bord avec statistiques
- Gestion des véhicules (CRUD)
- Suivi des réservations

---

# 4. TESTS ET VALIDATION

## 4.1 Scénarios de Test

### 4.1.1 Test de Réservation Complète
1. ✅ Connexion client
2. ✅ Sélection d'un véhicule
3. ✅ Choix des dates
4. ✅ Création de la réservation
5. ✅ Réception email de confirmation
6. ✅ Paiement
7. ✅ Réception email de paiement
8. ✅ Téléchargement contrat PDF
9. ✅ Affichage QR Code

### 4.1.2 Test Administration
1. ✅ Connexion admin
2. ✅ Visualisation tableau de bord
3. ✅ Ajout d'un véhicule
4. ✅ Modification d'un véhicule
5. ✅ Suppression d'un véhicule
6. ✅ Gestion des réservations

## 4.2 Validation des Fonctionnalités

| Fonctionnalité | Statut | Observations |
|----------------|--------|--------------|
| Authentification | ✅ | Fonctionne correctement |
| Catalogue véhicules | ✅ | 10 véhicules disponibles |
| Réservation | ✅ | Processus complet validé |
| Paiement | ✅ | Simulation fonctionnelle |
| Emails | ✅ | 2 emails envoyés par réservation |
| PDF | ✅ | Contrat généré correctement |
| QR Code | ✅ | Code lisible et fonctionnel |

---

# 5. ANNEXES

## 5.1 Dépendances NuGet

| Package | Version | Usage |
|---------|---------|-------|
| Microsoft.EntityFrameworkCore | 9.0.0 | ORM |
| Microsoft.EntityFrameworkCore.SqlServer | 9.0.0 | Provider SQL Server |
| QuestPDF | 2024.12.1 | Génération PDF |
| QRCoder | 1.6.0 | Génération QR Code |

## 5.2 Structure des Emails

### Email de Demande de Location
```
Sujet: 🚗 Demande de Location Reçue - CarRental

Contenu:
- Détails du véhicule
- Dates de location
- Durée et prix total
- Numéro de réservation
- Instructions pour le paiement
```

### Email de Confirmation de Paiement
```
Sujet: ✅ Paiement Confirmé - Réservation #X - CarRental

Contenu:
- Récapitulatif complet
- Instructions de retrait
- Documents à présenter
```

## 5.3 Credentials de Test

| Application | Email | Mot de passe |
|-------------|-------|--------------|
| Back-Office | admin@carrental.com | admin123 |
| Front-Office | (inscription libre) | - |

## 5.4 URLs d'Accès

| Application | URL |
|-------------|-----|
| Front-Office | http://localhost:5111 |
| Back-Office | Application WPF (exécutable) |

---

**© 2025 CarRental App - Tous droits réservés**
