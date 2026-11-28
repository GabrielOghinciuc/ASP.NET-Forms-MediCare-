<%@ Page Title="Arhitectura & Diagrama ERD" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="PA.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="fw-bold mb-1">Arhitectura Aplicatiei &amp; Diagrama Entitate-Asociere (ERD)</h2>
    <p class="text-muted small mb-4">
        Prezentare structurata a bazei de date SQL Server, a modelului Entity Framework 6 si a componentelor implementate.
    </p>

    <div class="card card-modern p-4 mb-4">
        <h5 class="fw-bold text-primary mb-3">Diagrama Entitate-Asociere (ERD) - ClinicaDB</h5>
        <div class="text-center border rounded p-2 bg-light">
            <img src="Content/erd-clinica.svg" alt="Diagrama ERD ClinicaDB" class="img-fluid" style="max-height: 580px;" />
        </div>
    </div>

    <div class="row g-4">
        <div class="col-md-6">
            <div class="card card-modern p-4 h-100">
                <h5 class="fw-bold mb-3">Tabele SQL Server &amp; Entity Framework 6</h5>
                <ul class="small mb-0">
                    <li><strong>Specializari</strong>: PK <code>Id</code>, <code>Nume</code> (UNIQUE), <code>TarifStandard</code>, <code>LocatieCabinet</code>.</li>
                    <li><strong>Medici</strong>: PK <code>Id</code>, FK <code>SpecializareId</code>, <code>Email</code> (UNIQUE), <code>GradProfesional</code>.</li>
                    <li><strong>Pacienti</strong>: PK <code>Id</code>, <code>CNP</code> (UNIQUE), <code>Email</code>, <code>Telefon</code>, <code>Latitudine</code>, <code>Longitudine</code>.</li>
                    <li><strong>Programari</strong>: PK <code>Id</code>, FK <code>PacientId</code>, FK <code>MedicId</code>, <code>Status</code> (CHECK), <code>CostTotal</code>.</li>
                    <li><strong>Utilizatori</strong>: PK <code>Id</code>, <code>NumeUtilizator</code> (UNIQUE), <code>Parola</code>, <code>Rol</code>.</li>
                </ul>
            </div>
        </div>
        <div class="col-md-6">
            <div class="card card-modern p-4 h-100">
                <h5 class="fw-bold mb-3">Proceduri Stocate &amp; Tehnologii</h5>
                <ul class="small mb-0">
                    <li><code>sp_AdaugaProgramare</code> - calculeaza tariful cu discount si returneaza <code>SCOPE_IDENTITY()</code>.</li>
                    <li><code>sp_StatisticiPeSpecializare</code> - agregare SQL pentru graficul <code>&lt;asp:Chart&gt;</code>.</li>
                    <li><code>sp_RaportProgramari</code> - filtrare dinamica pentru pagina <code>Raport.aspx</code>.</li>
                    <li><code>sp_AutentificareUtilizator</code> - autentificare pentru <code>&lt;asp:Login&gt;</code>.</li>
                    <li><code>ClinicaDbContext</code> (EF6) + <code>AdoNetRepository</code> (Connected &amp; Disconnected).</li>
                </ul>
            </div>
        </div>
    </div>
</asp:Content>
