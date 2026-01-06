using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        OracleConnection con;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string constr = @"DATA SOURCE = localhost:1521/XE; USER ID=22F-3359;PASSWORD=huzzi121";
            con = new OracleConnection(constr);

            con.Open();
            OracleCommand getEmps = con.CreateCommand();
            getEmps.CommandText = "SELECT * FROM admin WHERE adminid=" + Login.instance.t1;
            getEmps.CommandType = CommandType.Text;
            OracleDataReader empDR = getEmps.ExecuteReader();


            DataTable empDT = new DataTable();
            empDT.Load(empDR);

            con.Close();
            if (empDT.Rows.Count > 0)
            {
                DataRow row = empDT.Rows[0];
                
                label7.Text = row["username"].ToString();

            }

            con.Open();
            OracleCommand getpcount = con.CreateCommand();
            getpcount.CommandText = "SELECT COUNT(*) as pcount FROM patient";
            getpcount.CommandType = CommandType.Text;
            OracleDataReader pcount = getpcount.ExecuteReader();


            DataTable empDTt = new DataTable();
            empDTt.Load(pcount);

            con.Close();
            if (empDTt.Rows.Count > 0)
            {
                DataRow row = empDTt.Rows[0];

                label5.Text = row["pcount"].ToString();

            }
            con.Open();
            OracleCommand getacount = con.CreateCommand();
            getacount.CommandText = "SELECT COUNT(*) as acount FROM admin";
            getacount.CommandType = CommandType.Text;
            OracleDataReader acount = getacount.ExecuteReader();


            DataTable empDTa = new DataTable();
            empDTa.Load(acount);

            con.Close();
            if (empDTa.Rows.Count > 0)
            {
                DataRow row = empDTa.Rows[0];

                label8.Text = row["acount"].ToString();

            }
            con.Open();
            OracleCommand getdcount = con.CreateCommand();
            getdcount.CommandText = "SELECT COUNT(*) as dcount FROM doctor";
            getdcount.CommandType = CommandType.Text;
            OracleDataReader dcount = getdcount.ExecuteReader();


            DataTable empDTd = new DataTable();
            empDTd.Load(dcount);

            con.Close();
            if (empDTd.Rows.Count > 0)
            {
                DataRow row = empDTd.Rows[0];

                label11.Text = row["dcount"].ToString();

            }
            con.Open();
            OracleCommand getappcount = con.CreateCommand();
            getappcount.CommandText = "SELECT COUNT(*) as appcount FROM appointment";
            getappcount.CommandType = CommandType.Text;
            OracleDataReader appcount = getappcount.ExecuteReader();


            DataTable empDTapp = new DataTable();
            empDTapp.Load(appcount);

            con.Close();
            if (empDTapp.Rows.Count > 0)
            {
                DataRow row = empDTapp.Rows[0];

                label17.Text = row["appcount"].ToString();

            }
            con.Open();
            OracleCommand getecount = con.CreateCommand();
            getecount.CommandText = "SELECT COUNT(*) as ecount FROM employees";
            getecount.CommandType = CommandType.Text;
            OracleDataReader ecount = getecount.ExecuteReader();


            DataTable empDTe = new DataTable();
            empDTe.Load(ecount);

            con.Close();
            if (empDTe.Rows.Count > 0)
            {
                DataRow row = empDTe.Rows[0];

                label20.Text = row["ecount"].ToString();

            }
            con.Open();
            OracleCommand getrcount = con.CreateCommand();
            getrcount.CommandText = "SELECT COUNT(*) as rcount FROM RECEPTIONIST";
            getrcount.CommandType = CommandType.Text;
            OracleDataReader rcount = getrcount.ExecuteReader();


            DataTable empDTr = new DataTable();
            empDTr.Load(rcount);

            con.Close();
            if (empDTr.Rows.Count > 0)
            {
                DataRow row = empDTr.Rows[0];

                label14.Text = row["rcount"].ToString();

            }

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            adminmainmenu from = new adminmainmenu();
            from.Show();
            this.Hide();
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }
    }
}
