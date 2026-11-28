<%@ Page Title="Raport Activitate" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Raport.aspx.cs" Inherits="PA.Raport" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2 no-print">
        <div>
            <h2 class="fw-bold mb-0">Raport Activitate &amp; Incasari Clinica</h2>
            <p class="text-muted small mb-0">
                Raport dinamic generat prin procedura stocata <code>sp_RaportProgramari</code>, cu sumarizare financiara, imprimare si export CSV / XML.
            </p>
        </div>
        <div class="d-flex gap-2">
            <button type="button" onclick="window.print()" class="btn btn-outline-dark btn-sm">Tipareste / Salveaza PDF</button>
            <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="btnExportCsv_Click" CssClass="btn btn-success btn-sm" />
            <asp:Button ID="btnExportXmlRaport" runat="server" Text="Export XML" OnClick="btnExportXmlRaport_Click" CssClass="btn btn-primary btn-sm" />
        </div>
    </div>

    <asp:Panel ID="pnlEroare" runat="server" Visible="false" CssClass="alert alert-danger"></asp:Panel>

    <div class="card card-modern p-3 mb-4 no-print">
        <div class="row g-2 align-items-end">
            <div class="col-md-3">
                <label class="form-label small fw-semibold">Specializare</label>
                <asp:DropDownList ID="ddlSpecializare" runat="server" CssClass="form-select form-select-sm" />
            </div>
            <div class="col-md-2">
                <label class="form-label small fw-semibold">Status</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select form-select-sm">
                    <asp:ListItem Text="Toate" Value="" />
                    <asp:ListItem Text="Programata" Value="Programata" />
                    <asp:ListItem Text="Finalizata" Value="Finalizata" />
                    <asp:ListItem Text="Anulata" Value="Anulata" />
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <label class="form-label small fw-semibold">De la data</label>
                <asp:TextBox ID="txtDataStart" runat="server" TextMode="Date" CssClass="form-control form-control-sm" />
            </div>
            <div class="col-md-2">
                <label class="form-label small fw-semibold">Pana la data</label>
                <asp:TextBox ID="txtDataEnd" runat="server" TextMode="Date" CssClass="form-control form-control-sm" />
            </div>
            <div class="col-md-3 d-flex gap-2">
                <asp:Button ID="btnGenereazaRaport" runat="server" Text="Genereaza Raport" OnClick="btnGenereazaRaport_Click" CssClass="btn btn-primary btn-sm flex-grow-1 fw-semibold" />
                <asp:Button ID="btnResetFiltre" runat="server" Text="Reset" OnClick="btnResetFiltre_Click" CssClass="btn btn-outline-secondary btn-sm" />
            </div>
        </div>
    </div>

    <div class="card card-modern p-4">
        <div class="d-flex justify-content-between align-items-start border-bottom pb-3 mb-3">
            <div>
                <h4 class="fw-bold mb-1">RAPORT OFICIAL CONSULTATII MEDICALE - MEDICARE PRO</h4>
                <div class="text-muted small">
                    Generat la: <strong><asp:Label ID="lblDataGenerare" runat="server" /></strong> |
                    Utilizator: <strong><asp:Label ID="lblOperator" runat="server" /></strong>
                </div>
            </div>
            <div class="text-end">
                <div class="small text-muted">Total Inregistrari</div>
                <div class="fs-4 fw-bold text-primary"><asp:Label ID="lblNumarInregistrari" runat="server" Text="0" /></div>
            </div>
        </div>

        <div class="row g-3 mb-4">
            <div class="col-md-4">
                <div class="p-3 bg-light rounded border">
                    <div class="small text-muted">Valoare Totala (excl. anulate)</div>
                    <div class="fs-5 fw-bold text-success"><asp:Label ID="lblTotalValoare" runat="server" Text="0.00" /> RON</div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="p-3 bg-light rounded border">
                    <div class="small text-muted">Tarif Mediu Consultatie</div>
                    <div class="fs-5 fw-bold text-primary"><asp:Label ID="lblTarifMediu" runat="server" Text="0.00" /> RON</div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="p-3 bg-light rounded border">
                    <div class="small text-muted">Consultatii Finalizate</div>
                    <div class="fs-5 fw-bold text-dark"><asp:Label ID="lblFinalizate" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gvRaport" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-sm align-middle grid-modern"
                EmptyDataText="Nu exista inregistrari pentru filtrele selectate.">
                <Columns>
                    <asp:BoundField DataField="ProgramareId" HeaderText="ID" />
                    <asp:BoundField DataField="DataOra" HeaderText="Data/Ora" DataFormatString="{0:dd.MM.yyyy HH:mm}" />
                    <asp:BoundField DataField="Pacient" HeaderText="Pacient" />
                    <asp:BoundField DataField="CNP" HeaderText="CNP" />
                    <asp:BoundField DataField="Oras" HeaderText="Oras" />
                    <asp:BoundField DataField="Medic" HeaderText="Medic" />
                    <asp:BoundField DataField="Specializare" HeaderText="Specializare" />
                    <asp:BoundField DataField="LocatieCabinet" HeaderText="Cabinet" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="CostTotal" HeaderText="Cost (RON)" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
