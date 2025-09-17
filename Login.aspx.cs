using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationImpora2222025.account
{
    public partial class Login : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            Page.MetaDescription = "ورود به سامانه نوبین";
            Page.Title = "سامانه نوبین ";
            //string url = HttpContext.Current.Request.Url.AbsoluteUri;
            ////http://localhost:1302/TESTERS/Default6.aspx
            //string path = HttpContext.Current.Request.Url.AbsolutePath;
            //// /TESTERS/Default6.aspx
            ////account/Login.aspx 
            //if (HttpContext.Current.Request.Url.AbsolutePath.ToString() != "/account/Login") 
            //{
            //    Response.Redirect("~/account/Login");
            //}
        }
        protected void Page_LoadComplete(object sender, EventArgs e)
        {
            string number_pic_captcha = dahgan() + yekan();
            string consept_pic_captcha = Number_pic(number_pic_captcha);
            txt_captcha.Text = consept_pic_captcha;
            Image1_captcha.ImageUrl = "/captcha/" + Convert.ToInt32(number_pic_captcha) + ".jpg";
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
        private static string Dateshamsi1403()
        {
            try
            {
                string date = string.Empty;
                DateTime nowshamsi = DateTime.Parse("1/1/1403 00:00:00 AM");
                //DateTime now = DateTime.Parse("12/28/2022 00:00:00 AM");
                DateTime now = DateTime.Now;
                DateTime miladi = DateTime.Parse("3/20/2024 00:00:00 AM");
                TimeSpan delta = now - miladi;
                int yy = (int)(delta.TotalDays / 365);
                if (yy < 4)
                {
                    double yyyy = delta.TotalDays - (yy * 365);
                    int yy2 = yy + 1403;
                    if (yyyy <= 365)
                    {
                        if (yyyy <= 186)
                        {
                            double d2 = yyyy / 31;
                            double mm = (int)(d2) + 1;
                            double dd = yyyy - ((mm - 1) * 31);
                            double ddd = (int)(dd) + 1;
                            date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
                            return date;
                        }
                        else if (186 < yyyy || yyyy <= 336)
                        {
                            double d2 = (yyyy - 186) / 30;
                            double mm = (int)d2 + 7;
                            double dd = (yyyy - 186) - ((mm - 7) * 30);
                            double ddd = (int)(dd) + 1;
                            date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
                            return date;
                        }
                        else if (336 < yyyy || yyyy <= 365)
                        {
                            double dd = yyyy - 336;
                            double ddd = (int)(dd) + 1;
                            double mm = 12;
                            date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
                            return date;
                        }
                    }

                }
                else
                {
                    double yyyy = delta.TotalDays - ((yy - 1) * 365) - 366;
                    int yy2 = yy + 1403;
                    if (yyyy <= 365)
                    {
                        if (yyyy <= 186)
                        {
                            double d2 = yyyy / 31;
                            double mm = (int)(d2) + 1;
                            double dd = yyyy - ((mm - 1) * 31);
                            double ddd = (int)(dd) + 1;
                            date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
                            return date;
                        }
                        else if (186 < yyyy || yyyy <= 336)
                        {
                            double d2 = (yyyy - 186) / 30;
                            double mm = (int)d2 + 7;
                            double dd = (yyyy - 186) - ((mm - 7) * 30);
                            double ddd = (int)(dd) + 1;
                            date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
                            return date;
                        }
                        else if (336 < yyyy || yyyy <= 365)
                        {
                            double dd = yyyy - 336;
                            double ddd = (int)(dd) + 1;
                            double mm = 12;
                            date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
                            return date;
                        }
                    }

                }


                return date;
            }
            catch
            {
                return "0";
            }
        }
        private static string dahgan()
        {
            try
            {
                string numbers = "123456789";

                string characters = numbers;

                int length = 1;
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
        private static string yekan()
        {
            try
            {
                string numbers = "1234567890";

                string characters = numbers;

                int length = 1;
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
        private static string Number_pic(string a)
        {
            string consept = string.Empty;
            int number = Convert.ToInt32(a) - 10;
            DataTable MyDataTable = new DataTable();
            MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "number_pic" });
            MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "consept_pic" });

            MyDataTable.Rows.Add("10", "97");
            MyDataTable.Rows.Add("11", "104");
            MyDataTable.Rows.Add("12", "77");
            MyDataTable.Rows.Add("13", "72");
            MyDataTable.Rows.Add("14", "43");
            MyDataTable.Rows.Add("15", "51");
            MyDataTable.Rows.Add("16", "40");
            MyDataTable.Rows.Add("17", "56");
            MyDataTable.Rows.Add("18", "58");
            MyDataTable.Rows.Add("19", "20");
            MyDataTable.Rows.Add("20", "69");
            MyDataTable.Rows.Add("21", "43");
            MyDataTable.Rows.Add("22", "82");
            MyDataTable.Rows.Add("23", "13");
            MyDataTable.Rows.Add("24", "74");
            MyDataTable.Rows.Add("25", "71");
            MyDataTable.Rows.Add("26", "18");
            MyDataTable.Rows.Add("27", "51");
            MyDataTable.Rows.Add("28", "80");
            MyDataTable.Rows.Add("29", "95");
            MyDataTable.Rows.Add("30", "46");
            MyDataTable.Rows.Add("31", "13");
            MyDataTable.Rows.Add("32", "91");
            MyDataTable.Rows.Add("33", "104");
            MyDataTable.Rows.Add("34", "18");
            MyDataTable.Rows.Add("35", "38");
            MyDataTable.Rows.Add("36", "54");
            MyDataTable.Rows.Add("37", "94");
            MyDataTable.Rows.Add("38", "74");
            MyDataTable.Rows.Add("39", "46");
            MyDataTable.Rows.Add("40", "13");
            MyDataTable.Rows.Add("41", "24");
            MyDataTable.Rows.Add("42", "45");
            MyDataTable.Rows.Add("43", "68");
            MyDataTable.Rows.Add("44", "30");
            MyDataTable.Rows.Add("45", "31");
            MyDataTable.Rows.Add("46", "70");
            MyDataTable.Rows.Add("47", "72");
            MyDataTable.Rows.Add("48", "74");
            MyDataTable.Rows.Add("49", "14");
            MyDataTable.Rows.Add("50", "20");
            MyDataTable.Rows.Add("51", "21");
            MyDataTable.Rows.Add("52", "23");
            MyDataTable.Rows.Add("53", "24");
            MyDataTable.Rows.Add("54", "25");
            MyDataTable.Rows.Add("55", "33");
            MyDataTable.Rows.Add("56", "41");
            MyDataTable.Rows.Add("57", "50");
            MyDataTable.Rows.Add("58", "59");
            MyDataTable.Rows.Add("59", "62");
            MyDataTable.Rows.Add("60", "66");
            MyDataTable.Rows.Add("61", "68");
            MyDataTable.Rows.Add("62", "68");
            MyDataTable.Rows.Add("63", "69");
            MyDataTable.Rows.Add("64", "75");
            MyDataTable.Rows.Add("65", "75");
            MyDataTable.Rows.Add("66", "79");
            MyDataTable.Rows.Add("67", "84");
            MyDataTable.Rows.Add("68", "99");
            MyDataTable.Rows.Add("69", "94");
            MyDataTable.Rows.Add("70", "59");
            MyDataTable.Rows.Add("71", "33");
            MyDataTable.Rows.Add("72", "84");
            MyDataTable.Rows.Add("73", "98");
            MyDataTable.Rows.Add("74", "49");
            MyDataTable.Rows.Add("75", "103");
            MyDataTable.Rows.Add("76", "26");
            MyDataTable.Rows.Add("77", "69");
            MyDataTable.Rows.Add("78", "102");
            MyDataTable.Rows.Add("79", "27");
            MyDataTable.Rows.Add("80", "72");
            MyDataTable.Rows.Add("81", "48");
            MyDataTable.Rows.Add("82", "45");
            MyDataTable.Rows.Add("83", "87");
            MyDataTable.Rows.Add("84", "49");
            MyDataTable.Rows.Add("85", "73");
            MyDataTable.Rows.Add("86", "80");
            MyDataTable.Rows.Add("87", "36");
            MyDataTable.Rows.Add("88", "21");
            MyDataTable.Rows.Add("89", "46");
            MyDataTable.Rows.Add("90", "28");
            MyDataTable.Rows.Add("91", "35");
            MyDataTable.Rows.Add("92", "92");
            MyDataTable.Rows.Add("93", "69");
            MyDataTable.Rows.Add("94", "81");
            MyDataTable.Rows.Add("95", "82");
            MyDataTable.Rows.Add("96", "41");
            MyDataTable.Rows.Add("97", "84");
            MyDataTable.Rows.Add("98", "69");
            MyDataTable.Rows.Add("99", "61");

            consept = MyDataTable.Rows[number].ItemArray[1].ToString();

            return consept;
        }
        protected void LoginButton_Click(object sender, EventArgs e)
        {

            String q1 = TextBox_captcha.Text.ToString();
            String q2 = txt_captcha.Text;
            if (Equals(q1, q2))
            {
                DataClasses1DataContext Db = new DataClasses1DataContext();
                var phone = UserName.Text.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2").Replace("۳", "3").Replace("۴", "4").Replace("۵", "5").Replace("۶", "6").Replace("۷", "7").Replace("۸", "8").Replace("۹", "9");
                var login = Db.User_tbls.Where(c => c.Phone == phone && c.Password == Password.Text && c.Access == true && c.Comfirm == true);
                if (login.Count() == 1)
                {
                    Session.RemoveAll();
                    Session["mobile"] = phone;
                    Session["name"] = login.Single().Name;
                    Session["role"] = login.Single().Role;
                    if (login.Single().Role != null || login.Single().Role != "")
                    {
                        if (login.Single().Role == "کاربر معمولی")
                        {
                            Db.P_Insert_Record_user_visit(login.Single().id, null, Dateshamsi1403(), DateTime.Now.TimeOfDay.ToString(), GetUserIp());
                            Db.P_Insert_activity_tbl(login.Single().id, DateTime.Now.Date, DateTime.Now.TimeOfDay, login.Single().Name + " به سامانه وارد شد.");

                            Response.Redirect("~/panel/users/profile.aspx");
                        }
                        else if (login.Single().Role == "مدیر کل" || login.Single().Role == "مدیر فنی" || login.Single().Role == "مدیر" || login.Single().Role == "کارشناس" || login.Single().Role == "کارشناس تولید محتوا")
                        {
                            Db.P_Insert_Record_user_visit(login.Single().id, null, Dateshamsi1403(), DateTime.Now.TimeOfDay.ToString(), GetUserIp());
                            Db.P_Insert_activity_tbl(login.Single().id, DateTime.Now.Date, DateTime.Now.TimeOfDay, login.Single().Name + " به سامانه وارد شد.");

                            Response.Redirect("~/panel/maneger/profile.aspx");
                        }
                        //else if (login.Single().Role == "متخصص")
                        //{
                        //    Db.P_Insert_Record_user_visit(login.Single().id, null, Dateshamsi1403(), DateTime.Now.TimeOfDay.ToString(), GetUserIp());
                        //    Db.P_Insert_activity_tbl(login.Single().id, DateTime.Now.Date, DateTime.Now.TimeOfDay, login.Single().Name + " به سامانه وارد شد.");

                        //    Response.Redirect("~/panel/engineer/profile.aspx");
                        //}
                        else
                        {
                            Label2.Text = "شماره موبایل یا کلمه عبور صحیح وارد نشده است";
                            Label2.Visible = true;
                            Password.Text = "";
                            UserName.Text = "";
                            //Db.P_Insert_Record_user_visit(login.Single().id, null, Dateshamsi1403(), DateTime.Now.TimeOfDay.ToString(), GetUserIp());
                            //Db.P_Insert_activity_tbl(login.Single().id, DateTime.Now.Date, DateTime.Now.TimeOfDay, login.Single().Name + " به سامانه وارد شد.");
                            //Response.Redirect("~/panel/maneger/create_xml.aspx");
                        }


                    }
                    //else if (login.Single().Role == "کارشناس تولید محتوا")
                    //{
                    //    Db.P_Insert_Record_user_visit(login.Single().id, null, Dateshamsi1403(), DateTime.Now.TimeOfDay.ToString(), GetUserIp());
                    //    Db.P_Insert_activity_tbl(login.Single().id, DateTime.Now.Date, DateTime.Now.TimeOfDay, login.Single().Name + " به سامانه وارد شد.");

                    //    Response.Redirect("~/panel/maneger/profile.aspx");
                    //}
                    //else if (login.Single().Role == "مدیر")
                    //{
                    //    Db.P_Insert_Record_user_visit(login.Single().id, null, Dateshamsi1403(), DateTime.Now.TimeOfDay.ToString(), GetUserIp());
                    //    Db.P_Insert_activity_tbl(login.Single().id, DateTime.Now.Date, DateTime.Now.TimeOfDay, login.Single().Name + " به سامانه وارد شد.");

                    //    Response.Redirect("~/panel/maneger/profile.aspx");
                    //}

                    else
                    {
                        Label2.Text = "شماره موبایل یا کلمه عبور صحیح وارد نشده است";
                        Label2.Visible = true;
                        Password.Text = "";
                        UserName.Text = "";
                    }

                }
                else
                {

                    Label2.Text = "شماره موبایل یا کلمه عبور صحیح وارد نشده است";
                    Label2.Visible = true;
                    Password.Text = "";
                    UserName.Text = "";
                    //Response.Redirect("~/account/login.aspx");
                }
            }
            else
            {
                String number_pic_captcha = dahgan() + yekan();
                String consept_pic_captcha = Number_pic(number_pic_captcha);
                txt_captcha.Text = consept_pic_captcha;
                Image1_captcha.ImageUrl = "/captcha/" + Convert.ToInt32(number_pic_captcha) + ".jpg";
                Label_captcha.Text = "حاصل عبارت را به طور صحیح وارد نمایید.";
                Label_captcha.Visible = true;

            }
        }

        protected void ImageButton1_refresh_Click(object sender, ImageClickEventArgs e)
        {
            string number_pic_captcha = dahgan() + yekan();
            string consept_pic_captcha = Number_pic(number_pic_captcha);
            txt_captcha.Text = consept_pic_captcha;
            Image1_captcha.ImageUrl = "/captcha/" + Convert.ToInt32(number_pic_captcha) + ".jpg";
        }
    }
}