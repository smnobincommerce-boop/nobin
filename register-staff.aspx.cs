using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationImpora2222025
{
    public partial class register_staff : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "نوبین | فرم استخدام";
            Page.MetaDescription = "فرم استخدام کارمندان";
            if (Request.QueryString["corect"] == "1")
            {

                Label22.Visible = false;
                Label12.Visible = true;
                Label12.Text = " با موفقیت ارسال گردید.";
               

            }
            else if (Request.QueryString["corect"] == "3")
            {
                Label22.Visible = false;
                Label12.Visible = true;
                Label12.Text = " با موفقیت ارسال گردید.";
               

            }
            else if (Request.QueryString["corect"] == "2")
            {
                Label12.Visible = false;
                Label22.Visible = true;
                Label22.Text = "اطلاعات شما قبلا به ثبت رسیده است از قسمت فرم پیگیری در صفحه همکاری و استخدام پیگیری نمایید.";
                

            }
            else if (Request.QueryString["corect"] == "4")
            {
                Label12.Visible = false;
                Label22.Visible = true;
                Label22.Text = "حداکثر سایز فایل ارسالی 20 mb باید باشد.";
               

            }
            else if (Request.QueryString["corect"] == "5")
            {
                Label12.Visible = false;
                Label22.Visible = true;
                Label22.Text = "خطا در دیتابیس روی داده است.";
                

            }
            else if (Request.QueryString["corect"] == "6")
            {
                Label12.Visible = false;
                Label22.Visible = true;
                Label22.Text = "با این شماره موبایل دو کاربر وجود دارد.";
                

            }

            else
            {
                
                Label22.Visible = false;
                Label12.Visible = false;
            }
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
                    int yy2 = yy + 1400;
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
                    int yy2 = yy + 1400;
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
        private static string code()
        {
            try
            {
                //string numbers = "1234567890";

                string characters = "0987654321";

                int length = 6;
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
        protected void creataccaunt_Click(object sender, EventArgs e)
        {
            DataClasses1DataContext Db = new DataClasses1DataContext();
            bool Male = true;

            if (sex.SelectedValue == "زن")
            {
                Male = false;
            }
            bool Single = true;
            if (marry.SelectedValue == "متاهل")
            {
                Single = false;
            }


            if (FileUpload1.HasFile)
            {

                var user = Db.User_tbls.Where(c => c.Phone == mobilemanegment.Text);
                if (user.Count() == 0)
                {
                    string folder = "CV";
                    string directoryPath = Server.MapPath(string.Format("/files/request/{0}/", folder.Trim()));
                    string address_file = string.Format("/files/request/{0}/", folder.Trim());
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    string fileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~" + address_file) + fileName);
                    Db.P_Insert_Staff_tbl(Name.Text, last_name.Text, Male, Single, national_num.Text, num_shenasname.Text, date_born.Text, name_father.Text, phonecompany.Text, mobilemanegment.Text, semat.SelectedValue.ToString(), graduate_fild.Text, univercity.Text, graduate_evidence.Text, statecompany.Text, citycompany.Text, addresscompany.Text, namecompany.Text, sabeghe_kar.Text);

                    Db.P_Insert_User_tbl(Name.Text+" "+ last_name.Text,last_name.Text, null, "1234", null, mobilemanegment.Text, addresscompany.Text, null, sabeghe_kar.Text, "/img/default-user.png", Dateshamsi1403(), graduate_evidence.Text, "متقاضی کار", true, true, null, null, national_num.Text, "من متقاضی کار در زمینه " + semat.SelectedValue.ToString() + " هستم." + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: " + date_born.Text, true, null);

                    Db.P_Insert_Message_to_maneger_tbl(Name.Text + " " + last_name.Text, mobilemanegment.Text, null, " متقاضی کار در " + semat.SelectedValue.ToString(), "من متقاضی کار در زمینه " + semat.SelectedValue.ToString() + " هستم." + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: " + date_born.Text  , DateTime.Now.ToShortDateString().ToString(), false, null, null, user.Single().id, null);

                    var message1 = Db.Message_to_maneger_tbls.Where(c => c.id_user_sender == user.Single().id).OrderByDescending(c => c.id);
                    Db.P_Insert_all_message_tbl(null, message1.Take(1).Single().id, null, null, user.Single().id, null, "من متقاضی کار در زمینه " + semat.SelectedValue.ToString() + " هستم." + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: " + date_born.Text, DateTime.Now.Date, DateTime.Now.TimeOfDay, null, null, address_file + fileName, true);
                    string url = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + mobilemanegment.Text + "&text=" + "Nobin Gostar Paya\n" + Name.Text + " " + last_name.Text + "\n" + "اطلاعات استخدامی شما ثبت گردید." + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";
                    string url2 = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + "09120328839" + "&text=" + "Nobin Gostar Paya\n" + "\n یک متقاضی کار در سامانه ثبت شد." + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";

                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                    System.Net.WebResponse resp = req.GetResponse();
                    var st = resp.GetResponseStream();
                    var sr = new System.IO.StreamReader(st, Encoding.UTF8);
                    string _responseStr = sr.ReadToEnd();
                    sr.Close();
                    resp.Close();
                    HttpWebRequest req2 = (HttpWebRequest)WebRequest.Create(url2);
                    System.Net.WebResponse resp2 = req2.GetResponse();
                    var st2 = resp2.GetResponseStream();
                    var sr2 = new System.IO.StreamReader(st2, Encoding.UTF8);
                    string _responseStr2 = sr2.ReadToEnd();
                    sr2.Close();
                    resp2.Close();

                    string url_ = HttpContext.Current.Request.Url.AbsolutePath;
                    if (Request.QueryString["T"] == null)
                    {
                        Response.Redirect(url_ + "?corect=1");
                    }
                    else
                    {
                        Response.Redirect(url_ + "?T=" + Request.QueryString["T"] + "&corect" + "=1");
                    }



                }
                else
                {
                    string url_ = HttpContext.Current.Request.Url.AbsolutePath;
                    if (Request.QueryString["T"] == null)
                    {
                        Response.Redirect(url_ + "?corect=2");
                    }
                    else
                    {
                        Response.Redirect(url_ + "?T=" + Request.QueryString["T"] + "&corect" + "=2");
                    }
                }



            }
            else
            {
                var user = Db.User_tbls.Where(c => c.Phone == mobilemanegment.Text);
                if (user.Count() == 0)
                {
                    Db.P_Insert_Staff_tbl(Name.Text, last_name.Text, Male, Single, national_num.Text, num_shenasname.Text, date_born.Text, name_father.Text, phonecompany.Text, mobilemanegment.Text, semat.SelectedValue.ToString(), graduate_fild.Text, univercity.Text, graduate_evidence.Text, statecompany.Text, citycompany.Text, addresscompany.Text, namecompany.Text, sabeghe_kar.Text);

                    Db.P_Insert_User_tbl(Name.Text + " " + last_name.Text, last_name.Text, null, "1234", null, mobilemanegment.Text, addresscompany.Text, null, sabeghe_kar.Text, "/img/default-user.png", Dateshamsi1403(), graduate_evidence.Text, "متقاضی کار", true, true, null, null, national_num.Text, "من متقاضی کار در زمینه " + semat.SelectedValue.ToString() + " هستم." + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: " + date_born.Text, true, null);
                  
                    Db.P_Insert_Message_to_maneger_tbl(Name.Text + " " + last_name.Text, mobilemanegment.Text, null, " متقاضی کار در " + semat.SelectedValue.ToString(), "من متقاضی کار در زمینه " + semat.SelectedValue.ToString() + " هستم." + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: " + date_born.Text, DateTime.Now.ToShortDateString().ToString(), false, null, null, user.Single().id, null);

                    var message1 = Db.Message_to_maneger_tbls.Where(c => c.id_user_sender == user.Single().id).OrderByDescending(c => c.id);
                    Db.P_Insert_all_message_tbl(null, message1.Take(1).Single().id, null, null, user.Single().id, null, "من متقاضی کار در زمینه " + semat.SelectedValue.ToString() + " هستم." + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: " + date_born.Text, DateTime.Now.Date, DateTime.Now.TimeOfDay, null, null, null, true);
                    string url = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + mobilemanegment.Text + "&text=" + "Nobin Gostar Paya\n" + Name.Text + " " + last_name.Text + "\n" + "اطلاعات استخدامی شما ثبت گردید." + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";
                    string url2 = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + "09120328839" + "&text=" + "Nobin Gostar Paya\n" + "\n یک متقاضی کار در سامانه ثبت شد." + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";

                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                    System.Net.WebResponse resp = req.GetResponse();
                    var st = resp.GetResponseStream();
                    var sr = new System.IO.StreamReader(st, Encoding.UTF8);
                    string _responseStr = sr.ReadToEnd();
                    sr.Close();
                    resp.Close();
                    HttpWebRequest req2 = (HttpWebRequest)WebRequest.Create(url2);
                    System.Net.WebResponse resp2 = req2.GetResponse();
                    var st2 = resp2.GetResponseStream();
                    var sr2 = new System.IO.StreamReader(st2, Encoding.UTF8);
                    string _responseStr2 = sr2.ReadToEnd();
                    sr2.Close();
                    resp2.Close();

                    string url_ = HttpContext.Current.Request.Url.AbsolutePath;
                    if (Request.QueryString["T"] == null)
                    {
                        Response.Redirect(url_ + "?corect=1");
                    }
                    else
                    {
                        Response.Redirect(url_ + "?T=" + Request.QueryString["T"] + "&corect" + "=1");
                    }
                }
                else
                {
                    string url_ = HttpContext.Current.Request.Url.AbsolutePath;
                    if (Request.QueryString["T"] == null)
                    {
                        Response.Redirect(url_ + "?corect=2");
                    }
                    else
                    {
                        Response.Redirect(url_ + "?T=" + Request.QueryString["T"] + "&corect" + "=2");
                    }
                }

            }

        }
       
    }
}