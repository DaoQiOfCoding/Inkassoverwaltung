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
                <telerik:RadTab Text="Personen" PageViewID="RadPagePersonen" Selected="True" />
            </Tabs>
        </telerik:RadTabStrip>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" Skin="MetroTouch">

        </telerik:RadAjaxLoadingPanel>


        <!--Personen Grid / Page --> 

       <telerik:RadMultiPage ID="RadMultiPage1" runat="server"  >

           <telerik:RadPageView ID="RadPagePersonen" runat="server">
           
            <telerik:RadGrid ID="RadGridPersonen" RenderMode="Lightweight" runat="server" ItemDataBound="RadGridPersonen_ItemDataBound" OnUpdateCommand="RadGridPersonen_UpdateCommand" AllowFilteringByColumn="true" AllowPaging="true" AllowSorting="true" AutoGenerateColumns="False" OnNeedDataSource="RadGridPersonen_NeedDataSource">
                <ClientSettings AllowKeyboardNavigation="true">
                    <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                    <Selecting AllowRowSelect="true" />
            
                </ClientSettings>
                <MasterTableView DataKeyNames="id">
                    <Columns>
                        <telerik:GridEditCommandColumn UniqueName="EditCommandColumn" ButtonType="ImageButton" EditText="Edit" CancelText="Cancel" UpdateText="Update" />
                        <telerik:GridBoundColumn DataField="nachname" UniqueName="name" HeaderText="Name" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="vorname" UniqueName="vorname" HeaderText="Vorname" DataType="System.String" />
                        <telerik:GridDropDownColumn DataField="titel" UniqueName="titel" HeaderText="Titel" DataType="System.String" ListValueField="Value" ListTextField="Text"/>
                        <telerik:GridBoundColumn DataField="telefonnummer" UniqueName="telefonnummer" HeaderText="Telefonnummer" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="email" UniqueName="email" HeaderText="E-Mail" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="hausnummer" UniqueName="hausnummer" HeaderText="Hausnummer" DataType="System.String"/>
                        <telerik:GridBoundColumn DataField="strasse" UniqueName="strasse" HeaderText="Strasse" DataType="System.String" />
                        <telerik:GridDateTimeColumn DataField="geburtsdatum" UniqueName="geburtsdatum" PickerType="DatePicker" HeaderText="Geburtsdatum oder Gruendungsdatum" DataType="System.DateTime" MinDate="1900-01-01" MaxDate="2100-12-31" />
                        <telerik:GridBoundColumn DataField="plz" UniqueName="plz" HeaderText="Plz" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="ort" UniqueName="ort" HeaderText="Ort" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="umsatzsteuerId" UniqueName="umsatzsteuerId" HeaderText="UmsatzsteuerId" DataType="System.String" />
                        <telerik:GridDropDownColumn DataField="juristischeform" UniqueName="juristischeform" HeaderText="Juristische Form" DataType="System.String" ListTextField="Text" ListValueField="Value"/>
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
