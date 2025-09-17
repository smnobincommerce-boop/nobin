using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplicationImpora2222025.Helper;

namespace WebApplicationImpora2222025
{
    public partial class register_user_for_car : System.Web.UI.Page
    {

        protected void ValidateFile(object source, ServerValidateEventArgs args)
        {
            CustomValidator validator = (CustomValidator)source;
            FileUpload fileUpload = null;

            if (validator.ID == "CustomValidator1")
                fileUpload = fileUpload1;
            else if (validator.ID == "CustomValidator2")
                fileUpload = fileUpload2;
            else if (validator.ID == "CustomValidator3")
                fileUpload = fileUpload3;

            if (fileUpload == null || !fileUpload.HasFile)
            {
                args.IsValid = false;
                return;
            }

            string fileName = fileUpload.FileName;
            string fileExtension = Path.GetExtension(fileName).ToLower();
            int fileSize = fileUpload.PostedFile.ContentLength;
            int maxSize = 2 * 1024 * 1024; // 2MB

            string[] allowedExtensions = { ".jpg", ".png", ".jpeg" };

            if (Array.Exists(allowedExtensions, ext => ext == fileExtension) && fileSize <= maxSize)
            {
                args.IsValid = true; // فایل معتبر است
            }
            else
            {
                args.IsValid = false; // فایل نامعتبر است
            }
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "نوبین | فرم ثبت اطلاعات";
            Page.MetaDescription = "فرم ثبت اطلاعات  برای ثبت نام خودرو های وارداتی";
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
                Label22.Text = "اطلاعات شما قبلا به ثبت رسیده است از پنل کاربری خود لاگین کنید و پیگیری نمایید.";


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

            string fileName = "";
            string fileName2 = "";
            string fileName3 = "";
            string directoryPath = "";
            string address_file = "";
            string folder = "";

            if (fileUpload1.HasFile && fileUpload2.HasFile && fileUpload3.HasFile)
            {
                folder = "pic";
                directoryPath = Server.MapPath(string.Format("/files/rerister/{0}/", folder.Trim()));
                address_file = string.Format("/files/rerister/{0}/", folder.Trim());
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                fileName = Path.GetFileName(fileUpload1.PostedFile.FileName);
                fileName =Commonlyusedcodes.code() +Commonlyusedcodes.TrimString(fileName);
                fileUpload1.PostedFile.SaveAs(Server.MapPath("~" + address_file) + fileName);
                fileName = address_file + fileName;

                fileName2 = Path.GetFileName(fileUpload2.PostedFile.FileName);
                fileName2 = Commonlyusedcodes.code() + Commonlyusedcodes.TrimString(fileName2);
                fileUpload2.PostedFile.SaveAs(Server.MapPath("~" + address_file) + fileName2);
                fileName2 = address_file + fileName2;

                fileName3 = Path.GetFileName(fileUpload3.PostedFile.FileName);
                fileName3 = Commonlyusedcodes.code() + Commonlyusedcodes.TrimString(fileName3);
                fileUpload3.PostedFile.SaveAs(Server.MapPath("~" + address_file) + fileName3);
                fileName3 = address_file + fileName3;
            }

            var user = Db.User_tbls.Where(c => c.Phone == mobilemanegment.Text);
            if (user.Count() == 0)
            {



                Db.P_Insert_User_tbl(Name.Text + " " + last_name.Text, last_name.Text, PersianDate.GetPersianDate(), "1234", Email_txt.Text, mobilemanegment.Text, addresscompany.Text, pstsal_code.Text, "", "/img/default-user.png", PersianDate.GetPersianDate(), graduate_fild.Text, "کاربر معمولی", true, true, "", "", national_num.Text, "", Single, "");
                var exist_info = Db.User_complete_info_tbls.Where(c => c.id_user == user.Single().id);

                if (exist_info.Count() == 0)
                {
                    Db.P_Insert_User_complete_info_tbl(user.Single().id, phonecompany.Text, citycompany.Text, back_num_national.Text, date_born.Text, false, num_sheba.Text, bank_detail.Text, num_sheba.Text, fileName, fileName3, fileName2);
                }
                Db.P_Insert_Message_to_maneger_tbl(Name.Text + " " + last_name.Text, mobilemanegment.Text, null, " متقاضی ثبت خودرو وارداتی در سامانه گمرک ", "من متقاضی ثبت کد ملی در زمینه خودرو های وارداتی طبق مصوبه دولت هستم  " + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: " + date_born.Text, DateTime.Now.ToShortDateString().ToString(), false, null, null, user.Single().id, null);

                var message1 = Db.Message_to_maneger_tbls.Where(c => c.id_user_sender == user.Single().id).OrderByDescending(c => c.id);
                if (message1.Count() > 0)
                {
                    Db.P_Insert_all_message_tbl(null, message1.Take(1).Single().id, null, null, user.Single().id, null, "من متقاضی ثبت کد ملی در زمینه خودرو های وارداتی طبق مصوبه دولت هستم  " + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: ", DateTime.Now.Date, DateTime.Now.TimeOfDay, null, null, fileName, true);

                }

                string url = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + mobilemanegment.Text + "&text=" + "Nobin Gostar Paya\n" + Name.Text + " " + last_name.Text + "\n" + "اطلاعات  شما ثبت گردید." + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";
                string url2 = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + "09120328839" + "&text=" + "Nobin Gostar Paya\n" + "\n یک متقاضی خودرو در سامانه ثبت شد." + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";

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
                    if (Session["FormToken"] != null && hiddenToken.Value == Session["FormToken"].ToString())
                    {
                        // پردازش فرم فقط برای اولین بار انجام شود
                        Session["FormToken"] = null; // حذف توکن برای جلوگیری از ارسال مجدد

                        // ادامه پردازش فرم
                    }
                    else
                    {
                        lblMessage.Text = "لطفاً مجدداً فرم را ارسال نکنید!";
                    }
                    Response.Redirect(url_ + "?corect=1");

                

                }
                else
                {
                    if (Session["FormToken"] != null && hiddenToken.Value == Session["FormToken"].ToString())
                    {
                        // پردازش فرم فقط برای اولین بار انجام شود
                        Session["FormToken"] = null; // حذف توکن برای جلوگیری از ارسال مجدد

                        // ادامه پردازش فرم
                    }
                    else
                    {
                        lblMessage.Text = "لطفاً مجدداً فرم را ارسال نکنید!";
                    }
                    Response.Redirect(url_ + "?T=" + Request.QueryString["T"] + "&corect" + "=1");
                }



            }
            else if (user.Count() == 1)
            {
                Db.P_Update_user_tbl(user.Single().id, Name.Text, last_name.Text, PersianDate.GetPersianDate(), user.Single().Password, Email_txt.Text, phonecompany.Text, addresscompany.Text, pstsal_code.Text, "", "/img/default-user.png", PersianDate.GetPersianDate(), graduate_fild.Text, "کاربر معمولی", true, true, "", "", national_num.Text, "", Single, "", true);
                Db.P_Insert_Message_to_maneger_tbl(Name.Text + " " + last_name.Text, mobilemanegment.Text, null, " متقاضی ثبت خودرو وارداتی در سامانه گمرک ", "من متقاضی ثبت کد ملی در زمینه خودرو های وارداتی طبق مصوبه دولت هستم  " + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: " + date_born.Text, DateTime.Now.ToShortDateString().ToString(), false, null, null, user.Single().id, null);

                var message1 = Db.Message_to_maneger_tbls.Where(c => c.id_user_sender == user.Single().id).OrderByDescending(c => c.id);
                if (message1.Count() > 0)
                {
                    Db.P_Insert_all_message_tbl(null, message1.Take(1).Single().id, null, null, user.Single().id, null, "من متقاضی ثبت کد ملی در زمینه خودرو های وارداتی طبق مصوبه دولت هستم  " + "جنسیت : " + sex.SelectedValue.ToString() + " " + "وضعیت تاهل: " + marry.SelectedValue.ToString() + " تاریخ تولد: ", DateTime.Now.Date, DateTime.Now.TimeOfDay, null, null, fileName, true);

                }
                string url = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + mobilemanegment.Text + "&text=" + "Nobin Gostar Paya\n" + Name.Text + " " + last_name.Text + "\n" + "اطلاعات  شما ثبت گردید." + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";
                string url2 = "http://login.parsgreen.com/UrlService/sendSMS.ashx?from=" + "5000267458" + "&to=" + "09120328839" + "&text=" + "Nobin Gostar Paya\n" + "\n یک متقاضی خودرو در سامانه ثبت شد." + "&signature=" + "D4A5AF4F-DC56-4EB4-8AD7-A4DDE8C542C8";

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

                var exist_info = Db.User_complete_info_tbls.Where(c => c.id_user == user.Single().id);

                if (exist_info.Count() == 0)
                {
                    Db.P_Insert_User_complete_info_tbl(user.Single().id, phonecompany.Text, citycompany.Text, back_num_national.Text, date_born.Text, false, num_sheba.Text, bank_detail.Text, num_sheba.Text, fileName, fileName2, fileName3);
                }
                else if (exist_info.Count() == 1)
                {
                    Db.P_Update_User_complete_info_tbl(exist_info.Single().id, exist_info.Single().id_user, phonecompany.Text, citycompany.Text, back_num_national.Text, date_born.Text, false, num_sheba.Text, bank_detail.Text, num_sheba.Text, fileName, fileName3, fileName2);
                }
                string url_ = HttpContext.Current.Request.Url.AbsolutePath;
                if (Request.QueryString["T"] == null)
                {
                    if (Session["FormToken"] != null && hiddenToken.Value == Session["FormToken"].ToString())
                    {
                        // پردازش فرم فقط برای اولین بار انجام شود
                        Session["FormToken"] = null; // حذف توکن برای جلوگیری از ارسال مجدد

                        // ادامه پردازش فرم
                    }
                    else
                    {
                        lblMessage.Text = "لطفاً مجدداً فرم را ارسال نکنید!";
                    }
                    Response.Redirect(url_ + "?corect=1");
                }
                else
                {
                    if (Session["FormToken"] != null && hiddenToken.Value == Session["FormToken"].ToString())
                    {
                        // پردازش فرم فقط برای اولین بار انجام شود
                        Session["FormToken"] = null; // حذف توکن برای جلوگیری از ارسال مجدد

                        // ادامه پردازش فرم
                    }
                    else
                    {
                        lblMessage.Text = "لطفاً مجدداً فرم را ارسال نکنید!";
                    }
                    Response.Redirect(url_ + "?T=" + Request.QueryString["T"] + "&corect" + "=1");
                }
            }
        }
    }
}