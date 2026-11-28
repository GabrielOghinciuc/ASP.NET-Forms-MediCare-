<%@ Page Title="Gestiune Pacienti" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Pacienti.aspx.cs" Inherits="PA.Pacienti" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <div>
            <h2 class="fw-bold mb-0">Gestiune Pacienti</h2>
            <p class="text-muted small mb-0">
                Formular cu validare Regex (<code>RegularExpressionValidator</code> + <code>ValidareRegex.cs</code>), ADO.NET deconectat (<code>DataSet</code>) si <code>&lt;asp:GridView&gt;</code>.
            </p>
        </div>
    </div>

    <asp:Label ID="lblFeedback" runat="server" Visible="false" CssClass="d-block mb-3"></asp:Label>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="card card-modern p-4">
                <h5 class="fw-bold text-primary mb-3">Adauga Pacient Nou</h5>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">Nume complet</label>
                    <asp:TextBox ID="txtNume" runat="server" CssClass="form-control form-control-sm" placeholder="ex: Andrei Ionescu" />
                    <asp:RequiredFieldValidator ID="rfvNume" runat="server" ControlToValidate="txtNume"
                        ValidationGroup="AdaugaPacient" ErrorMessage="Numele este obligatoriu." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revNume" runat="server" ControlToValidate="txtNume"
                        ValidationGroup="AdaugaPacient" ValidationExpression="^[A-Za-zĂÂÎȘȚăâîșț\s\-\.]{3,120}$"
                        ErrorMessage="Introduceti un nume valid (minim 3 litere)." CssClass="text-danger small" Display="Dynamic" />
                </div>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">CNP (13 cifre)</label>
                    <asp:TextBox ID="txtCnp" runat="server" CssClass="form-control form-control-sm" MaxLength="13" placeholder="ex: 1950412400123" />
                    <asp:RequiredFieldValidator ID="rfvCnp" runat="server" ControlToValidate="txtCnp"
                        ValidationGroup="AdaugaPacient" ErrorMessage="CNP-ul este obligatoriu." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revCnp" runat="server" ControlToValidate="txtCnp"
                        ValidationGroup="AdaugaPacient" ValidationExpression="^[1-8][0-9]{12}$"
                        ErrorMessage="CNP invalid (13 cifre)." CssClass="text-danger small" Display="Dynamic" />
                </div>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-control-sm" placeholder="ex: pacient@email.ro" />
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                        ValidationGroup="AdaugaPacient" ErrorMessage="Email-ul este obligatoriu." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                        ValidationGroup="AdaugaPacient" ValidationExpression="^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$"
                        ErrorMessage="Format email invalid." CssClass="text-danger small" Display="Dynamic" />
                </div>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">Telefon (format RO)</label>
                    <asp:TextBox ID="txtTelefon" runat="server" CssClass="form-control form-control-sm" placeholder="ex: 0721234567" />
                    <asp:RequiredFieldValidator ID="rfvTelefon" runat="server" ControlToValidate="txtTelefon"
                        ValidationGroup="AdaugaPacient" ErrorMessage="Telefonul este obligatoriu." CssClass="text-danger small" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revTelefon" runat="server" ControlToValidate="txtTelefon"
                        ValidationGroup="AdaugaPacient" ValidationExpression="^(\+40|0)[237][0-9]{8}$"
                        ErrorMessage="Format invalid (ex: 0721234567 sau +40721234567)." CssClass="text-danger small" Display="Dynamic" />
                </div>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">Data nasterii</label>
                    <asp:TextBox ID="txtDataNasterii" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                    <asp:RequiredFieldValidator ID="rfvDataNasterii" runat="server" ControlToValidate="txtDataNasterii"
                        ValidationGroup="AdaugaPacient" ErrorMessage="Data nasterii este obligatorie." CssClass="text-danger small" Display="Dynamic" />
                </div>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">Oras</label>
                    <asp:DropDownList ID="ddlOras" runat="server" CssClass="form-select form-select-sm">
                        <asp:ListItem Text="Bucuresti" Value="Bucuresti" />
                        <asp:ListItem Text="Cluj-Napoca" Value="Cluj-Napoca" />
                        <asp:ListItem Text="Timisoara" Value="Timisoara" />
                        <asp:ListItem Text="Iasi" Value="Iasi" />
                        <asp:ListItem Text="Brasov" Value="Brasov" />
                        <asp:ListItem Text="Constanta" Value="Constanta" />
                    </asp:DropDownList>
                </div>

                <div class="mb-3">
                    <label class="form-label small fw-semibold">Adresa</label>
                    <asp:TextBox ID="txtAdresa" runat="server" CssClass="form-control form-control-sm" placeholder="Strada, nr." />
                    <asp:RequiredFieldValidator ID="rfvAdresa" runat="server" ControlToValidate="txtAdresa"
                        ValidationGroup="AdaugaPacient" ErrorMessage="Adresa este obligatorie." CssClass="text-danger small" Display="Dynamic" />
                </div>

                <asp:Button ID="btnAdaugaPacient" runat="server" Text="Salveaza Pacient"
                    ValidationGroup="AdaugaPacient" OnClick="btnAdaugaPacient_Click"
                    CssClass="btn btn-primary w-100 fw-semibold" />
            </div>
        </div>

        <div class="col-lg-8">
            <div class="card card-modern p-4">
                <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                    <h5 class="fw-bold mb-0">Lista Pacienti (GridView + DataSet)</h5>
                    <div class="d-flex gap-2">
                        <asp:TextBox ID="txtCautare" runat="server" CssClass="form-control form-control-sm" placeholder="Cauta nume, CNP, oras..." />
                        <asp:Button ID="btnCauta" runat="server" Text="Cauta" OnClick="btnCauta_Click" CausesValidation="false" CssClass="btn btn-outline-primary btn-sm" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="false" CssClass="btn btn-outline-secondary btn-sm" />
                    </div>
                </div>

                <div class="table-responsive">
                    <asp:GridView ID="gvPacienti" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="Id"
                        AllowPaging="True"
                        PageSize="6"
                        AllowSorting="True"
                        CssClass="table table-hover table-sm align-middle grid-modern"
                        OnPageIndexChanging="gvPacienti_PageIndexChanging"
                        OnSorting="gvPacienti_Sorting"
                        OnRowEditing="gvPacienti_RowEditing"
                        OnRowCancelingEdit="gvPacienti_RowCancelingEdit"
                        OnRowUpdating="gvPacienti_RowUpdating"
                        OnRowDeleting="gvPacienti_RowDeleting"
                        OnSelectedIndexChanged="gvPacienti_SelectedIndexChanged"
                        EmptyDataText="Nu exista pacienti care sa corespunda criteriilor.">
                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" SortExpression="Id" />
                            <asp:BoundField DataField="NumeComplet" HeaderText="Nume" SortExpression="NumeComplet" />
                            <asp:BoundField DataField="CNP" HeaderText="CNP" ReadOnly="True" SortExpression="CNP" />
                            <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email" />
                            <asp:BoundField DataField="Telefon" HeaderText="Telefon" />
                            <asp:BoundField DataField="Oras" HeaderText="Oras" SortExpression="Oras" />
                            <asp:BoundField DataField="Adresa" HeaderText="Adresa" />
                            <asp:CommandField ShowSelectButton="True" SelectText="Detalii" ShowEditButton="True" EditText="Edit"
                                UpdateText="Salveaza" CancelText="Anuleaza" ShowDeleteButton="True" DeleteText="Sterge" />
                        </Columns>
                        <PagerStyle CssClass="pagination-ys" />
                    </asp:GridView>
                </div>

                <asp:Panel ID="pnlDetaliuPacient" runat="server" Visible="false" CssClass="mt-3 p-3 bg-light rounded border">
                    <div class="fw-bold text-primary">Detalii obiect Pacient (clasa C# + metode):</div>
                    <asp:Label ID="lblDetaliuPacient" runat="server" CssClass="small" />
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
