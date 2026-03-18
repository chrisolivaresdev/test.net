using System;
using System.Web;
using System.Web.Services;
using PruebaTecnica.Logic;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["AuthToken"] != null)
        {
            Response.Redirect("Registros.aspx");
        }
    }

    [WebMethod]
    public static bool Authenticate(string user, string pwd)
    {
        SeguridaLogic logic = new SeguridaLogic();
        bool isValid = logic.ValidateCredentials(user, pwd);
        
        if (isValid)
        {
            HttpCookie cookie = new HttpCookie("AuthToken");
            cookie.Value = "1";
            cookie.Expires = DateTime.Now.AddHours(2);
            HttpContext.Current.Response.Cookies.Add(cookie);

            HttpCookie userCookie = new HttpCookie("UserName");
            userCookie.Value = user;
            userCookie.Expires = DateTime.Now.AddHours(2);
            HttpContext.Current.Response.Cookies.Add(userCookie);
        }

        return isValid;
    }
}
