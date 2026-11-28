<%@ Page Title="Programari & Serializare" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Programari.aspx.cs" Inherits="PA.Programari" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-3">
        <h2 class="fw-bold mb-0">Programari Consultatii &amp; Serializare XML / Binara</h2>
        <p class="text-muted small mb-0">
            Crearea programarilor apeleaza procedura stocata <code>sp_AdaugaProgramare</code> via ADO.NET.
            Serializarea foloseste <code>XmlSerializer</code> si <code>BinaryFormatter</code> cu tratare <code>try-catch-throw-finally</code>.
        </p>
    </div>

    <asp:Label ID="lblFeedback" runat="server" Visible="false" CssClass="d-block mb-3"></asp:Label>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="card card-modern p-4 mb-4">
                <h5 class="fw-bold text-primary mb-3">Programare Noua (Stored Procedure)</h5>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">Pacient</label>
                    <asp:DropDownList ID="ddlPacient" runat="server" CssClass="form-select form-select-sm" />
                </div>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">Medic &amp; Specializare</label>
                    <asp:DropDownList ID="ddlMedic" runat="server" CssClass="form-select form-select-sm" />
                </div>

                <div class="row g-2 mb-2">
                    <div class="col-7">
                        <label class="form-label small fw-semibold">Data consultatiei</label>
                        <asp:TextBox ID="txtData" runat="server" TextMode="Date" CssClass="form-control form-control-sm" />
                    </div>
                    <div class="col-5">
                        <label class="form-label small fw-semibold">Ora</label>
                        <asp:DropDownList ID="ddlOra" runat="server" CssClass="form-select form-select-sm">
                            <asp:ListItem Text="09:00" Value="09:00" />
                            <asp:ListItem Text="10:30" Value="10:30" />
                            <asp:ListItem Text="12:00" Value="12:00" />
                            <asp:ListItem Text="14:30" Value="14:30" />
                            <asp:ListItem Text="16:00" Value="16:00" />
                            <asp:ListItem Text="17:30" Value="17:30" />
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="mb-2">
                    <label class="form-label small fw-semibold">Discount abonat (%)</label>
                    <asp:DropDownList ID="ddlDiscount" runat="server" CssClass="form-select form-select-sm">
                        <asp:ListItem Text="0% (Tarif standard)" Value="0" />
                        <asp:ListItem Text="10% (Abonat Silver)" Value="10" />
                        <asp:ListItem Text="20% (Abonat Gold)" Value="20" />
                    </asp:DropDownList>
                </div>

                <div class="mb-3">
                    <label class="form-label small fw-semibold">Observatii</label>
                    <asp:TextBox ID="txtObservatii" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control form-control-sm" placeholder="Motivul consultatiei..." />
                </div>

                <asp:Button ID="btnAdaugaProgramare" runat="server" Text="Inregistreaza Programarea"
                    OnClick="btnAdaugaProgramare_Click" CssClass="btn btn-primary w-100 fw-semibold" />
            </div>

            <div class="card card-modern p-4">
                <h5 class="fw-bold text-indigo mb-2" style="color:#4f46e5;">Serializare / Deserializare</h5>
                <p class="small text-muted mb-3">Salveaza si reincarca lista de obiecte <code>List&lt;Programare&gt;</code> in fisiere XML si Binare din <code>App_Data/</code>.</p>
                <div class="d-grid gap-2">
                    <asp:Button ID="btnExportXml" runat="server" Text="1. Serializeaza XML (programari.xml)" OnClick="btnExportXml_Click" CssClass="btn btn-outline-primary btn-sm" />
                    <asp:Button ID="btnImportXml" runat="server" Text="2. Deserializeaza XML &amp; Afiseaza" OnClick="btnImportXml_Click" CssClass="btn btn-outline-secondary btn-sm" />
                    <asp:Button ID="btnExportBinar" runat="server" Text="3. Serializeaza Binar (programari.bin)" OnClick="btnExportBinar_Click" CssClass="btn btn-outline-dark btn-sm" />
                    <asp:Button ID="btnImportBinar" runat="server" Text="4. Deserializeaza Binar &amp; Afiseaza" OnClick="btnImportBinar_Click" CssClass="btn btn-outline-success btn-sm" />
                </div>
            </div>
        </div>

        <div class="col-lg-8">
            <div class="card card-modern p-4 mb-4">
                <h5 class="fw-bold mb-3">Programari Active &amp; Istoric</h5>
                <div class="table-responsive">
                    <asp:GridView ID="gvProgramari" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="Id"
                        AllowPaging="True"
                        PageSize="8"
                        CssClass="table table-hover table-sm align-middle grid-modern"
                        OnPageIndexChanging="gvProgramari_PageIndexChanging"
                        OnRowCommand="gvProgramari_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="#" />
                            <asp:BoundField DataField="DataOra" HeaderText="Data si Ora" DataFormatString="{0:dd.MM.yyyy HH:mm}" />
                            <asp:BoundField DataField="NumePacient" HeaderText="Pacient" />
                            <asp:BoundField DataField="NumeMedic" HeaderText="Medic" />
                            <asp:BoundField DataField="NumeSpecializare" HeaderText="Specializare" />
                            <asp:BoundField DataField="CostTotal" HeaderText="Cost (RON)" DataFormatString="{0:N2}" />
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <span class='badge-status-<%# Eval("Status") %>'><%# Eval("Status") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actiuni">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkFinalizeaza" runat="server" CommandName="Finalizeaza"
                                        CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-success btn-sm py-0 px-2 me-1">Finalizeaza</asp:LinkButton>
                                    <asp:LinkButton ID="lnkAnuleaza" runat="server" CommandName="Anuleaza"
                                        CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-outline-danger btn-sm py-0 px-2">Anuleaza</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <asp:Panel ID="pnlSerializareRezultat" runat="server" Visible="false" CssClass="card card-modern p-4">
                <h6 class="fw-bold text-primary mb-2"><asp:Label ID="lblSerializareTitlu" runat="server" /></h6>
                <pre class="bg-light p-3 rounded small border mb-0" style="max-height:260px; overflow:auto;"><asp:Literal ID="litSerializareContinut" runat="server" /></pre>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
