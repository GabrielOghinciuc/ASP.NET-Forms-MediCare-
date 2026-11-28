# MediCare Pro - Sistem de Gestiune Clinica Medicala

Aplicatie web ASP.NET Web Forms + ASP.NET MVC 5 (.NET Framework 4.8.1) conectata la SQL Server LocalDB (`ClinicaDB.mdf`).

## Functionalitati principale
- **ASP.NET Web Forms**:
  - `Default.aspx` - Pagina principala a clinicii cu specializari, tarife si indicatori live.
  - `Login.aspx` - Autentificare cu `<asp:Login>` si Forms Authentication (`sp_AutentificareUtilizator`).
  - `Pacienti.aspx` - Formular cu validari Regex, ADO.NET deconectat (`DataSet`) si `<asp:GridView>` (paginare, sortare, editare, stergere).
  - `Programari.aspx` - Creare programari prin procedura stocata `sp_AdaugaProgramare` si serializare/deserializare XML & Binara.
  - `Statistici.aspx` - Grafice `<asp:Chart>`, analiza LINQ to Objects si harta interactiva ArcGIS Maps SDK.
  - `Raport.aspx` - Raport filtrabil (`sp_RaportProgramari`) cu tiparire si export CSV / XML.
  - `About.aspx` - Arhitectura si diagrama Entitate-Asociere (ERD).
- **ASP.NET MVC 5**:
  - `ClinicaMvcController` (`/ClinicaMvc/Index`, `/ClinicaMvc/Medici`, `/ClinicaMvc/DetaliiMedic`, `/ClinicaMvc/AdaugaMedic`, `/ClinicaMvc/AnalizaLinq`) cu Entity Framework 6 (`ClinicaDbContext`).
- **Baza de date SQL Server**:
  - 5 tabele relationale (`Specializari`, `Medici`, `Pacienti`, `Programari`, `Utilizatori`) si 4 proceduri stocate (`PA/App_Data/CreateDatabase.sql`).

## Conturi demo
- `admin` / `admin123` (Administrator)
- `doctor` / `doctor123` (Medic)
- `receptie` / `receptie123` (Receptie)

## Rulare locala
1. Deschide `PA.sln` in Visual Studio 2022.
2. Restaureaza pachetele NuGet daca este necesar (`Restore NuGet Packages`).
3. Apasa `F5` sau `Ctrl+F5` pentru a porni in IIS Express.
