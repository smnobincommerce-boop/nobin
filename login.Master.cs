using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationImpora2222025.account
{
    public partial class login : System.Web.UI.MasterPage
    {
        //protected void Page_LoadComplete(object sender, EventArgs e)
        //{
        //    DataClasses1DataContext Db = new DataClasses1DataContext();
        //    string url = HttpContext.Current.Request.Url.AbsoluteUri;
        //    var url_visite = Db.url_tbls.Where(c => c.url == url);
        //    if (url_visite.Count() == 0)
        //    {
        //        string code_ = code();
        //        Db.P_Insert_url_tbl(url, code_);
        //        var url_visite2 = Db.url_tbls.Where(c => c.Summary_url == code_ && c.url == url);
        //        if (url_visite.Count() == 1)
        //        {
        //            Db.P_Insert_record_visitors_tbl(url_visite2.Single().id, GetUserIp(), DateTime.Now.Date, DateTime.Now.TimeOfDay);

        //        }
        //    }
        //    else if (url_visite.Count() == 1)
        //    {
        //        Db.P_Insert_record_visitors_tbl(url_visite.Single().id, GetUserIp(), DateTime.Now.Date, DateTime.Now.TimeOfDay);

        //        var all_visitor_page = Db.record_visitors_tbls.Where(c => c.id_address_url == url_visite.Single().id);

        //        //lbl_visit.text = all_visitor_page.Count();
        //    }


        //}
        private static string code()
        {
            try
            {
                string numbers = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

                string characters = numbers;

                int length = 10;
                string otp = string.Empty;
                for (int i = 0; i < length; i++)
                {
                    string character = string.Empty;
                    do
                    {
                        int index = new Random().Next(0, characters.Length);
                        character = characters.ToCharArray()[index].ToString();
                    } while (otp.IndexOf(character) != -1);
                    otp += character;
                }


                return otp;
            }
            catch
            {
                return "0";
            }
        }
        private string GetUserIp()
        {
            var visitorsIpAddr = string.Empty;

            if (Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                visitorsIpAddr = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            }
            else if (!string.IsNullOrEmpty(Request.UserHostAddress))
            {
                visitorsIpAddr = Request.UserHostAddress;
            }

            return visitorsIpAddr;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            //string url = HttpContext.Current.Request.Url.AbsoluteUri;
            //// http://localhost:1302/TESTERS/Default6.aspx
            //if (url.StartsWith("http://www."))
            //{
            //    Response.Redirect(url.Replace("http://www.", "https://"));
            //}
            //else if (url.StartsWith("http://"))
            //{
            //    Response.Redirect(url.Replace("http://", "https://"));
            //}
            //else if (url.StartsWith("https://www."))
            //{
            //    Response.Redirect(url.Replace("https://www.", "https://"));
            //}
            //////////string path = HttpContext.Current.Request.Url.AbsolutePath;
            /////////// TESTERS / Default6.aspx
            //DataClasses1DataContext Db = new DataClasses1DataContext();

            //Db.P_Insert_url_tbl(url, code(), GetUserIp(), DateTime.Now.Date, DateTime.Now.TimeOfDay);

        }
    }
}