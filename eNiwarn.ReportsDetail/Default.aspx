<%@ Page Title="SSRS Report Dashboard"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="eNiwarn.ReportsDetail._Default" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91"
    Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Application Detail</title>
    <meta charset="utf-8" />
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
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="filter-panel">
            <table>
                <tr>
                    <td>Application Number:</td>
                    <td><asp:TextBox ID="txtAppNo" runat="server" CssClass="form-control" /></td>

                    <td>Application Type:</td>
                    <td><asp:DropDownList ID="ddlAppType" runat="server" /></td>

                    <td>Purpose:</td>
                    <td><asp:DropDownList ID="ddlPurpose" runat="server" /></td>

                    <td>Status:</td>
                    <td><asp:DropDownList ID="ddlStatus" runat="server" /></td>

                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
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
