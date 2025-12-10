<%@ Page Title=""
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="Rpt_QuarterWiseApplicationSummary.aspx.cs"
    Inherits="eNiwarn.ReportsDetail._Rpt_QuarterWiseApplicationSummary" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91"
    Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Application Summary</title>
    <meta charset="utf-8" />
   <%--<link href="https://code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css" rel="stylesheet" />
   <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
   <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js"></script>--%>
   
     <link href="<%= ResolveUrl("~/Scripts/jquery-ui.css") %>" rel="stylesheet" />
     <script src="<%= ResolveUrl("~/Scripts/jquery-3.6.0.min.js") %>"></script>
     <script src="<%= ResolveUrl("~/Scripts/jquery-ui.min.js") %>"></script>


    <script type="text/javascript">
        $(document).ready(function () {

            $(".datepicker").datepicker({
                dateFormat: "dd/mm/yy",
                changeMonth: true,
                changeYear: true
            });
            ClearDatePickers();
        });
       <%-- function ClearDatePickers() {
            $("#<%= txtFromDate.ClientID %>").val("").datepicker("setDate", null);
            $("#<%= txtToDate.ClientID %>").val("").datepicker("setDate", null);
            return true;
        }--%>

</script>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f8f9fa;
            margin: 0;
            padding: 20px;
        }

        .filter-panel {
            background: #ffffff;
            padding: 15px;
            border-radius: 6px;
            box-shadow: 0 0 8px rgba(0,0,0,0.1);
            margin-bottom: 15px;
        }

            .filter-panel table {
                width: 100%;
            }

        .report-container {
            width: 100%;
            max-width: 1800px;
            height: 85vh;
            border: 1px solid #ccc;
            background-color: #fff;
            padding: 10px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
            margin: 0 auto;
        }

        .report-scroll {
            width: 100%;
            height: 100%;
            overflow-x: auto;
            overflow-y: auto;
        }

        .btn {
            padding: 8px 14px;
            margin-right: 6px;
        }

        .btn-primary {
            background: #007bff;
            color: white;
            border: none;
            border-radius: 4px;
        }

        .btn-secondary {
            background: #6c757d;
            color: white;
            border: none;
            border-radius: 4px;
        }

        .textbox {
            padding: 6px;
            width: 160px;
        }

        .header-title {
            text-align: center;
            background: #eef6ff;
            padding: 15px 0;
            border-radius: 8px;
            border: 1px solid #d6e4f0;
        }

            .header-title h1 {
                color: #2c3e50;
                font-size: 24px;
                font-weight: 600;
                margin: 0;
                letter-spacing: 1px;
            }

        .row-gap {
            height: 15px;
        }
    </style>  

</head>
<body>

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="filter-panel">
            <table>
                <tr>
                    <td colspan="8" class="header-title">
                        <h1>Application Summary </h1>
                    </td>
                </tr>
                <tr class="row-gap">
                    <td></td>
                </tr>
                <tr>
                    <td>Report Type:</td>
                    <td>
                        <asp:DropDownList ID="ddlQueryType" runat="server" CssClass="textbox">
                            <asp:ListItem Value="Region_Wise">Region Wise</asp:ListItem>
                            <asp:ListItem Value="Region_HQ_Wise">Region & HQ Wise</asp:ListItem>
                            <asp:ListItem Value="State_Wise">State Wise</asp:ListItem>
                            <asp:ListItem Value="State_HQ_Wise">State & HQ Wise</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>From Date:</td>
                    <td>
                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="textbox datepicker"></asp:TextBox>
                    </td>

                    <td>To Date:</td>
                    <td>
                        <asp:TextBox ID="txtToDate" runat="server" CssClass="textbox datepicker"></asp:TextBox>
                    </td>
                    <td>
                        <asp:Button ID="btnView" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnView_Click" />
                        <asp:Button ID="btnClear" runat="server"
                            Text="Clear"
                            CssClass="btn btn-secondary"
                            OnClick="btnClear_Click"
                            OnClientClick="ClearDatePickers();" />
                    </td>
                </tr>
            </table>
        </div>
        <div class="report-container">
            <div class="report-scroll">
                <rsweb:ReportViewer
                    ID="ReportViewer1"
                    runat="server"
                    Width="2000px"
                    Height="100%"
                    AsyncRendering="false"
                    SizeToReportContent="true"
                    ShowToolBar="true"
                    ShowParameterPrompts="false">
                </rsweb:ReportViewer>
            </div>
        </div>
    </form>
</body>
</html>
