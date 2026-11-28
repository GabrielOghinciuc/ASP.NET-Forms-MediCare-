using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PA.DataAccess;
using PA.Models;

namespace PA
{
    public partial class Pacienti : Page
    {
        private static readonly Dictionary<string, double[]> CoordonateOrase = new Dictionary<string, double[]>
        {
            { "Bucuresti", new[] { 44.4268, 26.1025 } },
            { "Cluj-Napoca", new[] { 46.7712, 23.6236 } },
            { "Timisoara", new[] { 45.7489, 21.2087 } },
            { "Iasi", new[] { 47.1585, 27.6014 } },
            { "Brasov", new[] { 45.6427, 25.5887 } },
            { "Constanta", new[] { 44.1598, 28.6348 } }
        };

        private string SortExpressionCurent
        {
            get { return ViewState["SortExpr"] as string ?? "NumeComplet"; }
            set { ViewState["SortExpr"] = value; }
        }

        private string SortDirectionCurent
        {
            get { return ViewState["SortDir"] as string ?? "ASC"; }
            set { ViewState["SortDir"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDataNasterii.Text = DateTime.Today.AddYears(-25).ToString("yyyy-MM-dd");
                IncarcaGridPacienti();
            }
        }

        private void AfiseazaMesaj(string mesaj, bool esteEroare)
        {
            lblFeedback.Visible = true;
            lblFeedback.CssClass = esteEroare ? "alert alert-danger d-block mb-3" : "alert alert-success d-block mb-3";
            lblFeedback.Text = Server.HtmlEncode(mesaj);
        }

        private void IncarcaGridPacienti()
        {
            try
            {
                var repo = new AdoNetRepository();
                DataSet ds = repo.ObtinePacientiDataSet(txtCautare.Text);
                DataView dv = ds.Tables["Pacienti"].DefaultView;
                dv.Sort = SortExpressionCurent + " " + SortDirectionCurent;

                gvPacienti.DataSource = dv;
                gvPacienti.DataBind();
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void btnAdaugaPacient_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                DateTime dataNasterii;
                if (!DateTime.TryParse(txtDataNasterii.Text, out dataNasterii))
                    throw new AplicatieException("Data nasterii este invalida.", "Pacienti.btnAdaugaPacient_Click");

                string oras = ddlOras.SelectedValue;
                double[] coords = CoordonateOrase.ContainsKey(oras) ? CoordonateOrase[oras] : new[] { 44.4268, 26.1025 };

                var pacient = new Pacient(
                    0,
                    txtNume.Text.Trim(),
                    txtCnp.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtTelefon.Text.Trim(),
                    dataNasterii,
                    oras,
                    txtAdresa.Text.Trim(),
                    coords[0],
                    coords[1]
                );

                var repo = new AdoNetRepository();
                int nouId = repo.AdaugaPacient(pacient);

                txtNume.Text = string.Empty;
                txtCnp.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtTelefon.Text = string.Empty;
                txtAdresa.Text = string.Empty;

                AfiseazaMesaj("Pacientul a fost adaugat cu succes (ID #" + nouId + ").", false);
                IncarcaGridPacienti();
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void btnCauta_Click(object sender, EventArgs e)
        {
            gvPacienti.PageIndex = 0;
            IncarcaGridPacienti();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtCautare.Text = string.Empty;
            gvPacienti.PageIndex = 0;
            IncarcaGridPacienti();
        }

        protected void gvPacienti_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPacienti.PageIndex = e.NewPageIndex;
            IncarcaGridPacienti();
        }

        protected void gvPacienti_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (SortExpressionCurent == e.SortExpression)
                SortDirectionCurent = SortDirectionCurent == "ASC" ? "DESC" : "ASC";
            else
            {
                SortExpressionCurent = e.SortExpression;
                SortDirectionCurent = "ASC";
            }
            IncarcaGridPacienti();
        }

        protected void gvPacienti_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvPacienti.EditIndex = e.NewEditIndex;
            IncarcaGridPacienti();
        }

        protected void gvPacienti_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvPacienti.EditIndex = -1;
            IncarcaGridPacienti();
        }

        protected void gvPacienti_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvPacienti.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvPacienti.Rows[e.RowIndex];

                string nume = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
                string cnp = row.Cells[2].Text.Trim();
                string email = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();
                string telefon = ((TextBox)row.Cells[4].Controls[0]).Text.Trim();
                string oras = ((TextBox)row.Cells[5].Controls[0]).Text.Trim();
                string adresa = ((TextBox)row.Cells[6].Controls[0]).Text.Trim();

                var pacient = new Pacient(id, nume, cnp, email, telefon, DateTime.Today.AddYears(-30), oras, adresa);
                var repo = new AdoNetRepository();
                repo.ActualizeazaPacient(pacient);

                gvPacienti.EditIndex = -1;
                AfiseazaMesaj("Datele pacientului #" + id + " au fost actualizate.", false);
                IncarcaGridPacienti();
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void gvPacienti_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvPacienti.DataKeys[e.RowIndex].Value);
                var repo = new AdoNetRepository();
                repo.StergePacient(id);
                pnlDetaliuPacient.Visible = false;
                AfiseazaMesaj("Pacientul #" + id + " a fost sters.", false);
                IncarcaGridPacienti();
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void gvPacienti_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvPacienti.SelectedDataKey.Value);
                var repo = new AdoNetRepository();
                var pacient = repo.ObtinePacienti().Find(p => p.Id == id);
                if (pacient != null)
                {
                    pnlDetaliuPacient.Visible = true;
                    lblDetaliuPacient.Text = Server.HtmlEncode(
                        pacient.ObtineDescriere() + " | Adresa: " + pacient.Adresa +
                        " | Status varsta: " + (pacient.EsteMajor() ? "Major" : "Minor"));
                }
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }
    }
}
