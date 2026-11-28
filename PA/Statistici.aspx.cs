using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Newtonsoft.Json;
using PA.BusinessLogic;
using PA.DataAccess;
using PA.Models;

namespace PA
{
    public partial class Statistici : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                IncarcaStatistici();
            }
        }

        protected void ddlTipGrafic_SelectedIndexChanged(object sender, EventArgs e)
        {
            IncarcaStatistici();
        }

        private void IncarcaStatistici()
        {
            try
            {
                var repo = new AdoNetRepository();

                // 1. Date pentru Chart 1 (din Stored Procedure sp_StatisticiPeSpecializare)
                DataTable dtSpec = repo.ObtineStatisticiSpecializareTable();
                SeriesChartType tipSelectat;
                if (!Enum.TryParse(ddlTipGrafic.SelectedValue, out tipSelectat))
                    tipSelectat = SeriesChartType.Column;

                chartVenituri.Series["Venituri"].ChartType = tipSelectat;
                chartVenituri.Series["Venituri"].Points.Clear();
                foreach (DataRow row in dtSpec.Rows)
                {
                    string spec = row["Specializare"].ToString();
                    decimal venit = Convert.ToDecimal(row["VenitTotal"]);
                    chartVenituri.Series["Venituri"].Points.AddXY(spec, venit);
                }

                // 2. Date pentru Chart 2 si sectiunea LINQ to Objects
                var pacienti = repo.ObtinePacienti();
                var medici = repo.ObtineMedici();
                var programari = repo.ObtineProgramari();

                var statusGroups = programari
                    .GroupBy(p => p.Status)
                    .Select(g => new { Status = g.Key, Numar = g.Count() })
                    .ToList();

                chartStatus.Series["Statusuri"].Points.Clear();
                foreach (var sg in statusGroups)
                {
                    var ptIndex = chartStatus.Series["Statusuri"].Points.AddXY(sg.Status, sg.Numar);
                    chartStatus.Series["Statusuri"].Points[ptIndex].Label = sg.Status + " (" + sg.Numar + ")";
                }

                var analizaService = new AnalizaLinqService();
                var analiza = analizaService.GenereazaAnaliza(pacienti, medici, programari);

                lblLinqTotalPacienti.Text = analiza.TotalPacienti.ToString();
                lblLinqMajori.Text = analiza.PacientiMajori.ToString();
                lblLinqVarstaMedie.Text = analiza.VarstaMediePacienti.ToString("N1");
                lblLinqTopSpec.Text = analiza.TopSpecializare;
                lblLinqVenit.Text = analiza.VenitEstimatTotal.ToString("N2");

                gvTopLinq.DataSource = analiza.ProgramariValoroase;
                gvTopLinq.DataBind();

                // 3. Puncte pentru harta ArcGIS
                var puncte = pacienti.Select(p => new
                {
                    Nume = p.NumeComplet,
                    Oras = p.Oras,
                    Adresa = p.Adresa,
                    Lat = p.Latitudine,
                    Lon = p.Longitudine
                }).ToList();

                hfPuncteHartaJson.Value = JsonConvert.SerializeObject(puncte);
            }
            catch (AplicatieException ex)
            {
                pnlEroare.Visible = true;
                pnlEroare.Controls.Add(new LiteralControl(ex.Message));
            }
        }
    }
}
