# EduProject — version MVP

Plateforme de gestion des projets étudiants réalisée pour le devoir. Le périmètre est volontairement compact : inscription/validation, sujets, demandes d'affectation, livrables et notifications automatiques. Les notes et soutenances peuvent être ajoutées dans le même modèle sans changer le cœur.

## Lancer

1. Créer PostgreSQL et une base `eduproject` (ou adapter `EduProject.Api/appsettings.json`).
2. Depuis `EduProject.Api`, exécuter `dotnet restore` puis `dotnet run`.
3. Ouvrir `/swagger` pour tester les endpoints.

Le schéma est créé automatiquement au premier lancement (`EnsureCreated`). Pour un rendu professionnel, remplacer ensuite par des migrations EF Core.

## Parcours de démonstration

Créer un compte encadrant et un compte étudiant (`POST /api/auth/register`), créer un compte admin directement en base, approuver les comptes via `api/admin/users/{id}/approve`, puis : encadrant propose un sujet → admin valide → étudiant consulte/recherche → admin enregistre la demande → étudiant dépose un livrable → encadrant décide. Chaque événement important ajoute une notification.

## API principale

`POST /api/auth/register`, `POST /api/auth/login`, `GET/POST /api/subjects`, `PATCH /api/subjects/{id}/decision`, `GET /api/notifications`, `POST /api/deliverables`, `PATCH /api/deliverables/{id}/decision`, `GET /api/admin/pending-users`, `PATCH /api/admin/users/{id}/approve`, `POST /api/admin/assignments`.

# EduProject — Rapport de réalisation

**Module :** Développement d'applications Web  
**Technologies :** ASP.NET Core 8 Web API, Entity Framework Core, PostgreSQL 17, JWT, Swagger/OpenAPI  
**Projet :** Plateforme de gestion des projets étudiants

## 1. Présentation

EduProject centralise le cycle de vie d'un projet étudiant. La version réalisée couvre l'inscription, la validation des comptes, la proposition et validation des sujets, la consultation des sujets, le dépôt des livrables et les notifications automatiques.

## 2. Architecture technique

- API REST ASP.NET Core dans `EduProject.Api/Controllers`.
- Entity Framework Core avec PostgreSQL 17.
- Mots de passe hachés par BCrypt et authentification JWT.
- Swagger UI pour documenter et tester les endpoints.
- Notifications créées automatiquement lors des opérations importantes.

Le schéma relationnel est décrit dans [uml.md](./uml.md). La connexion PostgreSQL est configurée dans [appsettings.json](../EduProject.Api/appsettings.json).

## 3. Démarrage

```powershell
cd EduProject.Api
dotnet restore
dotnet run
```

Ouvrir `http://localhost:5046/swagger`. La base PostgreSQL doit être démarrée sur le port `5433`. Au premier lancement, les tables sont créées automatiquement et un administrateur de démonstration est disponible : `admin@eduproject.tn` / `Admin123!`.

## 4. Captures et interprétation

### Base de données PostgreSQL

![PostgreSQL 17](../captures/database%20pg17.png)

Cette capture montre l'instance PostgreSQL 17 et la base `eduproject` utilisée par l'API.

### Inscription étudiant

![Inscription étudiant](../captures/register.png)

L'utilisateur saisit ses informations et choisit le rôle étudiant (`role: 0`). Le compte est créé en attente de validation.

![Inscription terminée](../captures/register%20done.png)

La réponse confirme la création du compte et indique que la demande est envoyée à l'administrateur.

### Connexion et autorisation admin

![Connexion admin](../captures/login%20admin.png)

![Autorisation Swagger](../captures/admin%20autorasiation.png)

L'admin reçoit un JWT puis l'utilise dans Swagger avec **Authorize**. Sans ce token, l'API retourne `401 Unauthorized`.

### Validation d'un compte étudiant

![Utilisateurs en attente](../captures/user%20padding%20by%20admin.png)

![Approbation étudiant](../captures/approve%20user%20with%20id%201%20by%20admin.png)

![Login après approbation](../captures/login%20user%20after%20approved%20by%20admin.png)

L'admin consulte les comptes en attente puis appelle `PATCH /api/admin/users/{id}/approve`. Après validation, l'étudiant peut se connecter.

### Validation d'un encadrant

![Inscription encadrant](../captures/register%20encardent.png)

![Encadrant en attente](../captures/pandding%20encadrent%20to%20login%20by%20admin.png)

![Approbation encadrant](../captures/approve%20encadrent%20to%20login%20by%20admin.png)

![Login encadrant](../captures/encarent%20login%20done%20after%20approved.png)

Le même mécanisme protège les encadrants avant leur accès aux fonctions de proposition.

### Proposition et validation d'un sujet

![Proposition de sujet](../captures/encarent%20post%20subject.png)

![Décision admin sur le sujet](../captures/PATCH%20apisubjects1decision.png)

L'encadrant crée un sujet à l'état `Propose`. L'admin le valide ou le rejette avec `PATCH /api/subjects/{id}/decision`; une validation rend le sujet visible aux étudiants.

### Consultation des sujets

![Sujets visibles](../captures/get%20subject%20by%20user%201.png)

L'étudiant consulte les sujets validés et peut rechercher par titre ou spécialité.

## 5. Endpoints principaux

| Fonction | Endpoint | Rôle |
|---|---|---|
| Inscription | `POST /api/auth/register` | Public |
| Connexion | `POST /api/auth/login` | Public |
| Comptes en attente | `GET /api/admin/pending-users` | Admin |
| Valider un compte | `PATCH /api/admin/users/{id}/approve` | Admin |
| Créer un sujet | `POST /api/subjects` | Encadrant |
| Sujets validés | `GET /api/subjects` | Authentifié |
| Valider un sujet | `PATCH /api/subjects/{id}/decision` | Admin |
| Affectation | `POST /api/admin/assignments` | Admin |
| Livrables | `POST /api/deliverables` | Étudiant |
| Notifications | `GET /api/notifications` | Authentifié |

## 6. Résultat

Le scénario inscription → validation → connexion → proposition → validation d'un sujet est fonctionnel et vérifié dans Swagger. Les modèles de soutenance et d'évaluation existent déjà dans la base. Pour couvrir entièrement le cahier des charges, il restera à ajouter les routes d'acceptation des demandes par l'encadrant, de création du projet, de planification de soutenance et de calcul de la note finale.

## 7. Conclusion

EduProject fournit une base REST claire et extensible, avec séparation des rôles, sécurité JWT, PostgreSQL et notifications, conforme au parcours principal demandé.

