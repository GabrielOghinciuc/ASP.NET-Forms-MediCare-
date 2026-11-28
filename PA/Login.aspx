<%@ Page Title="Autentificare" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PA.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center mt-4">
        <div class="col-md-6 col-lg-5">
            <div class="card card-modern p-4">
                <h3 class="fw-bold mb-2 text-primary">Autentificare Utilizator</h3>
                <p class="text-muted small mb-4">
                    Control nativ ASP.NET <code>&lt;asp:Login&gt;</code> conectat la tabela <code>Utilizatori</code> prin procedura stocata
                    <code>sp_AutentificareUtilizator</code>.
                </p>

                <asp:Panel ID="pnlMesaj" runat="server" Visible="false" CssClass="alert alert-danger"></asp:Panel>

                <asp:Login ID="LoginControl" runat="server"
                    CssClass="w-100"
                    OnAuthenticate="LoginControl_Authenticate"
                    TitleText=""
                    UserNameLabelText="Nume utilizator:"
                    PasswordLabelText="Parola:"
                    RememberMeText="Tine-ma minte"
                    LoginButtonText="Intra in cont"
                    FailureText="Nume de utilizator sau parola incorecta."
                    DisplayRememberMe="true"
                    DestinationPageUrl="~/Default.aspx">
                    <TextBoxStyle CssClass="form-control mb-2" />
                    <LoginButtonStyle CssClass="btn btn-primary w-100 mt-2 fw-semibold" />
                    <LabelStyle CssClass="form-label fw-semibold" />
                    <FailureTextStyle CssClass="text-danger small d-block mt-2" />
                </asp:Login>

                <hr class="my-4" />
                <div class="bg-light p-3 rounded small">
                    <div class="fw-bold mb-1">Credentiale de test disponibile:</div>
                    <div>- <code>admin</code> / <code>admin123</code> (Administrator)</div>
                    <div>- <code>doctor</code> / <code>doctor123</code> (Medic)</div>
                    <div>- <code>receptie</code> / <code>receptie123</code> (Receptie)</div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
