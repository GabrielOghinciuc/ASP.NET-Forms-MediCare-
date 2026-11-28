using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using PA.DataAccess;
using PA.Models;

namespace PA
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.IsAuthenticated)
            {
                pnlMesaj.Visible = true;
                pnlMesaj.CssClass = "alert alert-info";
                pnlMesaj.Controls.Add(new LiteralControl("Sunteti deja autentificat ca: " + Context.User.Identity.Name));
            }
        }

        protected void LoginControl_Authenticate(object sender, AuthenticateEventArgs e)
        {
            try
            {
                var repo = new AdoNetRepository();
                var user = repo.AutentificaUtilizator(LoginControl.UserName, LoginControl.Password);

                if (user != null)
                {
                    e.Authenticated = true;
                    Session["UtilizatorRol"] = user.Rol;
                    Session["UtilizatorNume"] = user.NumeComplet;

                    var ticket = new FormsAuthenticationTicket(
                        1,
                        user.NumeUtilizator,
                        DateTime.Now,
                        DateTime.Now.AddMinutes(60),
                        LoginControl.RememberMeSet,
                        user.Rol
                    );

                    string encrypted = FormsAuthentication.Encrypt(ticket);
                    var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encrypted);
                    if (LoginControl.RememberMeSet)
                        cookie.Expires = ticket.Expiration;

                    Response.Cookies.Add(cookie);
                }
                else
                {
                    e.Authenticated = false;
                }
            }
            catch (AplicatieException ex)
            {
                e.Authenticated = false;
                pnlMesaj.Visible = true;
                pnlMesaj.CssClass = "alert alert-danger";
                pnlMesaj.Controls.Add(new LiteralControl(ex.Message));
            }
        }
    }
}
