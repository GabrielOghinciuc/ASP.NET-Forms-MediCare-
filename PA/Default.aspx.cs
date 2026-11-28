using System;
using System.Web.UI;
using PA.DataAccess;
using PA.Models;

namespace PA
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                IncarcaKpiDashboard();
            }
        }

        private void IncarcaKpiDashboard()
        {
            try
            {
                var efService = new EfClinicaService();
                var dashboard = efService.ObtineDashboardEf();
                lblTotalPacienti.Text = dashboard.TotalPacienti.ToString();
                lblTotalMedici.Text = dashboard.TotalMedici.ToString();
                lblTotalProgramari.Text = dashboard.TotalProgramari.ToString();
                lblVenitTotal.Text = dashboard.VenitTotalFinalizat.ToString("N2");

                var repo = new AdoNetRepository();
                rptSpecializari.DataSource = repo.ObtineSpecializari();
                rptSpecializari.DataBind();
            }
            catch (AplicatieException ex)
            {
                pnlEroare.Visible = true;
                pnlEroare.Controls.Add(new LiteralControl(ex.Message));
            }
        }
    }
}
