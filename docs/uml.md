# Conception UML — EduProject

```mermaid
classDiagram
  User "1" --> "0..*" Subject : propose
  Subject "1" --> "0..*" AssignmentRequest
  User "1" --> "0..*" AssignmentRequest : étudiant
  Subject "1" --> "0..1" Project
  Project "1" --> "1..*" ProjectStudent
  Project "1" --> "0..*" Deliverable
  Project "1" --> "0..1" Defense
  Defense "1" --> "1..*" DefenseJury
  Project "1" --> "0..1" Evaluation
  User "1" --> "0..*" Notification
  class User { id; nom; email; role; isApproved }
  class Subject { code; titre; specialite; status }
  class AssignmentRequest { status; reason }
  class Project { code; status; progression }
  class Deliverable { type; fileUrl; status; remarque }
  class Defense { dateHeure; salle; status }
  class Evaluation { noteEncadrement; noteSoutenance; noteFinale }
```

## Séquence : dépôt et correction d'un livrable

```mermaid
sequenceDiagram
  Etudiant->>API: POST /deliverables
  API->>API: vérifier projet EnCours + fichier
  API->>DB: enregistrer Depose
  API->>DB: notification encadrant
  Encadrant->>API: PATCH /deliverables/{id}/decision
  API->>DB: Valide / Refuse / ACorriger
  API->>DB: notification étudiant
```
