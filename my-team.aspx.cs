using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
namespace WebApplicationImpora2222025
{
    
    public partial class my_team : System.Web.UI.Page
    {
        public static string pedram_img = "";
        public static string mohsen_img = "";
        public static string sahar_img = "";
        public static string niloofar_img = "";
        public static string parsa_img = "";
        public static string babak_img = "";
        public static string amir_img = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            pedram_img = "";
            mohsen_img = "";
            sahar_img = "";
            niloofar_img = "";
            parsa_img = "";
            babak_img = "";
            amir_img = "";
            DataClasses1DataContext db = new DataClasses1DataContext();
            var user_maneger_pedram = db.User_tbls.Where(c => c.id == 1029);
            if (user_maneger_pedram.Count() == 1)
            {
                if (File.Exists(Server.MapPath(string.Format("~" + user_maneger_pedram.Single().Pic)))) 
                {
                    pedram_img = user_maneger_pedram.Single().Pic.Replace("/img", "img");
                }
                else
                {
                    pedram_img = "img/team-photo/Pedram-hosein-khani-300-300.jpg";
                }
            }

            var user_maneger_mohsen_img = db.User_tbls.Where(c => c.id == 9);
            if (user_maneger_mohsen_img.Count() == 1)
            {                
                if (File.Exists(Server.MapPath(string.Format("~" + user_maneger_mohsen_img.Single().Pic))))
                {
                    mohsen_img = user_maneger_mohsen_img.Single().Pic.Replace("/img", "img");
                }
                else
                {
                    mohsen_img = "img/team-photo/mohsen-soleimani.jpg";
                }
            }

            var user_maneger_sahar_img = db.User_tbls.Where(c => c.id == 11);
            if (user_maneger_sahar_img.Count() == 1)
            {                
                if (File.Exists(Server.MapPath(string.Format("~" + user_maneger_sahar_img.Single().Pic))))
                {
                    sahar_img = user_maneger_sahar_img.Single().Pic.Replace("/img", "img");
                }
                else
                {
                    sahar_img = "img/team-photo/sahar-kohfar.jpg";
                }
            }

            var user_maneger_niloofar_img = db.User_tbls.Where(c => c.id == 15);
            if (user_maneger_niloofar_img.Count() == 1)
            {               
                if (File.Exists(Server.MapPath(string.Format("~" + user_maneger_niloofar_img.Single().Pic))))
                {
                    niloofar_img = user_maneger_niloofar_img.Single().Pic.Replace("/img", "img");
                }
                else
                {
                    niloofar_img = "img/team-photo/niloofar-taheri.jpg";
                }
            }

            var user_maneger_parsa_img = db.User_tbls.Where(c => c.id == 1031);
            if (user_maneger_parsa_img.Count() == 1)
            {
                if (File.Exists(Server.MapPath(string.Format("~" + user_maneger_parsa_img.Single().Pic))))
                {
                    parsa_img = user_maneger_parsa_img.Single().Pic.Replace("/img", "img");
                }
                else
                {
                    parsa_img = "img/team-photo/parsa-hosein-khani-300-300.jpg";
                }
            }

            var user_maneger_babak_img = db.User_tbls.Where(c => c.id == 1069);
            if (user_maneger_babak_img.Count() == 1)
            {
                if (File.Exists(Server.MapPath(string.Format("~" + user_maneger_babak_img.Single().Pic))))
                {
                    babak_img = user_maneger_babak_img.Single().Pic.Replace("/img", "img");
                }
                else
                {
                    babak_img = "img/team-photo/babak-hosein-khani-300-300.jpg";
                }
            }

            var user_maneger_amir_img = db.User_tbls.Where(c => c.id == 2297);
            if (user_maneger_amir_img.Count() == 1)
            {
                if (File.Exists(Server.MapPath(string.Format("~" + user_maneger_amir_img.Single().Pic))))
                {
                    amir_img = user_maneger_amir_img.Single().Pic.Replace("/img", "img");
                }
                else
                {
                    amir_img = "img/team-photo/shafiee.jpg";
                }
            }


            var engin_architect = db.User_tbls.Where(c => c.Role == "کارشناس"  && c.show_profile == true);
            //var engin_civil = db.User_tbls.Where(c => c.Role == "کارشناس" && c.professionalism == "مهندس عمران" && c.show_profile == true);
            //var engin_mechanic = db.User_tbls.Where(c => c.Role == "کارشناس" && c.professionalism == "مهندس مکانیک" && c.show_profile == true);
            //var engin_elec_power = db.User_tbls.Where(c => c.Role == "کارشناس" && c.professionalism == "مهندس برق" && c.show_profile == true);

            DataTable MyDataTable = new DataTable();
            MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "alt" });
            MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "pic" });
            MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "name" });
            MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Specialty" });
            MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "about" });
            MyDataTable.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "id" });
            foreach (var element in engin_architect)
            {

                var row = MyDataTable.NewRow();
                row["alt"] = "تصویر " + element.Name;
                row["pic"] = element.Pic;
                row["name"] = element.Name + element.Lastname;
                row["Specialty"] = "کارشناس";
                row["about"] = element.About_me;
                row["id"] = element.id.ToString();
                MyDataTable.Rows.Add(row);

            }
            repeater_engineer_architect.DataSource = MyDataTable;
            repeater_engineer_architect.DataBind();

            //DataTable MyDataTable2 = new DataTable();
            //MyDataTable2.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "alt" });
            //MyDataTable2.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "pic" });
            //MyDataTable2.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "name" });
            //MyDataTable2.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Specialty" });
            //MyDataTable2.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "about" });
            //MyDataTable2.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "id" });

            //foreach (var element in engin_civil)
            //{

            //    var row = MyDataTable2.NewRow();
            //    row["alt"] = "تصویر " + element.Name;
            //    row["pic"] = element.Pic;
            //    row["name"] = element.Name;
            //    row["Specialty"] = element.professionalism;
            //    row["about"] = element.About_me;
            //    row["id"] = element.id.ToString();
            //    MyDataTable2.Rows.Add(row);

            //}
            //repeater_engineer_civil.DataSource = MyDataTable2;
            //repeater_engineer_civil.DataBind();

            //DataTable MyDataTable3 = new DataTable();
            //MyDataTable3.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "alt" });
            //MyDataTable3.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "pic" });
            //MyDataTable3.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "name" });
            //MyDataTable3.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Specialty" });
            //MyDataTable3.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "about" });
            //MyDataTable3.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "id" });


            //foreach (var element in engin_mechanic)
            //{

            //    var row = MyDataTable3.NewRow();
            //    row["alt"] = "تصویر " + element.Name;
            //    row["pic"] = element.Pic;
            //    row["name"] = element.Name;
            //    row["Specialty"] = element.professionalism;
            //    row["about"] = element.About_me;
            //    row["id"] = element.id.ToString();
            //    MyDataTable3.Rows.Add(row);

            //}
            //repeater_engineer_mechanic.DataSource = MyDataTable3;
            //repeater_engineer_mechanic.DataBind();


            //DataTable MyDataTable4 = new DataTable();
            //MyDataTable4.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "alt" });
            //MyDataTable4.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "pic" });
            //MyDataTable4.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "name" });
            //MyDataTable4.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "Specialty" });
            //MyDataTable4.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "about" });
            //MyDataTable4.Columns.Add(new DataColumn() { DataType = System.Type.GetType("System.String"), ColumnName = "id" });

            //foreach (var element in engin_elec_power)
            //{

            //    var row = MyDataTable4.NewRow();
            //    row["alt"] = "تصویر " + element.Name;
            //    row["pic"] = element.Pic;
            //    row["name"] = element.Name;
            //    row["Specialty"] = element.professionalism;
            //    row["about"] = element.About_me;
            //    row["id"] = element.id.ToString();
            //    MyDataTable4.Rows.Add(row);

            //}
            //repeater_engineer_power.DataSource = MyDataTable4;
            //repeater_engineer_power.DataBind();
        }
    }
}