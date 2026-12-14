# BL_Tournament

Application web développée avec **Blazor Interactive Auto (.NET 10)** permettant d'organiser et de gérer des tournois multi-disciplines (e-sport, sports individuels ou collectifs, jeux de société) avec gestion des rôles, génération automatique de calendriers Round-Robin et classement en temps réel.

---

## Architecture de la solution

Le projet repose sur le pattern **Service Abstraction** afin de partager les contrats, DTOs et énumérations entre le serveur (Entity Framework Core) et le client WebAssembly (`HttpClient`) :

* **`BL_Tournament.Shared`** : Contient les DTOs (`Auth`, `Users`, `Roles`, `Tournaments`), l'énumération `UserRole` (`Admin`, `TournamentManager`, `Player`) et les interfaces communes (`IAuthService`, `IUserService`, `IRoleService`, `ITournamentService`).
* **`BL_Tournament` (Server)** : Contient le `AppDbContext`, les entités EF Core, les configurations Fluent API (`IEntityTypeConfiguration<T>`), le service de hachage PBKDF2 (`PasswordHasher`), les services serveur et les contrôleurs REST (`AuthController`, `UsersController`, `RolesController`, `TournamentsController`).
* **`BL_Tournament.Client` (WebAssembly)** : Contient les services clients (`HttpClient`), la persistance d'état d'authentification (`PersistentClientAuthenticationStateProvider`), le système de notifications (`ToastService`) et les pages interactives (`InteractiveAuto`).

---

## Fonctionnalités principales

### 1. Authentification & Sécurité (sans Identity)
* **Connexion / Déconnexion (`/auth/login`)** : Authentification par cookies sécurisés avec persistance d'état entre le serveur et WebAssembly.
* **Hachage sécurisé** : Implémentation personnalisée **PBKDF2 avec SHA-512** (350 000 itérations, sel aléatoire de 256 bits et comparaison à temps constant).
* **Gestion des rôles (`UserRole`)** :
  * **`Admin`** : Accès complet, création/édition des comptes utilisateurs, attribution des rôles, suppression logique (`IsDeleted`) et restauration.
  * **`TournamentManager`** : Création de tournois, inscription de participants, génération des rencontres et encodage des scores.
  * **`Player`** : Consultation des tournois, classements et suivi de ses participations (`/my-tournaments`).

### 2. Accueil (`/`)
* Bannière d'accès rapide selon le rôle connecté.
* Indicateurs globaux (total des tournois, tournois actifs, joueurs inscrits, matchs joués).
* Cartes d'aperçu des tournois en cours et à venir avec barre de progression.

### 3. Gestion des Tournois (`/tournaments`)
* **Liste des tournois (`QuickGrid`)** : Filtrage par discipline et recherche par nom ou organisateur, ajout rapide de participants via fenêtre modale tant que le tournoi n'a pas démarré.
* **Création de tournoi (`/tournaments/create`)** : Configuration de la discipline, des dates, du nombre maximum de participants et du barème de points (Victoire, Nul, Défaite).
* **Détail d'un tournoi (`/tournaments/{id}`)** :
  * **Standings** : Classement calculé dynamiquement (Joués, Gagnés, Nuls, Perdus, Points Pour/Contre, Différence, Points).
  * **Matches** : Génération automatique des journées via l'algorithme **Round-Robin** (aller simple ou aller-retour, gestion automatique des nombres impairs et ajout possible de séries de matchs supplémentaires) et saisie directe des scores.
  * **Participants** : Inscription d'invités ou liaison avec un utilisateur enregistré (`UserId`).

### 4. Administration des Utilisateurs (`/admin/users` & `/admin/roles`)
* Liste paginée avec `QuickGrid`, filtre par rôle, recherche et option d'affichage des comptes désactivés (`Show deleted users`).
* Fiche détaillée et édition complète (`/admin/users/{id}`) avec historique des tournois gérés et des participations.
* Création de nouveaux comptes utilisateurs réservée à l'administrateur (`/auth/register`).

---

## Endpoints API exposés

| Contrôleur | Méthode | Route | Description |
| :--- | :--- | :--- | :--- |
| **Auth** | `POST` | `/api/auth/login` | Authentifie l'utilisateur et pose le cookie de session |
| **Auth** | `POST` | `/api/auth/logout` | Déconnecte l'utilisateur courant |
| **Auth** | `POST` | `/api/auth/register` | Crée un nouvel utilisateur avec choix du rôle (`Admin` uniquement) |
| **Roles** | `GET` | `/api/roles` | Liste des rôles système et nombre d'utilisateurs par rôle |
| **Users** | `GET` | `/api/users` | Liste filtrable des utilisateurs (`?roleId=&search=&includeDeleted=`) |
| **Users** | `GET` | `/api/users/{id}` | Fiche détaillée d'un utilisateur |
| **Users** | `PUT` | `/api/users/{id}` | Met à jour les informations d'un utilisateur |
| **Users** | `DELETE` | `/api/users/{id}` | Suppression logique (`IsDeleted = true`) |
| **Users** | `POST` | `/api/users/{id}/restore` | Restaure un compte désactivé (`IsDeleted = false`) |
| **Tournaments** | `GET` | `/api/tournaments` | Liste filtrable des tournois (`?discipline=&search=`) |
| **Tournaments** | `GET` | `/api/tournaments/{id}` | Détail complet, participants, matchs et classement |
| **Tournaments** | `POST` | `/api/tournaments` | Crée un nouveau tournoi |
| **Tournaments** | `POST` | `/api/tournaments/{id}/participants` | Inscrit un participant au tournoi |
| **Tournaments** | `DELETE` | `/api/tournaments/{id}/participants/{participantId}` | Retire un participant avant le début des matchs |
| **Tournaments** | `POST` | `/api/tournaments/{id}/generate-schedule` | Génère une série de matchs Round-Robin (`?doubleRoundRobin=`) |
| **Tournaments** | `PUT` | `/api/tournaments/matches/{matchId}/score` | Enregistre ou modifie le score d'un match |
| **Tournaments** | `POST` | `/api/tournaments/{id}/toggle-finished` | Clôture ou rouvre un tournoi |

---

## Prérequis et démarrage

### Prérequis
* [.NET SDK](https://microsoft.com) (.NET 10)
* SQL Server (LocalDB ou instance SQL Server complète)

### Installation et configuration

1. **Cloner le dépôt** :
   ```bash
   git clone <url-de-votre-depot>
   cd BL_Tournament
   ```

2. **Configurer la chaîne de connexion** dans `BL_Tournament/appsettings.json` :
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BL_Tournament_Db;Trusted_Connection=True;TrustServerCertificate=True"
     }
   }
   ```

3. **Créer la base de données** (génération et application des migrations Entity Framework Core en ciblant le projet serveur `BL_Tournament`) :
   * **Via .NET CLI** :
     ```bash
     dotnet ef migrations add InitialCreate --project BL_Tournament
     dotnet ef database update --project BL_Tournament
     ```
   * **Ou via la Console du Gestionnaire de package (Visual Studio)** :
     ```powershell
     Add-Migration InitialCreate
     Update-Database
     ```
   *(La migration initialise automatiquement les 3 rôles ainsi que le compte administrateur par défaut : `admin@admin.com` / `Test1234?`).*

4. **Lancer l'application** :
   ```bash
   dotnet run --project BL_Tournament
   ```
   Ouvrir ensuite le navigateur à l'adresse indiquée dans la console.
