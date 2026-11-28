using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using PA.DataAccess;
using PA.Models;

namespace PA
{
    public partial class Raport : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                IncarcaSpecializari();
                GenereazaSiAfiseazaRaport();
            }
        }

        private void IncarcaSpecializari()
        {
            try
            {
                var repo = new AdoNetRepository();
                ddlSpecializare.DataSource = repo.ObtineSpecializari();
                ddlSpecializare.DataTextField = "Nume";
                ddlSpecializare.DataValueField = "Id";
                ddlSpecializare.DataBind();
                ddlSpecializare.Items.Insert(0, new ListItem("Toate specializarile", ""));
            }
            catch (AplicatieException ex)
            {
                pnlEroare.Visible = true;
                pnlEroare.Controls.Add(new LiteralControl(ex.Message));
            }
        }

        private DataTable ObtineDateFiltrate()
        {
            int? specId = null;
            int parsedSpec;
            if (int.TryParse(ddlSpecializare.SelectedValue, out parsedSpec))
                specId = parsedSpec;

            DateTime? start = null;
            DateTime parsedStart;
            if (DateTime.TryParse(txtDataStart.Text, out parsedStart))
                start = parsedStart.Date;

            DateTime? end = null;
            DateTime parsedEnd;
            if (DateTime.TryParse(txtDataEnd.Text, out parsedEnd))
                end = parsedEnd.Date.AddDays(1).AddSeconds(-1);

            var repo = new AdoNetRepository();
            return repo.ObtineRaportProgramariTable(specId, ddlStatus.SelectedValue, start, end);
        }

        private void GenereazaSiAfiseazaRaport()
        {
            try
            {
                DataTable dt = ObtineDateFiltrate();
                gvRaport.DataSource = dt;
                gvRaport.DataBind();

                lblDataGenerare.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                lblOperator.Text = Request.IsAuthenticated ? Context.User.Identity.Name : "Vizitator (Demo)";
                lblNumarInregistrari.Text = dt.Rows.Count.ToString();

                var randuriActive = dt.AsEnumerable()
                    .Where(r => !string.Equals(r.Field<string>("Status"), "Anulata", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                decimal totalValoare = randuriActive.Sum(r => r.Field<decimal>("CostTotal"));
                decimal tarifMediu = randuriActive.Any() ? randuriActive.Average(r => r.Field<decimal>("CostTotal")) : 0m;
                int finalizate = dt.AsEnumerable().Count(r => string.Equals(r.Field<string>("Status"), "Finalizata", StringComparison.OrdinalIgnoreCase));

                lblTotalValoare.Text = totalValoare.ToString("N2");
                lblTarifMediu.Text = tarifMediu.ToString("N2");
                lblFinalizate.Text = finalizate.ToString();
            }
            catch (AplicatieException ex)
            {
                pnlEroare.Visible = true;
                pnlEroare.Controls.Add(new LiteralControl(ex.Message));
            }
        }

        protected void btnGenereazaRaport_Click(object sender, EventArgs e)
        {
            GenereazaSiAfiseazaRaport();
        }

        protected void btnResetFiltre_Click(object sender, EventArgs e)
        {
            ddlSpecializare.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtDataStart.Text = string.Empty;
            txtDataEnd.Text = string.Empty;
            GenereazaSiAfiseazaRaport();
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = ObtineDateFiltrate();
                var sb = new StringBuilder();
                string[] headers = dt.Columns.Cast<DataColumn>().Select(c => "\"" + c.ColumnName + "\"").ToArray();
                sb.AppendLine(string.Join(",", headers));

                foreach (DataRow row in dt.Rows)
                {
                    string[] fields = row.ItemArray.Select(v => "\"" + (v == null ? "" : v.ToString().Replace("\"", "\"\"")) + "\"").ToArray();
                    sb.AppendLine(string.Join(",", fields));
                }

                Response.Clear();
                Response.ContentType = "text/csv; charset=utf-8";
                Response.AddHeader("Content-Disposition", "attachment; filename=Raport_Clinica_" + DateTime.Now.ToString("yyyyMMdd") + ".csv");
                Response.BinaryWrite(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray());
                Response.End();
            }
            catch (AplicatieException ex)
            {
                pnlEroare.Visible = true;
                pnlEroare.Controls.Add(new LiteralControl(ex.Message));
            }
        }

        protected void btnExportXmlRaport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = ObtineDateFiltrate();
                var ds = new DataSet("RaportClinica");
                ds.Tables.Add(dt);

                Response.Clear();
                Response.ContentType = "application/xml; charset=utf-8";
                Response.AddHeader("Content-Disposition", "attachment; filename=Raport_Clinica_" + DateTime.Now.ToString("yyyyMMdd") + ".xml");
                ds.WriteXml(Response.OutputStream, XmlWriteMode.WriteSchema);
                Response.End();
            }
            catch (AplicatieException ex)
            {
                pnlEroare.Visible = true;
                pnlEroare.Controls.Add(new LiteralControl(ex.Message));
            }
        }
    }
}
