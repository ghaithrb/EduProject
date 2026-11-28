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
