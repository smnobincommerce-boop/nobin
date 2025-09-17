using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.IO;
namespace WebApplicationImpora2222025
{
    public partial class my_page : System.Web.UI.Page
    {
        public static string pic_url = "";
        public static string pic_url2 = "";
        public static string title_pg = "";
        public static string date_publich = "";
        public static string date_last_edit_utc = "";
        public static string canonical_url = "";
        public static string robot_follow = "";
        public static string robot_index = "";
        public static string page_name = "";
        public static string alt_main_image = "";
        public static string namepersonal = null;
        public static string description_personal = null;        
        public static string date_last_edit = null;
        public static string tags1 = null;
        public static string tags2 = null;
        public static string tags3 = null;
        public static string about_me = null;
        public static string description_about_me = null;
        public static string main_image = "";
        public static string main_image_qr = "";
        
        private static string Dateshamsi(DateTime a)
        {
            try
            {
                string date = string.Empty;
                DateTime nowshamsi = DateTime.Parse("1/1/1400 00:00:00 AM");
                //DateTime now = DateTime.Parse("12/28/2022 00:00:00 AM");
                DateTime now = a;
                DateTime miladi = DateTime.Parse("3/21/2021 00:00:00 AM");
                int year_shmsi = 1400;
                if (a < miladi)
                {
                    year_shmsi = 1399;
                    miladi = DateTime.Parse("3/20/2020 00:00:00 AM");

                }

                TimeSpan delta = now - miladi;
                int yy = (int)(delta.TotalDays / 365);
                if (yy < 4)
                {
                    double yyyy = delta.TotalDays - (yy * 365);
                    int yy2 = yy + year_shmsi;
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
                    int yy2 = yy + 1399;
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

        protected void Page_Load(object sender, EventArgs e)
        {
            DataClasses1DataContext db = new DataClasses1DataContext();
            var staff = db.User_tbls.Where(c => c.id == Convert.ToInt32(Request.QueryString["staff"].ToString()));
            if (staff.Count() == 1)
            {
                main_image_qr = "";
                main_image = "";
                pic_url = "";
                pic_url2 = "";
                title_pg = "";
                date_publich = "";
                date_last_edit_utc = "";
                canonical_url = "";
                robot_follow = "";
                robot_index = "";
                page_name = "";
                alt_main_image = "";  
                namepersonal = "";
                description_personal = "";                
                date_last_edit = "";
                tags1 = "";
                tags2 = "";
                tags3 = "";
                about_me = "";
                description_about_me = "";
               
                user_id.Text = Request.QueryString["staff"].ToString();
                namepersonal = staff.Single().Name;
                page_name= staff.Single().Name;
                var staff_staff = db.Staff_tbls.Where(c => c.Mobile == staff.Single().Phone || c.Phone == staff.Single().Phone);
                string generatebarcode = "https://nobincommerce.com/" + "my-page?staff=" + staff.Single().id.ToString();
                //QRCodeGenerator qrGenerator = new QRCodeGenerator();
                //QRCodeData qrCodeData = qrGenerator.CreateQrCode(generatebarcode, QRCodeGenerator.ECCLevel.Q);
                //System.Web.UI.WebControls.Image imgBarCode = new System.Web.UI.WebControls.Image();
                //imgBarCode.Height = 150;
                //imgBarCode.Width = 150;
                //QRCode qrCode = new QRCode(qrCodeData);                
                //using (Bitmap bitMap = qrCode.GetGraphic(20))
                //{
                //    using (MemoryStream ms = new MemoryStream())
                //    {
                //        bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                //        byte[] byteImage = ms.ToArray();
                //        imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                //    }
                //    plBarCode.Controls.Add(imgBarCode);
                //}

                if (staff_staff.Count() == 1)
                {
                    description_personal = staff_staff.Single().Description_activity;
                }
                if (staff.Single().personality == true )
                {
                    add_ress.Visible = false;
                }
                else
                {
                    add_ress.Visible = true;
                    add_ress_a.InnerText = staff.Single().Address;
                   
                }
                if (staff.Single().project_recive_ability == true)
                {
                    tik_comfirm.Visible = true;
                }
                else
                {
                    tik_comfirm.Visible = false;
                }
                about_me = staff.Single().About_me;
                description_about_me = staff.Single().cv;
                date_last_edit = staff.Single().Lastedit;
                //DateTime date_utc = Convert.ToDateTime(date_last_edit).AddHours(-4).AddMinutes(30);
                //date_last_edit_utc = date_utc.ToString();
                canonical_url = "https://nobincommerce.com/" + "my-page?staff=" + staff.Single().id.ToString();
                var entry_user = db.activity_tbls.Where(c => c.id_user == Convert.ToInt32(Request.QueryString["staff"].ToString())).OrderByDescending(c=> c.id);
                if (entry_user.Count() > 0)
                {
                    date_publich = Dateshamsi(Convert.ToDateTime(entry_user.First().date));                    
                }
                string url = HttpContext.Current.Request.Url.AbsoluteUri;
                string path = HttpContext.Current.Request.Url.AbsolutePath;
                string url_path = url.Replace(path, "").Replace("?staff=" + Request.QueryString["staff"].ToString(), "").Replace(".aspx" , "");
                pic_url = url_path + staff.Single().Pic;
                pic_url2 = "../" + staff.Single().Pic;
                alt_main_image = "تصویر " + staff.Single().Name;
                //address_page.Text = url_path + "my-page?staff=" + staff.Single().id.ToString();
                txt_website.HRef= url_path + "/my-page?staff=" + staff.Single().id.ToString();
                txt_website.InnerText = url_path + "/my-page?staff=" + staff.Single().id.ToString();
                if (staff.Single().Email != null || staff.Single().Email != "") 
                {
                    Email_tr.Visible = true;
                    txt_email.InnerText = staff.Single().Email.ToString();
                    txt_email.HRef = "Email:" + staff.Single().Email.ToString();
                }
                else
                {
                    Email_tr.Visible = false;
                    txt_email.InnerText = "A@a.com";
                }
                if (staff.Single().Phone != null)
                {
                    
                    var tel_internal = db.Tel_internal_for_user_Tables.Where(c => c.id_user == Convert.ToInt32(Request.QueryString["staff"].ToString()));
                    if (tel_internal.Count() > 0)
                    {
                        DataTable MyDataTable = new DataTable();
                        MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "tel" });
                        MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "tel_href" });
                        MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "tel_internal" });
                        foreach (var element in tel_internal)
                        {
                            var row = MyDataTable.NewRow();
                            row["tel"] = element.tel;
                            row["tel_href"] = "Tel:" + element.tel;
                            row["tel_internal"] = " داخلی " + element.tel_internal;
                            MyDataTable.Rows.Add(row);
                        }
                        repeater_tel.DataSource = MyDataTable;
                        repeater_tel.DataBind();
                    }
                   
                                      
                }                
                main_image_qr = url_path + "/img/QRcode/download.png";
                main_image= url_path + staff.Single().Pic;
                robot_follow = "Follow";
                robot_index = "Index";
                title_pg = staff.Single().Name.ToString();                
                Page.Title = staff.Single().Name.ToString();
                var skills = db.user_skills_tables.Where(c => c.id_user == Convert.ToInt32(Request.QueryString["staff"].ToString()));
                if (skills.Count() > 0)
                {
                    DataTable MyDataTable = new DataTable();
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "skill" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "percentskill" });
                    int conter1 = 0;
                    foreach (var element in skills)
                    {
                        conter1++;
                        var row = MyDataTable.NewRow();
                        row["skill"] = element.skills;
                        row["percentskill"] = element.percent_skill.ToString();
                        MyDataTable.Rows.Add(row);
                        if (conter1 == 1)
                        {
                            tags1 = element.skills;
                        }
                        if (conter1 == 2)
                        {
                            tags2 = element.skills;
                        }
                        if (conter1 == 3)
                        {
                            tags3 = element.skills;
                        }
                    }
                    repeater_skills.DataSource = MyDataTable;
                    repeater_skills.DataBind();
                   
                }
                Page.MetaDescription = staff.Single().About_me.ToString();
                Page.MetaKeywords = tags1 + ", " + tags2 + ", " + tags3;
                var education = db.user_education_tables.Where(c => c.id_user == Convert.ToInt32(Request.QueryString["staff"].ToString()));
                if (education.Count() > 0)
                {
                    DataTable MyDataTable = new DataTable();
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "date_start" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "date_end" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "education" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "city" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "university" });
                   
                    foreach (var element in education)
                    {
                       
                        var row = MyDataTable.NewRow();
                        row["date_start"] = element.date_start;
                        row["date_end"] = element.date_end;
                        row["education"] = element.education;
                        row["city"] = element.city;
                        row["university"] = element.university;

                        MyDataTable.Rows.Add(row);

                    }
                    repeater_education.DataSource = MyDataTable;
                    repeater_education.DataBind();

                }

                var project_or_job = db.user_project_tables.Where(c => c.id_user == Convert.ToInt32(Request.QueryString["staff"].ToString()));
                if (project_or_job.Count() > 0)
                {
                    DataTable MyDataTable = new DataTable();
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "date_start" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "date_end" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "des_project" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "company" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "position" });
                    
                    foreach (var element in project_or_job)
                    {
                        
                        var row = MyDataTable.NewRow();
                        row["date_start"] = element.date_start;
                        row["date_end"] = element.date_end;
                        row["des_project"] = element.description;
                        row["company"] = element.company_or_project;
                        row["position"] = element.position;

                        MyDataTable.Rows.Add(row);

                    }
                    Repeater_des_cv.DataSource = MyDataTable;
                    Repeater_des_cv.DataBind();

                }

                var experiment = db.user_special_practical_Tables.Where(c => c.id_user == Convert.ToInt32(Request.QueryString["staff"].ToString()));
                if (experiment.Count() > 0)
                {
                    DataTable MyDataTable = new DataTable();
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "name_page" });
                    MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "link" });

                    foreach (var element in experiment)
                    {
                        var exp = db.Text_for_store_steels.Where(c => c.id == element.id_text_for_store_steel);
                        if (exp.Count() == 1)
                        {
                            var row = MyDataTable.NewRow();
                            row["name_page"] = exp.Single().name_page;
                            row["link"] = exp.Single().address_;
                            MyDataTable.Rows.Add(row);
                        }
                    }
                    repeater_practic.DataSource = MyDataTable;
                    repeater_practic.DataBind();

                }
                int id_messeges_query = Convert.ToInt32(Request.QueryString["staff"].ToString());
                var message_messeges = from a in db.Message_user_in_paper_tbls
                                       join c in db.User_tbls on a.id_user equals c.id
                                       where (a.id_staff == id_messeges_query && a.comfirm == true && a.id_reply == null)
                                       orderby (a.id)
                                       select new { c.Pic, c.Name, c.Role, a.id_user, a.id_reply, a.id, a.message, a.time, a.date };
                //Db.Message_user_in_paper_tbls.Where(c => c.id_paper == id_messeges_query && c.comfirm == true && c.id_reply == null);

                DataTable tbl_comment = new DataTable();

                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Name" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Pic" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Role" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.Boolean"), ColumnName = "Role_visible" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "des_service" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "subject" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "datechoosecontact" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "message" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "time_create" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "date_create" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "address_file" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.Boolean"), ColumnName = "address_file_visible" });

                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Name_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Pic_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Role_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.Boolean"), ColumnName = "Role_visible_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "des_service_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "subject_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "datechoosecontact_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "message_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "time_create_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "date_create_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "address_file_reply1" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.Boolean"), ColumnName = "address_file_visible_reply1" });

                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Name_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Pic_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Role_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.Boolean"), ColumnName = "Role_visible_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "des_service_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "subject_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "datechoosecontact_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "message_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "time_create_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "date_create_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "address_file_reply2" });
                tbl_comment.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.Boolean"), ColumnName = "address_file_visible_reply2" });


                int conter = 0;
                foreach (var element in message_messeges)
                {

                    conter++;
                    var row = tbl_comment.NewRow();
                    //var user_messege = Db.User_tbls.Where(c => c.id == element.id_user).Single();
                    row["Name"] = element.Name.ToString();
                    if (element.Pic == null)
                    {
                        row["Pic"] = "/img/default-user.png";
                    }
                    else
                    {
                        row["Pic"] = element.Pic;
                    }

                    if (element.Role == "مدیر" || element.Role == "کارشناس بخش خدمات تخصصی")
                    {
                        row["Role_visible"] = true;
                    }
                    else
                    {
                        row["Role_visible"] = false;
                    }
                    row["Role"] = element.Role;
                    row["des_service"] = "";
                    row["subject"] = "";
                    row["datechoosecontact"] = "";
                    row["message"] = element.message;
                    row["time_create"] = element.time;
                    row["date_create"] = element.date;
                    row["address_file"] = "";
                    row["address_file_visible"] = false;

                    var reply = from a in db.Message_user_in_paper_tbls
                                join c in db.User_tbls on a.id_user equals c.id
                                where (a.id_staff == id_messeges_query && a.id_reply == element.id && a.comfirm == true)
                                orderby (a.id)
                                select new { c.Pic, c.Name, c.Role, a.id_user, a.id_reply, a.id, a.message, a.time, a.date };

                    if (reply.Count() > 0)
                    {
                        int num_reply = 0;
                        int count_reply = reply.Count();
                        foreach (var element_reply in reply)
                        {
                            num_reply++;
                            if (num_reply < 3)
                            {
                                row["Name_reply" + num_reply.ToString()] = element_reply.Name.ToString();
                                if (element_reply.Pic == null)
                                {
                                    row["Pic_reply" + num_reply.ToString()] = "/img/default-user.png";
                                }
                                else
                                {
                                    row["Pic_reply" + num_reply.ToString()] = element_reply.Pic;
                                }

                                if (element_reply.Role == "مدیر" || element_reply.Role == "کارشناس بخش خدمات تخصصی")
                                {
                                    row["Role_visible_reply" + num_reply.ToString()] = true;
                                }
                                else
                                {
                                    row["Role_visible_reply" + num_reply.ToString()] = false;
                                }
                                row["Role_reply" + num_reply.ToString()] = element_reply.Role;
                                row["des_service_reply" + num_reply.ToString()] = "";
                                row["subject_reply" + num_reply.ToString()] = "";
                                row["datechoosecontact_reply" + num_reply.ToString()] = "";
                                row["message_reply" + num_reply.ToString()] = element_reply.message;
                                row["time_create_reply" + num_reply.ToString()] = element_reply.time;
                                row["date_create_reply" + num_reply.ToString()] = element_reply.date;
                                row["address_file_reply" + num_reply.ToString()] = "";
                                row["address_file_visible_reply" + num_reply.ToString()] = true;
                            }
                            if (num_reply == count_reply && num_reply < 3)
                            {
                                for (int i = count_reply + 1; i < 3; i++)
                                {
                                    row["Name_reply" + i.ToString()] = "";
                                    row["Pic_reply" + i.ToString()] = "";
                                    row["Role_visible_reply" + i.ToString()] = false;
                                    row["Role_reply" + i.ToString()] = "";
                                    row["des_service_reply" + i.ToString()] = "";
                                    row["subject_reply" + i.ToString()] = "";
                                    row["datechoosecontact_reply" + i.ToString()] = "";
                                    row["message_reply" + i.ToString()] = "";
                                    row["time_create_reply" + i.ToString()] = "";
                                    row["date_create_reply" + i.ToString()] = "";
                                    row["address_file_reply" + i.ToString()] = "";
                                    row["address_file_visible_reply" + i.ToString()] = false;
                                }
                            }
                        }

                    }
                    else
                    {

                        for (int i = 0 + 1; i < 3; i++)
                        {
                            row["Name_reply" + i.ToString()] = "";
                            row["Pic_reply" + i.ToString()] = "";
                            row["Role_visible_reply" + i.ToString()] = false;
                            row["Role_reply" + i.ToString()] = "";
                            row["des_service_reply" + i.ToString()] = "";
                            row["subject_reply" + i.ToString()] = "";
                            row["datechoosecontact_reply" + i.ToString()] = "";
                            row["message_reply" + i.ToString()] = "";
                            row["time_create_reply" + i.ToString()] = "";
                            row["date_create_reply" + i.ToString()] = "";
                            row["address_file_reply" + i.ToString()] = "";
                            row["address_file_visible_reply" + i.ToString()] = false;
                        }

                    }


                    tbl_comment.Rows.Add(row);
                }

                ListView_message_messeges.DataSource = tbl_comment;
                ListView_message_messeges.DataBind();
            }
            else
            {
                Response.Redirect("https://nobincommerce.com/");
            }
        }
        private static string Dateshamsi()
        {
            try
            {
                string date = string.Empty;
                DateTime nowshamsi = DateTime.Parse("1/1/1400 00:00:00 AM");
                //DateTime now = DateTime.Parse("12/28/2022 00:00:00 AM");
                DateTime now = DateTime.Now;
                DateTime miladi = DateTime.Parse("3/21/2021 00:00:00 AM");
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

        protected void send_message_Click(object sender, EventArgs e)
        {

            DataClasses1DataContext Db = new DataClasses1DataContext();
            if (txt_mobile.Text.Length == 11)
            {
                string mobile_ = txt_mobile.Text.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2").Replace("۳", "3").Replace("۴", "4").Replace("۵", "5").Replace("۶", "6").Replace("۷", "7").Replace("۸", "8").Replace("۹", "9");
                var user_exist = Db.User_tbls.Where(c => c.Phone == mobile_);
                if (user_exist.Count() == 0)
                {
                    Db.P_Insert_User_tbl(txt_name.Text, null, Dateshamsi(), null, null, mobile_, null, null, null, null, null, null, "کاربر معمولی", false, false, null, null, null, null, true, null);

                }

                var user = Db.User_tbls.Where(c => c.Phone == mobile_);

                Db.P_Insert_Message_user_in_paper_tbl(null, 1061, null, txt_message.Text, Dateshamsi(), DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString(), false, Convert.ToInt32(Request.QueryString["staff"].ToString()));
                Db.SubmitChanges();
                string message1 = "Success!" + "\n " + "پیام شما با موفقیت ارسال گردید";
                Label1.Text = message1;
                Label1.Visible = true;
                txt_mobile.Text = "";
                txt_name.Text = "";
                txt_message.Text = "";
                string url = HttpContext.Current.Request.Url.AbsoluteUri;
                Response.Redirect(url);
            }
            else
            {
                string message1 = "خطا!!" + "\n " + "لطفا یک شماره تلفن معتبر وارد نمایید.";
                Label1.Text = message1;
                Label1.Visible = true;

            }
        }
    }
}
