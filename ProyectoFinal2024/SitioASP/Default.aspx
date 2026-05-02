<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<%@ Register assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style2 {
            text-align: center;
            font-family: calib;
        }
        .auto-style3 {
            text-align: center;
            font-family: calib;
        }
        .auto-style4 {
            width: 60%;
            height: 94px;
        }
        .auto-style5 {
            width: 339px;
            text-align: right;
            font-family: Calibri;
        }
        .auto-style7 {
            text-align: center;
            font-family: cal;
        }
        .auto-style8 {
            width: 339px;
            text-align: right;
            font-family: Calibri;
            height: 29px;
        }
        .auto-style9 {
            height: 29px;
            width: 491px;
            text-align: left;
        }
        .auto-style10 {
            width: 491px;
            text-align: left;
        }
        .auto-style12 {
            font-weight: normal;
        }
        .auto-style13 {
            text-decoration: underline;
        }
        .auto-style14 {
            width: 100%;
            margin-right: 0px;
        }
        .auto-style15 {
            width: 564px;
            text-align: left;
        }
        .auto-style16 {
            width: 544px;
            text-align: right;
            font-family: Calibri;
        }
        .auto-style17 {
            width: 544px;
            text-align: right;
            height: 26px;
            font-family: Calibri;
        }
        .auto-style18 {
            width: 564px;
            height: 26px;
            text-align: left;
        }
        .auto-style19 {
            margin-right: 0px;
            font-family: Calibri;
        }
        .auto-style20 {
            font-family: Calibri;
        }
        .auto-style21 {
            width: 544px;
            text-align: right;
            font-family: Calibri;
            height: 28px;
        }
        .auto-style22 {
            width: 564px;
            text-align: left;
            height: 28px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="auto-style2">
            <div>
                <div class="auto-style3">
                    <br class="auto-style20" />
                    <strong class="auto-style12"><span class="auto-style20">PROYECTO FINAL 2024</span></strong></div>
                <hr />
                <table align="center" class="auto-style4">
                    <tr>
                        <td class="auto-style5">Buscar Artículos por nombre:</td>
                        <td class="auto-style10">
                            <asp:TextBox ID="txtBuscadorNom" runat="server" CssClass="auto-style20" Width="250px"></asp:TextBox>
                            <span class="auto-style20">&nbsp; </span>
                            <asp:Button ID="btnFiltrar" runat="server" BackColor="#0099CC" CssClass="auto-style20" Font-Bold="True" ForeColor="Black" Height="26px" Text="Filtrar" OnClick="btnFiltrar_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style8">Elegir categoria a filtrar:</td>
                        <td class="auto-style9">
                            <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="auto-style20" Height="20px" Width="200px">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style7" colspan="2">
                            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar Filtros" CssClass="auto-style19" OnClick="btnLimpiar_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style7" colspan="2">
                            <asp:Label ID="lblError" runat="server" CssClass="auto-style20" ForeColor="#FF6666"></asp:Label>
                        </td>
                    </tr>
                </table>
                <br class="auto-style20" />
            </div>
            <asp:GridView ID="gvArticulos" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="5" CssClass="auto-style20" ForeColor="#333333" GridLines="None" HorizontalAlign="Center" OnPageIndexChanging="gvArticulos_PageIndexChanging" OnSelectedIndexChanged="gvArticulos_SelectedIndexChanged" Width="756px" PageSize="8">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    <asp:BoundField DataField="codigoArt" HeaderText="Codigo" />
                    <asp:BoundField DataField="nombreArt" HeaderText="Nombre" />
                    <asp:BoundField DataField="fechaVenc.Date" HeaderText="Fecha vencimiento" />
                    <asp:CommandField ShowSelectButton="True" />
                </Columns>
                <EditRowStyle BackColor="#999999" />
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
            </asp:GridView>
                <hr />
                <div class="auto-style3">
                    <span class="auto-style13"><span class="auto-style20">Seleccione un Artículo para consultar sus datos:</span><br class="auto-style20" />
                    </span>
                    <table align="center" class="auto-style14">
                        <tr>
                            <td class="auto-style21">Código:</td>
                            <td class="auto-style22">
                                <asp:Label ID="lblCodigo" runat="server" CssClass="auto-style20"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style17">Nombre:</td>
                            <td class="auto-style18">
                                <asp:Label ID="lblNombre" runat="server" CssClass="auto-style20"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style16">Precio:</td>
                            <td class="auto-style15">
                                <asp:Label ID="lblPrecio" runat="server" CssClass="auto-style20"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style16">Tipo de presentación:</td>
                            <td class="auto-style15">
                                <asp:Label ID="lblTipo" runat="server" CssClass="auto-style20"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style16">Tamaño:</td>
                            <td class="auto-style15">
                                <asp:Label ID="lblTamaño" runat="server" CssClass="auto-style20"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style16">Fecha de vencimiento:</td>
                            <td class="auto-style15">
                                <asp:Label ID="lblFecha" runat="server" CssClass="auto-style20"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style16">Categoría:</td>
                            <td class="auto-style15">
                                <asp:Label ID="lblCategoría" runat="server" CssClass="auto-style20"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style16">Cantidad de ventas:</td>
                            <td class="auto-style15">
                                <asp:Label ID="lblCantVentas" runat="server" CssClass="auto-style20"></asp:Label>
                            </td>
                        </tr>
                    </table>
            </div>
        </div>
    </form>
    <p class="auto-style20">
        &nbsp;</p>
</body>
</html>
