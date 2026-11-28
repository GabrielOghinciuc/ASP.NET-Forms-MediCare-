<%@ Page Title="Statistici & Harta" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Statistici.aspx.cs" Inherits="PA.Statistici" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h2 class="fw-bold mb-0">Statistici Grafice (ASP.NET Chart) &amp; Harta ArcGIS</h2>
            <p class="text-muted small mb-0">
                Reprezentari grafice generate cu <code>&lt;asp:Chart&gt;</code> din procedura stocata <code>sp_StatisticiPeSpecializare</code> si interogari <code>LINQ to Objects</code>.
            </p>
        </div>
        <div class="d-flex align-items-center gap-2">
            <label class="small fw-semibold mb-0">Tip grafic:</label>
            <asp:DropDownList ID="ddlTipGrafic" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipGrafic_SelectedIndexChanged" CssClass="form-select form-select-sm" style="width:auto;">
                <asp:ListItem Text="Coloane (Column)" Value="Column" Selected="True" />
                <asp:ListItem Text="Bare (Bar)" Value="Bar" />
                <asp:ListItem Text="Placinta (Pie)" Value="Pie" />
                <asp:ListItem Text="Inel (Doughnut)" Value="Doughnut" />
                <asp:ListItem Text="Linie (Line)" Value="Line" />
            </asp:DropDownList>
        </div>
    </div>

    <asp:Panel ID="pnlEroare" runat="server" Visible="false" CssClass="alert alert-danger"></asp:Panel>

    <div class="row g-4 mb-4">
        <div class="col-lg-7">
            <div class="card card-modern p-3 h-100">
                <h5 class="fw-bold text-primary mb-2">Venituri pe Specializare (RON)</h5>
                <div class="text-center overflow-auto">
                    <asp:Chart ID="chartVenituri" runat="server" Width="560px" Height="340px" Palette="BrightPastel" BackColor="#ffffff"
                        ImageStorageMode="UseImageLocation" ImageLocation="~/Content/Charts/Venituri_#SEQ(50,3)">
                        <Titles>
                            <asp:Title Text="Venit Total pe Specializari Medicale" Font="Segoe UI, 11pt, style=Bold" />
                        </Titles>
                        <Series>
                            <asp:Series Name="Venituri" ChartType="Column" IsValueShownAsLabel="True" LabelFormat="{0:N0} RON" />
                        </Series>
                        <ChartAreas>
                            <asp:ChartArea Name="MainArea">
                                <AxisX Title="Specializare" Interval="1" />
                                <AxisY Title="Venit Total (RON)" />
                            </asp:ChartArea>
                        </ChartAreas>
                        <Legends>
                            <asp:Legend Name="Default" Docking="Bottom" />
                        </Legends>
                    </asp:Chart>
                </div>
            </div>
        </div>

        <div class="col-lg-5">
            <div class="card card-modern p-3 h-100">
                <h5 class="fw-bold text-success mb-2">Distributie Programari dupa Status</h5>
                <div class="text-center overflow-auto">
                    <asp:Chart ID="chartStatus" runat="server" Width="420px" Height="340px" Palette="SeaGreen" BackColor="#ffffff"
                        ImageStorageMode="UseImageLocation" ImageLocation="~/Content/Charts/Status_#SEQ(50,3)">
                        <Titles>
                            <asp:Title Text="Statusul Programarilor (LINQ)" Font="Segoe UI, 11pt, style=Bold" />
                        </Titles>
                        <Series>
                            <asp:Series Name="Statusuri" ChartType="Doughnut" IsValueShownAsLabel="True" />
                        </Series>
                        <ChartAreas>
                            <asp:ChartArea Name="StatusArea" />
                        </ChartAreas>
                        <Legends>
                            <asp:Legend Name="StatusLegend" Docking="Bottom" />
                        </Legends>
                    </asp:Chart>
                </div>
            </div>
        </div>
    </div>

    <div class="row g-4 mb-4">
        <div class="col-lg-5">
            <div class="card card-modern p-4 h-100">
                <h5 class="fw-bold mb-3">Analiza LINQ to Objects</h5>
                <ul class="list-group list-group-flush small mb-3">
                    <li class="list-group-item d-flex justify-content-between">
                        <span>Total pacienti analizati:</span>
                        <strong><asp:Label ID="lblLinqTotalPacienti" runat="server" /></strong>
                    </li>
                    <li class="list-group-item d-flex justify-content-between">
                        <span>Pacienti majori (&ge; 18 ani):</span>
                        <strong><asp:Label ID="lblLinqMajori" runat="server" /></strong>
                    </li>
                    <li class="list-group-item d-flex justify-content-between">
                        <span>Varsta medie pacienti:</span>
                        <strong><asp:Label ID="lblLinqVarstaMedie" runat="server" /> ani</strong>
                    </li>
                    <li class="list-group-item d-flex justify-content-between">
                        <span>Top specializare (venit):</span>
                        <strong class="text-primary"><asp:Label ID="lblLinqTopSpec" runat="server" /></strong>
                    </li>
                    <li class="list-group-item d-flex justify-content-between">
                        <span>Venit estimat activ:</span>
                        <strong class="text-success"><asp:Label ID="lblLinqVenit" runat="server" /> RON</strong>
                    </li>
                </ul>

                <h6 class="fw-bold small text-uppercase text-muted">Top programari peste tarif mediu</h6>
                <asp:GridView ID="gvTopLinq" runat="server" AutoGenerateColumns="False" CssClass="table table-sm small mb-0">
                    <Columns>
                        <asp:BoundField DataField="NumePacient" HeaderText="Pacient" />
                        <asp:BoundField DataField="NumeSpecializare" HeaderText="Specializare" />
                        <asp:BoundField DataField="CostTotal" HeaderText="Tarif" DataFormatString="{0:N0} RON" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div class="col-lg-7">
            <div class="card card-modern p-4 h-100">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h5 class="fw-bold mb-0">Harta Integrata (ArcGIS Maps SDK for JavaScript)</h5>
                    <span class="badge bg-info text-dark">Optional: ArcGIS API</span>
                </div>
                <p class="small text-muted mb-2">
                    Sediul central MediCare Pro (Bucuresti) si distributia geografica a pacientilor inregistrati in baza de date.
                </p>
                <div id="arcgisMapContainer" style="height: 360px; width: 100%; border-radius: 8px; border: 1px solid #cbd5e1; overflow: hidden;"></div>
                <div id="mapFallbackInfo" class="small text-muted mt-2"></div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hfPuncteHartaJson" runat="server" />

    <link rel="stylesheet" href="https://js.arcgis.com/4.29/esri/themes/light/main.css" />
    <script src="https://js.arcgis.com/4.29/"></script>
    <script>
        (function () {
            var raw = document.getElementById('<%= hfPuncteHartaJson.ClientID %>').value;
            var puncte = [];
            try { puncte = JSON.parse(raw || "[]"); } catch (e) { puncte = []; }

            if (typeof require === "undefined") {
                document.getElementById("mapFallbackInfo").innerText =
                    "Harta ArcGIS necesita conexiune la internet pentru incarcarea stratului de harta. Puncte incarcate: " + puncte.length;
                return;
            }

            require([
                "esri/Map",
                "esri/views/MapView",
                "esri/Graphic",
                "esri/layers/GraphicsLayer"
            ], function (Map, MapView, Graphic, GraphicsLayer) {
                var map = new Map({ basemap: "osm" });
                var view = new MapView({
                    container: "arcgisMapContainer",
                    map: map,
                    center: [25.0, 45.8],
                    zoom: 6
                });

                var layer = new GraphicsLayer();
                map.add(layer);

                // Sediul clinicii
                layer.add(new Graphic({
                    geometry: { type: "point", longitude: 26.1025, latitude: 44.4268 },
                    symbol: { type: "simple-marker", color: [220, 38, 38], size: "14px", outline: { color: [255, 255, 255], width: 2 } },
                    popupTemplate: { title: "Clinica MediCare Pro (Sediu Central)", content: "Bd. Unirii, Bucuresti" }
                }));

                // Puncte pacienti din SQL Server
                puncte.forEach(function (pt) {
                    layer.add(new Graphic({
                        geometry: { type: "point", longitude: pt.Lon, latitude: pt.Lat },
                        symbol: { type: "simple-marker", color: [37, 99, 235], size: "10px", outline: { color: [255, 255, 255], width: 1.5 } },
                        popupTemplate: { title: pt.Nume, content: "Oras: " + pt.Oras + "<br/>Adresa: " + pt.Adresa }
                    }));
                });

                document.getElementById("mapFallbackInfo").innerText =
                    "ArcGIS MapView activ: 1 sediu central + " + puncte.length + " locatii pacienti incarcate din SQL Server.";
            });
        })();
    </script>
</asp:Content>
