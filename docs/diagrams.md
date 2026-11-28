# Conception UML — EduProject

## 1. Diagramme de cas d'utilisation

```mermaid
flowchart LR
  V[Visiteur] --> I[Consulter accueil et aide]
  V --> R[Créer un compte]
  U[Utilisateur authentifié] --> P[Consulter/modifier profil]
  U --> N[Consulter notifications]
  E[Étudiant] --> S[Consulter et rechercher sujets validés]
  E --> A[Demander affectation]
  E --> D[Déposer livrable]
  E --> Q[Consulter résultat]
  C[Encadrant] --> T[Proposer sujet]
  C --> B[Suivre projets encadrés]
  C --> L[Décider sur livrable]
  C --> CE[Attribuer note encadrement]
  AD[Administrateur] --> VU[Valider comptes]
  AD --> VS[Valider/rejeter sujets]
  AD --> AF[Affecter sujet]
  AD --> PL[Planifier soutenance]
  J[Membre de jury] --> CJ[Consulter projets affectés]
  J --> NJ[Attribuer note soutenance]
  R --> VU
  A --> C
  D --> C
```

## 2. Diagramme de classes

```mermaid
classDiagram
  class User { +int Id; +string Email; +Role Role; +bool IsApproved }
  class Subject { +string Code; +string Titre; +SubjectStatus Status; +int MaxEtudiants }
  class AssignmentRequest { +string Status; +string Reason }
  class Project { +string Code; +ProjectStatus Status; +int Progression }
  class ProjectStudent { +int ProjectId; +int StudentId }
  class Deliverable { +DeliverableType Type; +string FileUrl; +DeliverableStatus Status }
  class Defense { +string Code; +DateTime DateHeure; +string Salle; +string Status }
  class DefenseJury { +decimal Note; +string Remarque }
  class Evaluation { +decimal NoteEncadrement; +decimal NoteSoutenance; +decimal NoteFinale }
  class Notification { +int UserId; +string Message; +bool IsRead }
  User "1" --> "0..*" Subject : propose
  User "1" --> "0..*" AssignmentRequest : étudiant
  Subject "1" --> "0..*" AssignmentRequest
  Subject "1" --> "0..1" Project
  Project "1" --> "1..*" ProjectStudent
  Project "1" --> "0..*" Deliverable
  Project "1" --> "0..1" Defense
  Defense "1" --> "1..*" DefenseJury
  Project "1" --> "0..1" Evaluation
  User "1" --> "0..*" Notification
```

## 3. Diagrammes de séquence

### Inscription et validation d'un compte

```mermaid
sequenceDiagram
  actor Visiteur
  participant API
  participant DB as PostgreSQL
  actor Admin
  Visiteur->>API: POST /api/auth/register
  API->>DB: Enregistrer User(IsApproved=false)
  API-->>Visiteur: Demande créée
  Admin->>API: GET /api/admin/pending-users
  Admin->>API: PATCH /api/admin/users/{id}/approve
  API->>DB: IsApproved=true
  API-->>Admin: Compte validé
```

### Proposition et validation d'un sujet

```mermaid
sequenceDiagram
  actor Encadrant
  participant API
  participant DB as PostgreSQL
  actor Admin
  Encadrant->>API: POST /api/subjects
  API->>DB: Sujet(status=Propose)
  API-->>Encadrant: Sujet créé
  Admin->>API: PATCH /api/subjects/{id}/decision
  API->>DB: Sujet(status=Valide ou Rejete)
  API->>DB: Notification encadrant
  API-->>Admin: Décision enregistrée
```

### Dépôt et décision sur un livrable

```mermaid
sequenceDiagram
  actor Étudiant
  participant API
  participant DB as PostgreSQL
  actor Encadrant
  Étudiant->>API: POST /api/deliverables
  API->>API: Vérifier projet en cours et fichier
  API->>DB: Enregistrer livrable(Depose)
  API->>DB: Notification encadrant
  Encadrant->>API: PATCH /api/deliverables/{id}/decision
  API->>DB: Valide/Refuse/ACorriger
  API->>DB: Notification étudiant
```

## 4. Modèle relationnel PostgreSQL + SQL

```mermaid
erDiagram
  USERS ||--o{ SUBJECTS : propose
  USERS ||--o{ ASSIGNMENT_REQUESTS : demande
  SUBJECTS ||--o{ ASSIGNMENT_REQUESTS : concerne
  SUBJECTS ||--o| PROJECTS : produit
  PROJECTS ||--o{ PROJECT_STUDENTS : contient
  PROJECTS ||--o{ DELIVERABLES : possede
  PROJECTS ||--o| DEFENSES : planifie
  DEFENSES ||--o{ DEFENSE_JURIES : implique
  PROJECTS ||--o| EVALUATIONS : reçoit
  USERS ||--o{ NOTIFICATIONS : reçoit
  USERS { int id PK; varchar email UK; varchar password_hash; enum role; boolean is_approved }
  SUBJECTS { int id PK; varchar code UK; varchar titre; enum status; int encadrant_id FK }
  ASSIGNMENT_REQUESTS { int id PK; int subject_id FK; int student_id FK; varchar status }
  PROJECTS { int id PK; varchar code; int subject_id FK; int encadrant_id FK; enum status }
  PROJECT_STUDENTS { int project_id PK,FK; int student_id PK,FK }
  DELIVERABLES { int id PK; int project_id FK; int student_id FK; enum status; varchar file_url }
  DEFENSES { int id PK; int project_id FK; timestamp date_heure; varchar salle }
  DEFENSE_JURIES { int defense_id PK,FK; int jury_id PK,FK; decimal note }
  EVALUATIONS { int id PK; int project_id FK; decimal note_finale }
  NOTIFICATIONS { int id PK; int user_id FK; text message; boolean is_read }
```

### SQL relationnel simplifié

```sql
CREATE TABLE users (
  id SERIAL PRIMARY KEY, nom VARCHAR(100) NOT NULL, prenom VARCHAR(100) NOT NULL,
  email VARCHAR(255) UNIQUE NOT NULL, telephone VARCHAR(30), password_hash TEXT NOT NULL,
  role VARCHAR(20) NOT NULL, is_approved BOOLEAN NOT NULL DEFAULT FALSE,
  created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
CREATE TABLE subjects (
  id SERIAL PRIMARY KEY, code VARCHAR(50) UNIQUE NOT NULL, titre VARCHAR(200) NOT NULL,
  description TEXT NOT NULL, specialite VARCHAR(150) NOT NULL, competences TEXT NOT NULL,
  max_etudiants INT NOT NULL CHECK (max_etudiants > 0), status VARCHAR(20) NOT NULL,
  motif_rejet TEXT, date_proposition TIMESTAMPTZ NOT NULL DEFAULT now(), encadrant_id INT NOT NULL REFERENCES users(id)
);
CREATE TABLE projects (
  id SERIAL PRIMARY KEY, code VARCHAR(50) NOT NULL, titre VARCHAR(200) NOT NULL,
  description TEXT NOT NULL, subject_id INT NOT NULL REFERENCES subjects(id),
  encadrant_id INT NOT NULL REFERENCES users(id), status VARCHAR(30) NOT NULL,
  progression INT NOT NULL DEFAULT 0 CHECK (progression BETWEEN 0 AND 100),
  date_debut TIMESTAMPTZ NOT NULL, date_fin_prevue TIMESTAMPTZ NOT NULL
);
CREATE TABLE project_students (project_id INT REFERENCES projects(id), student_id INT REFERENCES users(id), PRIMARY KEY(project_id, student_id));
CREATE TABLE notifications (id SERIAL PRIMARY KEY, user_id INT REFERENCES users(id), message TEXT NOT NULL, is_read BOOLEAN DEFAULT FALSE, created_at TIMESTAMPTZ DEFAULT now());
```

Les quatre fichiers éditables diagrams.net correspondant à ces parties sont [use-case.drawio](./use-case.drawio), [classes.drawio](./classes.drawio), [sequences.drawio](./sequences.drawio) et [relational-model.drawio](./relational-model.drawio).
