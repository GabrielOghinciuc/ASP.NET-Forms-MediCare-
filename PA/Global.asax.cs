using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using PA.DataAccess;

namespace PA
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            try
            {
                DatabaseInitializer.EnsureDatabaseReady(Server.MapPath("~/App_Data"));
            }
            catch
            {
                // Erorile de baza de date vor fi afisate in pagini prin AdoNetRepository / EfClinicaService
            }
        }
    }
}
