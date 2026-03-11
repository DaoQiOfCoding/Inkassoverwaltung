<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="Inkassoverwaltung._default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <telerik:RadCodeBlock runat="server" ID="RadCodeBlock1">



        </telerik:RadCodeBlock>

         <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
         </telerik:RadScriptManager>

        <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" DefaultLoadingPanelID="RadAjaxLoadingPanel1" EnableAjax="true">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="RadGridPersonen">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="RadGridPersonen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
       
        <telerik:RadTabStrip ID="RadTabStrip1" runat="server" RenderMode="Lightweight" MultiPageID="RadMultiPage1">
            <Tabs>
                <telerik:RadTab Text="Personen" PageViewID="RadPageViewPersonen" Selected="True" />
            </Tabs>
        </telerik:RadTabStrip>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" Skin="MetroTouch">

        </telerik:RadAjaxLoadingPanel>


        <!-- Natürliche Person Grid / Page --> 

       <telerik:RadMultiPage ID="RadMultiPage1" runat="server"  >

           <telerik:RadPageView ID="RadPagePersonen" runat="server">
           
            <telerik:RadGrid ID="RadGridPersonen" RenderMode="Lightweight" runat="server" AllowFilteringByColumn="true" AllowPaging="true" AllowSorting="true" AutoGenerateColumns="False" OnNeedDataSource="RadGridPersonen_NeedDataSource">
                <ClientSettings AllowKeyboardNavigation="true">
                    <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                     <Selecting AllowRowSelect="true" />
                </ClientSettings>
                <MasterTableView DataKeyNames="id">
                    <Columns>
                        <telerik:GridBoundColumn DataField="name" UniqueName="name" HeaderText="Name" DataType="System.String"/>
                        <telerik:GridBoundColumn DataField="nachname" UniqueName="nachname" HeaderText="Nachname" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="geburtsdatum" UniqueName="geburtsdatum" HeaderText="Geburtsdatum" DataType="System.DateTime"/> 
                        <telerik:GridBoundColumn DataField="titel" UniqueName="titel" HeaderText="Titel" DataType="System.String" />   <!-- Titel muss aufgelöst werden , da es sich um eine Fremdschlüsselbeziehung handelt -->
                        <telerik:GridBoundColumn DataField="email" UniqueName="email" HeaderText="Email" DataType="System.String"/>
                        <telerik:GridBoundColumn DataField="telefonnummer" UniqueName="telefonnummer" HeaderText="Telefonnummer" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="hausnummer" UniqueName="hausnummer" HeaderText="Hausnummer" DataType="System.String"/>
                        <telerik:GridBoundColumn DataField="strasse" UniqueName="strasse" HeaderText="Strasse" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="plz"  UniqueName="plz" HeaderText="Plz" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="ort" UniqueName="ort" HeaderText="Ort" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="umsatzsteuerId" UniqueName="umsatzsteuerId" HeaderText="UmsatzsteuerId" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="juristischeform" UniqueName="juristischeform" HeaderText="Juristische Form" DataType="System.String"/>
                        <telerik:GridBoundColumn DataField="handelsregisternr" UniqueName="handelsregisternr" HeaderText="HandelsregisterNr" DataType="System.String" />
                        <telerik:GridCheckBoxColumn DataField="IstJurPerson" UniqueName="IstJurPerson" HeaderText="Juristische Person ?" DataType="System.Boolean" /> 
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>

           </telerik:RadPageView>

       
    </telerik:RadMultiPage>
      


    </form>
</body>
</html>
