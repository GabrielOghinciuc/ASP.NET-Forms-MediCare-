<%@ Page Title="Contact & Cabinete" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="PA.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="fw-bold mb-3">Contact &amp; Cabinete Medicale</h2>
    <div class="row g-4">
        <div class="col-md-5">
            <div class="card card-modern p-4 h-100">
                <h5 class="fw-bold text-primary">Clinica MediCare Pro</h5>
                <address class="small mb-0">
                    Bd. Unirii nr. 45, Sector 3<br />
                    Bucuresti, Romania<br />
                    Telefon receptie: 021 555 0100<br />
                    Email: <a href="mailto:contact@medicare.ro">contact@medicare.ro</a>
                </address>
            </div>
        </div>
        <div class="col-md-7">
            <div class="card card-modern p-4 h-100">
                <h5 class="fw-bold">Program de functionare</h5>
                <p class="small mb-0">Luni - Vineri: 08:00 - 20:00<br />Sambata: 09:00 - 14:00</p>
            </div>
        </div>
    </div>
</asp:Content>
