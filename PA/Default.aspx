<%@ Page Title="Acasa" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PA._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="p-4 p-md-5 mb-4 rounded-3 text-white" style="background: linear-gradient(135deg, #0f172a 0%, #0369a1 60%, #0d9488 100%);">
        <div class="row align-items-center">
            <div class="col-lg-8">
                <span class="badge bg-light text-primary fw-semibold mb-2">Clinica Medicala Multidisciplinara | Bucuresti</span>
                <h1 class="display-6 fw-bold mb-3">Ingrijire medicala moderna, aproape de tine</h1>
                <p class="lead mb-4 opacity-90">
                    La <strong>MediCare Pro</strong> reunim medici primari si specialisti cu experienta, aparatura de diagnostic performanta
                    si programari rapide pentru intreaga familie.
                </p>
                <div class="d-flex flex-wrap gap-2">
                    <a href="Programari.aspx" class="btn btn-light text-primary fw-semibold">Programeaza o consultatie</a>
                    <a href="Pacienti.aspx" class="btn btn-outline-light">Fisa &amp; Inregistrare Pacient</a>
                    <a href="ClinicaMvc/Medici" class="btn btn-outline-light">Echipa Medicala</a>
                </div>
            </div>
            <div class="col-lg-4 mt-4 mt-lg-0">
                <div class="bg-white bg-opacity-10 p-3 rounded-3 border border-white border-opacity-25">
                    <div class="fw-bold mb-2">Program &amp; Contact Rapid</div>
                    <div class="small mb-1">Luni - Vineri: <strong>08:00 - 20:00</strong></div>
                    <div class="small mb-1">Sambata: <strong>09:00 - 14:00</strong></div>
                    <div class="small mb-2">Adresa: Bd. Unirii nr. 45, Sector 3</div>
                    <div class="small border-top border-white border-opacity-25 pt-2">
                        Receptie: <strong>021 555 0100</strong>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlEroare" runat="server" Visible="false" CssClass="alert alert-danger"></asp:Panel>

    <div class="row g-3 mb-4">
        <div class="col-md-3">
            <div class="card kpi-card p-3 border-start border-4 border-primary">
                <div class="text-muted small">Pacienti in evidenta</div>
                <div class="fs-2 fw-bold text-primary"><asp:Label ID="lblTotalPacienti" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card kpi-card p-3 border-start border-4 border-info">
                <div class="text-muted small">Medici specialisti</div>
                <div class="fs-2 fw-bold text-info"><asp:Label ID="lblTotalMedici" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card kpi-card p-3 border-start border-4 border-warning">
                <div class="text-muted small">Consultatii inregistrate</div>
                <div class="fs-2 fw-bold text-warning"><asp:Label ID="lblTotalProgramari" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card kpi-card p-3 border-start border-4 border-success">
                <div class="text-muted small">Incasari finalizate (RON)</div>
                <div class="fs-2 fw-bold text-success"><asp:Label ID="lblVenitTotal" runat="server" Text="0" /></div>
            </div>
        </div>
    </div>

    <div class="card card-modern p-4 mb-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <div>
                <h4 class="fw-bold mb-0">Specializari &amp; Tarife Consultatii</h4>
                <p class="text-muted small mb-0">Cabinete disponibile in cadrul clinicii MediCare Pro</p>
            </div>
            <a href="Programari.aspx" class="btn btn-primary btn-sm fw-semibold">Rezerva loc</a>
        </div>

        <asp:Repeater ID="rptSpecializari" runat="server">
            <HeaderTemplate>
                <div class="row g-3">
            </HeaderTemplate>
            <ItemTemplate>
                <div class="col-md-6 col-lg-4">
                    <div class="p-3 border rounded-3 h-100 bg-light">
                        <div class="d-flex justify-content-between align-items-start mb-1">
                            <h6 class="fw-bold text-primary mb-0"><%# Eval("Nume") %></h6>
                            <span class="badge bg-success"><%# Eval("TarifStandard", "{0:N0} RON") %></span>
                        </div>
                        <p class="small text-muted mb-2"><%# Eval("Descriere") %></p>
                        <div class="small text-dark"><strong>Locatie:</strong> <%# Eval("LocatieCabinet") %></div>
                    </div>
                </div>
            </ItemTemplate>
            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <div class="row g-4">
        <div class="col-md-4">
            <div class="card card-modern h-100 p-4">
                <h5 class="fw-bold text-primary">Gestiune Pacienti</h5>
                <p class="small text-muted">Inregistreaza pacienti noi, actualizeaza datele de contact si consulta istoricul complet.</p>
                <a href="Pacienti.aspx" class="btn btn-outline-primary btn-sm mt-auto align-self-start">Deschide Pacienti</a>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card card-modern h-100 p-4">
                <h5 class="fw-bold text-success">Statistici &amp; Harta Acoperire</h5>
                <p class="small text-muted">Vizualizeaza distributia consultatiilor pe specializari si harta pacientilor clinicii.</p>
                <a href="Statistici.aspx" class="btn btn-outline-success btn-sm mt-auto align-self-start">Vezi Statistici</a>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card card-modern h-100 p-4">
                <h5 class="fw-bold text-dark">Raport Activitate</h5>
                <p class="small text-muted">Genereaza rapoarte lunare pe specializari si exporta situatia consultatiilor pentru receptie.</p>
                <a href="Raport.aspx" class="btn btn-outline-dark btn-sm mt-auto align-self-start">Genereaza Raport</a>
            </div>
        </div>
    </div>
</asp:Content>
