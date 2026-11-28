using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PA.BusinessLogic;
using PA.DataAccess;
using PA.Models;

namespace PA
{
    public partial class Programari : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtData.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                IncarcaListeFormular();
                IncarcaProgramari();
            }
        }

        private void AfiseazaMesaj(string mesaj, bool esteEroare)
        {
            lblFeedback.Visible = true;
            lblFeedback.CssClass = esteEroare ? "alert alert-danger d-block mb-3" : "alert alert-success d-block mb-3";
            lblFeedback.Text = Server.HtmlEncode(mesaj);
        }

        private void IncarcaListeFormular()
        {
            try
            {
                var repo = new AdoNetRepository();
                var pacienti = repo.ObtinePacienti();
                ddlPacient.DataSource = pacienti;
                ddlPacient.DataTextField = "NumeComplet";
                ddlPacient.DataValueField = "Id";
                ddlPacient.DataBind();

                var medici = repo.ObtineMedici().Where(m => m.Activ).Select(m => new
                {
                    m.Id,
                    Eticheta = m.ObtineDescriere()
                }).ToList();

                ddlMedic.DataSource = medici;
                ddlMedic.DataTextField = "Eticheta";
                ddlMedic.DataValueField = "Id";
                ddlMedic.DataBind();
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        private void IncarcaProgramari()
        {
            try
            {
                var repo = new AdoNetRepository();
                gvProgramari.DataSource = repo.ObtineProgramari();
                gvProgramari.DataBind();
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void btnAdaugaProgramare_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlPacient.Items.Count == 0 || ddlMedic.Items.Count == 0)
                    throw new AplicatieException("Nu exista pacienti sau medici disponibili.", "Programari.btnAdaugaProgramare_Click");

                DateTime dataSelectata;
                if (!DateTime.TryParse(txtData.Text + " " + ddlOra.SelectedValue, out dataSelectata))
                    throw new AplicatieException("Data sau ora introdusa nu este valida.", "Programari.btnAdaugaProgramare_Click");

                int pacientId = int.Parse(ddlPacient.SelectedValue);
                int medicId = int.Parse(ddlMedic.SelectedValue);
                decimal discount = decimal.Parse(ddlDiscount.SelectedValue);

                var repo = new AdoNetRepository();
                int nouId = repo.AdaugaProgramareCuProcedura(pacientId, medicId, dataSelectata, txtObservatii.Text.Trim(), discount);

                txtObservatii.Text = string.Empty;
                AfiseazaMesaj("Programarea #" + nouId + " a fost creata prin procedura stocata sp_AdaugaProgramare.", false);
                IncarcaProgramari();
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void gvProgramari_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvProgramari.PageIndex = e.NewPageIndex;
            IncarcaProgramari();
        }

        protected void gvProgramari_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Finalizeaza" && e.CommandName != "Anuleaza") return;

            try
            {
                int programareId = Convert.ToInt32(e.CommandArgument);
                string statusNou = e.CommandName == "Finalizeaza" ? "Finalizata" : "Anulata";
                var repo = new AdoNetRepository();
                repo.ActualizeazaStatusProgramare(programareId, statusNou);

                AfiseazaMesaj("Statusul programarii #" + programareId + " a fost actualizat la '" + statusNou + "'.", false);
                IncarcaProgramari();
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        private string GetXmlPath()
        {
            return Server.MapPath("~/App_Data/programari.xml");
        }

        private string GetBinaryPath()
        {
            return Server.MapPath("~/App_Data/programari.bin");
        }

        protected void btnExportXml_Click(object sender, EventArgs e)
        {
            try
            {
                var repo = new AdoNetRepository();
                List<Programare> lista = repo.ObtineProgramari();

                var service = new SerializareService();
                string path = GetXmlPath();
                service.SerializeazaXml(lista, path);

                pnlSerializareRezultat.Visible = true;
                lblSerializareTitlu.Text = "Serializare XML reusita (" + lista.Count + " programari in App_Data/programari.xml)";
                litSerializareContinut.Text = Server.HtmlEncode(File.ReadAllText(path));
                AfiseazaMesaj("Fisierul XML a fost generat cu succes.", false);
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void btnImportXml_Click(object sender, EventArgs e)
        {
            try
            {
                var service = new SerializareService();
                List<Programare> lista = service.DeserializeazaXml<List<Programare>>(GetXmlPath());

                pnlSerializareRezultat.Visible = true;
                lblSerializareTitlu.Text = "Deserializare XML reusita (" + lista.Count + " obiecte reconstruite)";
                var linii = lista.Select(p => string.Format("#{0} | {1:dd.MM.yyyy HH:mm} | {2} -> {3} ({4}) | {5:N2} RON [{6}]",
                    p.Id, p.DataOra, p.NumePacient, p.NumeMedic, p.NumeSpecializare, p.CostTotal, p.Status));
                litSerializareContinut.Text = Server.HtmlEncode(string.Join(Environment.NewLine, linii));
                AfiseazaMesaj("Deserializarea XML s-a incheiat cu succes.", false);
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void btnExportBinar_Click(object sender, EventArgs e)
        {
            try
            {
                var repo = new AdoNetRepository();
                List<Programare> lista = repo.ObtineProgramari();

                var service = new SerializareService();
                string path = GetBinaryPath();
                service.SerializeazaBinar(lista, path);

                var fileInfo = new FileInfo(path);
                pnlSerializareRezultat.Visible = true;
                lblSerializareTitlu.Text = "Serializare Binara reusita (App_Data/programari.bin - " + fileInfo.Length + " bytes)";
                byte[] preview = File.ReadAllBytes(path).Take(128).ToArray();
                litSerializareContinut.Text = "Hex preview (primii 128 bytes):" + Environment.NewLine + BitConverter.ToString(preview);
                AfiseazaMesaj("Fisierul binar a fost generat cu succes.", false);
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }

        protected void btnImportBinar_Click(object sender, EventArgs e)
        {
            try
            {
                var service = new SerializareService();
                List<Programare> lista = service.DeserializeazaBinar<List<Programare>>(GetBinaryPath());

                pnlSerializareRezultat.Visible = true;
                lblSerializareTitlu.Text = "Deserializare Binara reusita (" + lista.Count + " obiecte reconstruite din binary stream)";
                var linii = lista.Select(p => string.Format("#{0} | {1:dd.MM.yyyy HH:mm} | {2} | {3:N2} RON | Activa: {4}",
                    p.Id, p.DataOra, p.NumePacient, p.CostTotal, p.EsteActiva()));
                litSerializareContinut.Text = Server.HtmlEncode(string.Join(Environment.NewLine, linii));
                AfiseazaMesaj("Deserializarea binara s-a incheiat cu succes.", false);
            }
            catch (AplicatieException ex)
            {
                AfiseazaMesaj(ex.Message, true);
            }
        }
    }
}
