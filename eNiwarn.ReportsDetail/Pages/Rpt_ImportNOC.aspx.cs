using Microsoft.Reporting.WebForms;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace eNiwarn.ReportsDetail
{
    public partial class _Rpt_ImportNOC : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropdowns();
                LoadReport();
            }
        }
        private void BindDropdowns(int? stateCode = null)
        {
            string connStr = ConfigurationManager.ConnectionStrings["eNiwarnServerConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetNOCReportDropdowns", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

               
                cmd.Parameters.AddWithValue("@StateCode",
                    stateCode == null ? (object)DBNull.Value : stateCode);

                conn.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                   
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        ddlState.DataSource = ds.Tables[0];
                        ddlState.DataTextField = "StateName";
                        ddlState.DataValueField = "StateCode";
                        ddlState.DataBind();
                    }
                    ddlState.Items.Insert(0, new ListItem("--All State--", "0"));

                   
                    if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        ddlDistrict.DataSource = ds.Tables[1];
                        ddlDistrict.DataTextField = "DistrictName";
                        ddlDistrict.DataValueField = "DistrictCode";
                        ddlDistrict.DataBind();
                    }
                    ddlDistrict.Items.Insert(0, new ListItem("--All District--", "0"));
                }
            }
        }
        private void LoadReport()
        {
            DataTable dt = GetReportData();

            ReportViewer1.ProcessingMode = ProcessingMode.Local;
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Reports/ImportNOC.rdlc");
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", dt));
            ReportViewer1.LocalReport.Refresh();
        }
        private DataTable GetReportData()
        {
            DataTable dt = new DataTable();
            string connStr = ConfigurationManager.ConnectionStrings["eNiwarnServerConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("Rpt_Import_NOC_Bhuneer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;               
                //cmd.Parameters.AddWithValue("@ApplicationNumber", string.IsNullOrEmpty(txtAppNo.Text) ? (object)DBNull.Value : txtAppNo.Text);
                //cmd.Parameters.AddWithValue("@StateCode", string.IsNullOrEmpty(ddlState.SelectedValue) ? (object)DBNull.Value : ddlState.SelectedValue);
                //cmd.Parameters.AddWithValue("@DistrictCode", string.IsNullOrEmpty(ddlDistrict.SelectedValue) ? (object)DBNull.Value : ddlDistrict.SelectedValue);
                //  cmd.Parameters.AddWithValue("@AppStatusDesc", string.IsNullOrEmpty(ddlStatus.SelectedValue) ? (object)DBNull.Value : ddlStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@StateCode",
                ddlState.SelectedValue == "0" ? (object)DBNull.Value : ddlState.SelectedValue);
                cmd.Parameters.AddWithValue("@DistrictCode",
                ddlDistrict.SelectedValue == "0" ? (object)DBNull.Value : ddlDistrict.SelectedValue);


                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadReport();
        }
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlState.SelectedValue == "0")
            {
                
                BindDropdowns(null);
            }
            else
            {
                
                BindDropdowns(Convert.ToInt32(ddlState.SelectedValue));
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            //txtAppNo.Text = "";
            //ddlAppType.SelectedIndex = 0;
            ddlState.SelectedIndex = 0;
            ddlDistrict.SelectedIndex = 0;
            LoadReport();
        }
    }
}
