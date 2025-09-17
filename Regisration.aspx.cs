using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplicationImpora2222025.Helper;

namespace WebApplicationImpora2222025.account
{
    public partial class Regisration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Lbl_introducer.Text = "";
            if (Request.QueryString["I"] != null)
            {
                Lbl_introducer.Text = Request.QueryString["I"].ToString();
            }
            Page.MetaDescription = "ثبت نام در سامانه نوبین ";
            Page.Title = "ثبت نام";
            Panel1.Visible = true;
            Panel2.Visible = false;
            Panel3.Visible = false;
        }
        private static string Code()
        {
            try
            {
                //string numbers = "1234567890";

                string characters = "0987654321";

                int length = 4;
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
        //private static string Dateshamsi()
        //{
        //    try
        //    {
        //        string date = string.Empty;
        //        DateTime nowshamsi = DateTime.Parse("1/1/1396 00:00:00 AM");
        //        //DateTime now = DateTime.Parse("12/28/2022 00:00:00 AM");
        //        DateTime now = DateTime.Now;
        //        DateTime miladi = DateTime.Parse("3/21/2017 00:00:00 AM");
        //        TimeSpan delta = now - miladi;
        //        int yy = (int)(delta.TotalDays / 365);
        //        if (yy < 4)
        //        {
        //            double yyyy = delta.TotalDays - (yy * 365);
        //            int yy2 = yy + 1396;
        //            if (yyyy <= 365)
        //            {
        //                if (yyyy <= 186)
        //                {
        //                    double d2 = yyyy / 31;
        //                    double mm = (int)(d2) + 1;
        //                    double dd = yyyy - ((mm - 1) * 31);
        //                    double ddd = (int)(dd) + 1;
        //                    date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
        //                    return date;
        //                }
        //                else if (186 < yyyy || yyyy <= 336)
        //                {
        //                    double d2 = (yyyy - 186) / 30;
        //                    double mm = (int)d2 + 7;
        //                    double dd = (yyyy - 186) - ((mm - 7) * 30);
        //                    double ddd = (int)(dd) + 1;
        //                    date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
        //                    return date;
        //                }
        //                else if (336 < yyyy || yyyy <= 365)
        //                {
        //                    double dd = yyyy - 336;
        //                    double ddd = (int)(dd) + 1;
        //                    double mm = 12;
        //                    date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
        //                    return date;
        //                }
        //            }

        //        }
        //        else
        //        {
        //            double yyyy = delta.TotalDays - ((yy - 1) * 365) - 366;
        //            int yy2 = yy + 1396;
        //            if (yyyy <= 365)
        //            {
        //                if (yyyy <= 186)
        //                {
        //                    double d2 = yyyy / 31;
        //                    double mm = (int)(d2) + 1;
        //                    double dd = yyyy - ((mm - 1) * 31);
        //                    double ddd = (int)(dd) + 1;
        //                    date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
        //                    return date;
        //                }
        //                else if (186 < yyyy || yyyy <= 336)
        //                {
        //                    double d2 = (yyyy - 186) / 30;
        //                    double mm = (int)d2 + 7;
        //                    double dd = (yyyy - 186) - ((mm - 7) * 30);
        //                    double ddd = (int)(dd) + 1;
        //                    date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
        //                    return date;
        //                }
        //                else if (336 < yyyy || yyyy <= 365)
        //                {
        //                    double dd = yyyy - 336;
        //                    double ddd = (int)(dd) + 1;
        //                    double mm = 12;
        //                    date = yy2.ToString() + "/" + mm.ToString() + "/" + ddd.ToString();
        //                    return date;
        //                }
        //            }

        //        }


        //        return date;
        //    }
        //    catch
        //    {
        //        return "0";
        //    }
        //}
        //private static string Dahgan()
        //{
        //    try
        //    {
        //        string numbers = "1234";

        //        string characters = numbers;

        //        int length = 1;
        //        string otp = string.Empty;
        //        for (int i = 0; i < length; i++)
        //        {
        //            string character = string.Empty;
        //            do
        //            {
        //                int index = new Random().Next(0, characters.Length);
        //                character = characters.ToCharArray()[index].ToString();
        //            } while (otp.IndexOf(character) != -1);
        //            otp += character;
        //        }


        //        return otp;
        //    }
        //    catch
        //    {
        //        return "0";
        //    }
        //}
        //private static string Yekan()
        //{
        //    try
        //    {
        //        string numbers = "1234567890";

        //        string characters = numbers;

        //        int length = 1;
        //        string otp = string.Empty;
        //        for (int i = 0; i < length; i++)
        //        {
        //            string character = string.Empty;
        //            do
        //            {
        //                int index = new Random().Next(0, characters.Length);
        //                character = characters.ToCharArray()[index].ToString();
        //            } while (otp.IndexOf(character) != -1);
        //            otp += character;
        //        }


        //        return otp;
        //    }
        //    catch
        //    {
        //        return "0";
        //    }
        //}
        //private static string Number_pic(string a)
        //{
        //    string consept = string.Empty;
        //    int number = Convert.ToInt32(a) - 1;
        //    DataTable MyDataTable = new DataTable();
        //    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "number_pic" });
        //    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "consept_pic" });
        //    MyDataTable.Rows.Add("1", "95inb");
        //    MyDataTable.Rows.Add("2", "ndtf9");
        //    MyDataTable.Rows.Add("3", "lhpkh");
        //    MyDataTable.Rows.Add("4", "748em");
        //    MyDataTable.Rows.Add("5", "fs9md");
        //    MyDataTable.Rows.Add("6", "cn94n");
        //    MyDataTable.Rows.Add("7", "ka9n7");
        //    MyDataTable.Rows.Add("8", "qldvp");
        //    MyDataTable.Rows.Add("9", "7enwj");
        //    MyDataTable.Rows.Add("10", "taz3p");
        //    MyDataTable.Rows.Add("11", "cijjx");
        //    MyDataTable.Rows.Add("12", "ak8lw");
        //    MyDataTable.Rows.Add("13", "8hvjr");
        //    MyDataTable.Rows.Add("14", "r3bm8");
        //    MyDataTable.Rows.Add("15", "ak98h");
        //    MyDataTable.Rows.Add("16", "s3izw");
        //    MyDataTable.Rows.Add("17", "qa8uf");
        //    MyDataTable.Rows.Add("18", "8l3qs");
        //    MyDataTable.Rows.Add("19", "qqnkp");
        //    MyDataTable.Rows.Add("20", "7pfq7");
        //    MyDataTable.Rows.Add("21", "7uvw2");
        //    MyDataTable.Rows.Add("22", "xp8x2");
        //    MyDataTable.Rows.Add("23", "kbfdk");
        //    MyDataTable.Rows.Add("24", "9451b");
        //    MyDataTable.Rows.Add("25", "eduzt");
        //    MyDataTable.Rows.Add("26", "bdpkr");
        //    MyDataTable.Rows.Add("27", "nk7d4");
        //    MyDataTable.Rows.Add("28", "m2vkl");
        //    MyDataTable.Rows.Add("29", "p3qzb");
        //    MyDataTable.Rows.Add("30", "jbc5z");
        //    MyDataTable.Rows.Add("31", "lg8qu");
        //    MyDataTable.Rows.Add("32", "468l3");
        //    MyDataTable.Rows.Add("33", "jnjd5");
        //    MyDataTable.Rows.Add("34", "9lup6");
        //    MyDataTable.Rows.Add("35", "xt17y");
        //    MyDataTable.Rows.Add("36", "iu1it");
        //    MyDataTable.Rows.Add("37", "unptd");
        //    MyDataTable.Rows.Add("38", "6g275");
        //    MyDataTable.Rows.Add("39", "5xxmp");
        //    MyDataTable.Rows.Add("40", "7f2m5");
        //    MyDataTable.Rows.Add("41", "95inb");
        //    MyDataTable.Rows.Add("42", "ndtf9");
        //    MyDataTable.Rows.Add("43", "lhpkh");
        //    MyDataTable.Rows.Add("44", "748em");
        //    MyDataTable.Rows.Add("45", "fs9md");
        //    MyDataTable.Rows.Add("46", "cn94n");
        //    MyDataTable.Rows.Add("47", "ka9n7");
        //    MyDataTable.Rows.Add("48", "qldvp");
        //    MyDataTable.Rows.Add("49", "7enwj");

        //    consept = MyDataTable.Rows[number].ItemArray[1].ToString();

        //    return consept;
        //}
        //protected void ImageButton1_refresh_Click(object sender, ImageClickEventArgs e)
        //{
        //    string number_pic_captcha = Dahgan() + Yekan();
        //    string consept_pic_captcha = Number_pic(number_pic_captcha);
        //    txt_captcha.Text = consept_pic_captcha;
        //    Image1_captcha.ImageUrl = "/captcha/" + Convert.ToInt32(number_pic_captcha) + ".jpg";

        //}
        
        //protected void Button1_Click(object sender, EventArgs e)
        //{
        //    String q1 = TextBox_captcha.Text.ToString();
        //    String q2 = txt_captcha.Text;
        //    if (Equals(q1, q2))
        //    {
        //        DataClasses1DataContext Db = new DataClasses1DataContext();
        //        var phone = mobile_number1.Text.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2").Replace("۳", "3").Replace("۴", "4").Replace("۵", "5").Replace("۶", "6").Replace("۷", "7").Replace("۸", "8").Replace("۹", "9");
        //        var user_exist = Db.User_tbls.Where(c => c.Phone == phone);
        //        if (user_exist.Count() == 0)
        //        {
        //            Db.P_Insert_User_tbl(name.Text, null, Dateshamsi1403(), null, null, mobile_number1.Text, null, null, null, null, Dateshamsi1403(), null, null, false, false, null, null);
        //            register_panel.Visible = false;
        //            success_message.Visible = true;
        //            success_Label.Text = "با موفقیت ثبت گردید";
        //        }
        //        else
        //        {
        //            warning_message.Visible = true;
        //            warning_Label.Text = "این شماره قبلا ثبت شده است";
        //        }
        //    }
        //    else
        //    {
        //        String number_pic_captcha = Dahgan() + Yekan();
        //        String consept_pic_captcha = Number_pic(number_pic_captcha);
        //        txt_captcha.Text = consept_pic_captcha;
        //        Image1_captcha.ImageUrl = "/captcha/" + Convert.ToInt32(number_pic_captcha) + ".jpg";
        //        Label_captcha.Text = "عبارت را به طور صحیح وارد نمایید.";
        //        Label_captcha.Visible = true;
        //    }
        //}

        protected void Button2_Click(object sender, EventArgs e)
        {
            var phone = mobile_number1.Text.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2").Replace("۳", "3").Replace("۴", "4").Replace("۵", "5").Replace("۶", "6").Replace("۷", "7").Replace("۸", "8").Replace("۹", "9");
            if (mobile_number1.Text.Length == 11 && phone.StartsWith("09"))
            {
                DataClasses1DataContext Db = new DataClasses1DataContext();
                
                var user_exist = Db.User_tbls.Where(c => c.Phone == phone && c.Comfirm==true);
                if (user_exist.Count() == 0)
                {
                    lbl_code.Text = Code();
                    string Message = "Nobin Gostar Paya\n" + "کد تایید:" + lbl_code.Text;
                     SmsSender.SendSms(mobile_number1.Text, Message);
                    //string url = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + mobile_number1.Text + "&text=" +"Nobin Gostar Paya\n"+"کد تایید:" + lbl_code.Text + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";
                    //HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                    //System.Net.WebResponse resp = req.GetResponse();

                    //var st = resp.GetResponseStream();
                    //var sr = new System.IO.StreamReader(st, Encoding.UTF8);
                    //string _responseStr = sr.ReadToEnd();

                    ////lblResult.Text = "Your Result Is : " + _responseStr;
                    //sr.Close();
                    //resp.Close();
                    success_message.Visible = true;
                    success_Label.Text = "با موفقیت ارسال گردید.";
                    Panel1.Visible = false;
                    Panel2.Visible = true;
                    Panel3.Visible = false;


                }
                else
                {
                    warning_message.Visible = true;
                    warning_Label.Text = "این شماره همراه قبلا ثبت گردیده است لطفا از گزینه فراموشی رمز استفاده نمایید.";
                   
                }

            }
            else
            {
                warning_message.Visible = true;
                warning_Label.Text = "لطفا شماره همراه خود را به طور صحیح و با زبان نوشتاری انگلیسی وارد نمایید.";
                
            }

               
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if(lbl_code.Text== txt_code.Text)
            {
                Panel1.Visible = false;
                Panel2.Visible = false;
                Panel3.Visible = true;
            }
           
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            string type_user = "";
            string sms_type_user = "";
            //if (RadioButtonList1.SelectedValue == "1")
            //{
            //    type_user = "متخصص";
            //    sms_type_user = "متخصص";

            //}
            //else if (RadioButtonList1.SelectedValue == "2")
            //{
            //    type_user = "کاربر معمولی";
            //    sms_type_user = "کارفرمای";
            //}
            //else if (RadioButtonList1.SelectedValue == "3")
            //{
            //    type_user = "کارمند";
            //    sms_type_user = "کارمند";
            //}
            //else if (RadioButtonList1.SelectedValue == "4")
            //{
            //    type_user = "معرف";
            //    sms_type_user = "کاربر";

            //}
            DataClasses1DataContext Db = new DataClasses1DataContext();
            var user_exist= Db.User_tbls.Where(c => c.Phone == mobile_number1.Text);
            if (user_exist.Count() == 0) {

                Db.P_Insert_User_tbl(name.Text, null, Dateshamsi1403(), Password.Text, null, mobile_number1.Text, null, null, null, null, Dateshamsi1403(), null, type_user, true, true, null, null, null, null, true, null);
                var phone = mobile_number1.Text.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2").Replace("۳", "3").Replace("۴", "4").Replace("۵", "5").Replace("۶", "6").Replace("۷", "7").Replace("۸", "8").Replace("۹", "9");

                string Message = "Nobin Gostar Paya\n" + sms_type_user + " گرامی " + name.Text + "\n" + "پنل کاربری شما ایجاد گردید." + "\n https://nobincommerce.com/account/Login";
                 SmsSender.SendSms(phone, Message);
                
                //string url = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + phone + "&text=" + "Nobin Gostar Paya\n" + sms_type_user + " گرامی " + name.Text + "\n" + "پنل کاربری شما ایجاد گردید." + "\n https://nobincommerce.com/account/Login" + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";
                //HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                //System.Net.WebResponse resp = req.GetResponse();
                //var st = resp.GetResponseStream();
                //var sr = new System.IO.StreamReader(st, Encoding.UTF8);
                //string _responseStr = sr.ReadToEnd();
                var user = Db.User_tbls.Where(c => c.Phone == mobile_number1.Text);
                if (user.Count() == 1)
                {

                    Db.P_Insert_Message_to_maneger_tbl(user.Single().Name, mobile_number1.Text, user.Single().Email, "ثبت نام در سامانه به عنوان " + type_user, "سلام " + "من " + user.Single().Name + " هستم." + " " + type_user + " هستم.", Dateshamsi1403(), false, null, null, user.Single().id, null);
                    var message = Db.Message_to_maneger_tbls.Where(c => c.id_user_sender == user.Single().id).OrderByDescending(c => c.id);
                    Db.P_Insert_all_message_tbl(null, message.Take(1).Single().id, null, null, user.Single().id, null, "سلام " + "من " + user.Single().Name + " هستم." + " " + type_user + " هستم.", DateTime.Now.Date, DateTime.Now.TimeOfDay, null, null, null, true);
                   if(type_user== "کارمند" || type_user== "متخصص")
                    {
                        var user_maneger = Db.User_tbls.Where(c => c.Role == "مدیر").Take(1).Single();
                        Db.P_Insert_all_message_tbl(null, message.Take(1).Single().id, null, null, user_maneger.id, null, "با سلام و سپاس از شما بابت ثبت نام در سامانه ایمپورا. لطفا اطلاعات خود را از قسمت ویرایش پروفایل تکمیل نمایید. همچنین  می توانید رزومه خود را در همین صفحه ی تیکت بارگذاری و ارسال نمایید. ", DateTime.Now.Date, DateTime.Now.TimeOfDay, null, null, null, true);

                    }
                    if (Request.QueryString["I"] != null)
                    {
                        Db.P_Insert_introducer_tbl(user.Single().id, Convert.ToInt32(Request.QueryString["I"]), Request.QueryString["I"].ToString(), DateTime.Now.Date, DateTime.Now.TimeOfDay);

                    }
                   

                }

                success_message.Visible = true;
                success_Label.Text = "با موفقیت ثبت گردید.";
                Response.Redirect("~/account/Login.aspx");
            }
            else
            {
                Response.Redirect("~/account/Login.aspx");
            }
           
        }
    }
}