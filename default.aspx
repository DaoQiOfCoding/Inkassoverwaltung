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
                <telerik:AjaxSetting AjaxControlID="RadGridNatuerlichePersonen">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="RadGridNatuerlichePersonen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="RadGridJuristischePersonen">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="RadGridJuristischePersonen"/>    
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
       
        <telerik:RadTabStrip ID="RadTabStrip1" runat="server" RenderMode="Lightweight" MultiPageID="RadMultiPage1">
            <Tabs>
                <telerik:RadTab Text="Natürliche Personen" PageViewID="RadPageViewNatuerlichePersonen" Selected="True" />
                <telerik:RadTab Text="Juristische Personen" PageViewID="RadPageViewJuristischePersonen" />
            </Tabs>
        </telerik:RadTabStrip>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" Skin="MetroTouch">

        </telerik:RadAjaxLoadingPanel>


        <!-- Natürliche Person Grid / Page --> 

       <telerik:RadMultiPage ID="RadMultiPage1" runat="server"  >

           <telerik:RadPageView ID="RadPageViewNatuerlichePersonen" runat="server">
           
            <telerik:RadGrid ID="RadGridNatuerlichePersonen" RenderMode="Lightweight" runat="server" AutoGenerateColumns="False" OnNeedDataSource="RadGridNatuerlichePersonen_NeedDataSource">
                <MasterTableView DataKeyNames="id">
                    <Columns>
                        <telerik:GridBoundColumn DataField="vorname" HeaderText="Vorname"/>
                        <telerik:GridBoundColumn DataField="nachname" HeaderText="Nachname"/>
                        <telerik:GridBoundColumn DataField="geburtsdatum" HeaderText="Geburtsdatum"/> 
                        <telerik:GridBoundColumn DataField="titel" HeaderText="Titel" />   <!-- Titel muss aufgelöst werden , da es sich um eine Fremdschlüsselbeziehung handelt -->
                        <telerik:GridBoundColumn DataField="email" HeaderText="Email" />
                        <telerik:GridBoundColumn DataField="telefonnummer" HeaderText="Telefonnummer" />
                        <telerik:GridBoundColumn DataField="hausnummer" HeaderText="Hausnummer" />
                        <telerik:GridBoundColumn DataField="strasse" HeaderText="Strasse" />
                        <telerik:GridBoundColumn DataField="plz" HeaderText="Plz" />
                        <telerik:GridBoundColumn DataField="ort" HeaderText="Ort" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>

           </telerik:RadPageView>


  <!-- Juristischen Person Grid / Page -->

       <telerik:RadPageView ID="RadPageViewJuristischePersonen" runat="server">

        <telerik:RadGrid ID="RadGridJuristischePersonen" RenderMode="Lightweight" runat="server" AutoGenerateColumns="False" OnNeedDataSource="RadGridJuristischePersonen_NeedDataSource">
          <MasterTableView DataKeyNames="id">
        <Columns>
            <telerik:GridBoundColumn DataField="vorname" HeaderText="Bezeichnung"/>  <!-- Bei juristischen Personen wird der Vorname als Bezeichnung verwendet -->
            <telerik:GridBoundColumn DataField="geburtsdatum" HeaderText="Gruendungsdatum"/>   <!-- Bei juristischen Personen wird das Geburtsdatum als Gründungsdatum verwendet -->
            <telerik:GridBoundColumn DataField="email" HeaderText="Email" />
            <telerik:GridBoundColumn DataField="telefonnummer" HeaderText="Telefonnummer" />
            <telerik:GridBoundColumn DataField="hausnummer" HeaderText="Hausnummer" />
            <telerik:GridBoundColumn DataField="strasse" HeaderText="Strasse" />
            <telerik:GridBoundColumn DataField="plz" HeaderText="Plz" />
            <telerik:GridBoundColumn DataField="ort" HeaderText="Ort" />
            <telerik:GridBoundColumn DataField="umsatzsteuerId" HeaderText="UstId" />  <!-- Bei juristischen Personen wird die UstId angezeigt -->
            <telerik:GridBoundColumn DataField="handelsregisternr" HeaderText="Handelsregisternummer" />  <!-- Bei juristischen Personen wird die Handelsregisternummer angezeigt -->
            <telerik:GridBoundColumn DataField="juristischeform" HeaderText="Juristische Personenart" />  <!-- Bei juristischen Personen wird die juristische Personenart angezeigt -->
        </Columns>
        </MasterTableView>
       </telerik:RadGrid>
     </telerik:RadPageView>
    </telerik:RadMultiPage>
      


    </form>
</body>
</html>
