# Diagrama Entitate-Asociere (ERD) — ClinicaDB

Baza de date SQL Server (`ClinicaDB.mdf` pe `(LocalDB)\MSSQLLocalDB`) conține 5 tabele relaționale și 4 proceduri stocate.

```mermaid
erDiagram
    SPECIALIZARI ||--o{ MEDICI : "are"
    MEDICI ||--o{ PROGRAMARI : "efectueaza"
    PACIENTI ||--o{ PROGRAMARI : "rezerva"

    SPECIALIZARI {
        int Id PK
        nvarchar Nume UK
        nvarchar Descriere
        decimal TarifStandard
        nvarchar LocatieCabinet
    }

    MEDICI {
        int Id PK
        nvarchar NumeComplet
        int SpecializareId FK
        nvarchar Email UK
        nvarchar Telefon
        nvarchar GradProfesional
        bit Activ
    }

    PACIENTI {
        int Id PK
        nvarchar NumeComplet
        char CNP UK
        nvarchar Email
        nvarchar Telefon
        date DataNasterii
        nvarchar Oras
        nvarchar Adresa
        float Latitudine
        float Longitudine
    }

    PROGRAMARI {
        int Id PK
        int PacientId FK
        int MedicId FK
        datetime DataOra
        nvarchar Status
        decimal CostTotal
        nvarchar Observatii
        datetime DataCrearii
    }

    UTILIZATORI {
        int Id PK
        nvarchar NumeUtilizator UK
        nvarchar Parola
        nvarchar Rol
        nvarchar NumeComplet
        nvarchar Email
    }
```

## Relații și Constrângeri
- **Specializari (1) → Medici (N)**: fiecare medic aparține unei specializări (`FK_Medici_Specializari`).
- **Medici (1) → Programari (N)**: un medic poate avea mai multe programări (`FK_Programari_Medici`).
- **Pacienti (1) → Programari (N)**: un pacient poate avea mai multe programări (`FK_Programari_Pacienti`, cu `ON DELETE CASCADE`).
- **Proceduri Stocate**: `sp_AdaugaProgramare`, `sp_StatisticiPeSpecializare`, `sp_RaportProgramari`, `sp_AutentificareUtilizator`.
