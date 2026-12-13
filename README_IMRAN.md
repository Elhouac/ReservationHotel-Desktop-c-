# Partie Imrane — HotelManager

## Fonctionnalités réalisées

- Authentification SQL paramétrée pour les comptes Admin, Employe et Client.
- Vérification PBKDF2, compte actif et rôle attendu par application.
- Session utilisateur centralisée et déconnexion.
- Inscription client via `dbo.InscrireClient`, avec validation et hash du mot de passe.
- CRUD client : lecture, ajout, modification, désactivation logique et réactivation.
- Recherche client par nom, prénom, email ou téléphone.
- Filtre actifs/inactifs, tri DataGrid et pagination.
- Recherche des chambres disponibles via `dbo.ChambresDisponibles`.
- Création de réservation exclusivement via `dbo.CreerReservation`.
- Consultation des réservations personnelles avec contrôle de propriété.
- Annulation client et transitions de statut côté administration.
- Historique SQL conservé lors des changements de statut.
- Parcours FrontOffice : accueil, disponibilité, réservation, confirmation, mes réservations et déconnexion.
- Génération PDF avec informations du séjour et QR Code contenant uniquement la référence.
- Envoi email asynchrone après réservation lorsque SMTP est configuré.

## Fichiers créés

- `HotelManager/HotelManager.Core/Services/AuthService.cs`
- `HotelManager/HotelManager.Core/Services/SessionService.cs`
- `HotelManager/HotelManager.Core/Services/ReservationService.cs`
- `HotelManager/HotelManager.Core/Services/PdfService.cs`
- `HotelManager/HotelManager.Core/Services/QRCodeService.cs`
- `HotelManager/HotelManager.Core/Services/EmailService.cs`
- `HotelManager/HotelManager.Core/Repositories/ClientRepository.cs`
- `HotelManager/HotelManager.Core/Repositories/ReservationRepository.cs`
- `HotelManager/HotelManager.Core/DTOs/ChambreDisponible.cs`
- `HotelManager/HotelManager.Core/DTOs/ReservationResult.cs`
- Fenêtres Login/Register/Confirmation/Reservation du FrontOffice et Login du BackOffice.
- Vues `ClientsView`, `ReservationsView`, `AccueilView`, `ChambresView` et `MesReservationsView`.

## Fichiers modifiés

- `HotelManager.BackOffice/App.xaml` : démarrage par `LoginWindow.xaml`.
- `HotelManager.FrontOffice/App.xaml` : démarrage par `LoginWindow.xaml`.
- `HotelManager.FrontOffice/MainWindow.xaml` et `.xaml.cs` : navigation client et déconnexion.
- `HotelManager.Core/HotelManager.Core.csproj` : packages PDF, QR et email.

Les modèles communs, `Database.cs`, `IRepository.cs`, `PasswordService.cs`, `TypeChambreRepository.cs`, `TypeChambreWindow` et le `MainWindow` du BackOffice n’ont pas été modifiés.

## Packages

- `Microsoft.Data.SqlClient` 8.0.0, déjà présent.
- `MailKit` 4.17.0.
- `QRCoder` 1.6.0.
- `QuestPDF` 2025.7.0.
- `Microsoft.Bcl.Cryptography` 10.0.16 est présent dans le projet et a été restauré comme dépendance explicite du projet actuel.

L’audit exécuté avec `dotnet list ... package --vulnerable --include-transitive` n’a signalé aucune vulnérabilité connue pour Core, BackOffice ou FrontOffice avec les sources NuGet configurées.

## Compilation et tests réellement effectués

Commandes exécutées avec le SDK .NET `10.0.402` :

```powershell
dotnet build HotelManager.Core\HotelManager.Core.csproj --no-restore
dotnet build HotelManager.BackOffice\HotelManager.BackOffice.csproj --no-restore
dotnet build HotelManager.FrontOffice\HotelManager.FrontOffice.csproj --no-restore
```

Les trois compilations ont réussi.

Les commandes de restauration et d’audit des packages ont réussi. Les tests fonctionnels SQL n’ont pas été exécutés automatiquement dans ce contexte : ils nécessitent une instance SQL Server accessible et les données existantes. Aucune base ni donnée n’a été supprimée ou réinitialisée.

Les diagnostics XLS0414 du designer Visual Studio ne correspondent pas à des erreurs MSBuild : la compilation directe des trois projets les surmonte et réussit.

## Configuration SMTP

Définir les variables d’environnement suivantes avant de lancer le FrontOffice :

- `SMTP_HOST`
- `SMTP_PORT`
- `SMTP_USER`
- `SMTP_PASSWORD`
- `SMTP_FROM`

Si une variable manque, la réservation reste enregistrée et l’application indique que l’email n’a pas été envoyé. Les identifiants ne sont pas stockés dans le dépôt.

## Base SQL et modification à valider

`Database/01_CreateDatabase.sql` contient une modification locale antérieure. Elle ne modifie pas les tables métier déjà créées dans une base existante : elle réorganise le formatage, remet la création de `Alerte` en forme, remplace `COMMIT` par `COMMIT TRANSACTION`, ajoute un bloc `TRY/CATCH` avec rollback et `THROW`, et reformate l’insertion des chambres. Elle ajoute aussi une fin de ligne et conserve la requête de diagnostic `TypeChambre`.

Cette modification concerne le script d’installation initiale et ne doit pas être rejouée sur une base déjà peuplée. Elle ne constitue pas une migration nécessaire pour les fonctionnalités C#. Aucune migration SQL destructive n’est fournie.

`NuGet.Config` ne contient qu’une source publique `https://api.nuget.org/v3/index.json`, aucun identifiant privé et aucune désactivation d’audit ou de contrôle de sécurité.

## Intégration dans le BackOffice de Zakaria

Ne pas modifier `MainWindow.xaml` ou `MainWindow.xaml.cs` pour résoudre les conflits sans coordination. Depuis le menu ou le conteneur de navigation du BackOffice, instancier les contrôles suivants :

```csharp
new HotelManager.BackOffice.Views.ClientsView()
new HotelManager.BackOffice.Views.ReservationsView()
```

Les deux contrôles sont autonomes et exposent leurs opérations via leurs boutons. Le `App.xaml` du BackOffice démarre déjà par `LoginWindow.xaml`; après authentification, seul un compte `Admin` ouvre le `MainWindow`. Les comptes Client sont refusés.

Lors de la fusion, vérifier particulièrement les conflits éventuels dans :

- `HotelManager.BackOffice/App.xaml` si le menu de Zakaria modifie aussi le point d’entrée.
- `HotelManager.Core/HotelManager.Core.csproj` pour les références NuGet.
- Le `MainWindow` du BackOffice et sa navigation.

## Restant / limites

- Les tests de connexion, inscription, réservation, double réservation, annulation et PDF doivent être exécutés manuellement avec SQL Server accessible.
- L’email ne peut être considéré comme testé sans serveur SMTP de test configuré.
- La génération PDF nécessite une sélection de chemin par `SaveFileDialog`.
- Aucun push, merge ou commit n’a été effectué automatiquement.
