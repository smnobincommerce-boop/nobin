<%@ Page Title="" Language="C#" MasterPageFile="~/account/login.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebApplicationImpora2222025.account.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label1" runat="server" Text="" Visible="False"></asp:Label>
    <div class="login">
        <div class="row">
            <div class="main-login col-xs-10 col-xs-offset-1 col-sm-8 col-sm-offset-2 col-md-4 col-md-offset-4">
                <div class="box-login ">
                    <fieldset>
                        <div style="font-size: large">
                            <div style="font-size: large">
                                <div>
                                    <div>
                                        <div>
                                            <div class="text-center">
                                                <div class="login-wrap login-img" style="font-weight: bold; width: 100%;"><span style="font-size: large">سامانه نوبین</span>&nbsp;&nbsp;<span class="ti-lock" style="font-size: large"></span></div>
                                            </div>
                                            <div>
                                                <div style="border-color: Red;" dir="rtl">
                                                    <asp:Label runat="server" AssociatedControlID="UserName" ID="UserNameLabel" Font-Size="Large">شماره تلفن</asp:Label>
                                                </div>
                                            </div>
                                            <div>
                                                <div>
                                                    <asp:TextBox runat="server" CssClass="form-control" ID="UserName"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="UserName" ErrorMessage=".لطفا شماره تلفن را وارد نماييد" ValidationGroup="Login1" BorderColor="#FF99CC" BorderStyle="Solid" ToolTip=".لطفا شماره تلفن را وارد نماييد" ID="UserNameRequired"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div>
                                                <div style="border-color: Red;" dir="rtl">
                                                    <asp:Label runat="server" AssociatedControlID="Password" ID="PasswordLabel" Font-Size="Large">کلمه عبور</asp:Label>
                                                </div>
                                            </div>
                                            <div>
                                                <div>
                                                    <asp:TextBox runat="server" TextMode="Password" CssClass="form-control" ID="Password"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="Password" ErrorMessage="لطفا پسورد را وارد کنيد" ValidationGroup="Login1" BorderColor="#FF99CC" BorderStyle="Solid" ToolTip="لطفا پسورد را وارد کنيد" ID="PasswordRequired"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class=" form-group " dir="rtl">
                                                    <div class="col-md-12">
                                                        <label>حاصل عبارت داخل تصویر را وارد نمایید.</label>
                                                    </div>
                                                    <asp:ScriptManager ID="ScriptManager1"
                                                        runat="server" />
                                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                        <ContentTemplate>
                                                            <div class="col-md-6">
                                                                <asp:Image ID="Image1_captcha" runat="server" />
                                                                <asp:ImageButton ID="ImageButton1_refresh" runat="server" ImageUrl="../img/refresh_img.png" OnClick="ImageButton1_refresh_Click" Height="20" ImageAlign="Middle" />
                                                            </div>
                                                            <div class="col-md-6">
                                                                <asp:TextBox ID="TextBox_captcha" runat="server" TextMode="Number" CssClass=" no-border form-group"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ErrorMessage="Please enter the text." ForeColor="Red" ControlToValidate="TextBox_captcha" ValidationGroup="CreateUserWizard1" Display="Dynamic"></asp:RequiredFieldValidator>
                                                                <asp:Label ID="txt_captcha" runat="server" Text="" Visible="False"></asp:Label>

                                                            </div>
                                                            <asp:Label ID="Label_captcha" runat="server" Text="" Visible="false" ForeColor="Red"></asp:Label>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div>
                                                <div style="color: Red;">
                                                    <asp:Literal runat="server" ID="FailureText" EnableViewState="False"></asp:Literal>
                                                </div>
                                            </div>
                                            <div>
                                                <div>
                                                    <asp:Label ID="Label2" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                                                    <asp:Button runat="server" Text="ورود" ValidationGroup="Login1" CssClass="btn btn-primary btn-lg btn-block" OnClick="LoginButton_Click" ID="LoginButton"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="pull-right">
                                    <span class="text-justify">
                                        <a href="forget.aspx" dir="rtl" style="font-size: medium">کلمه عبور را فراموش کرده ام؟</a>
                                    </span>
                                </div>
                                &nbsp;
                            </div>
                        </div>
                        <div class=" padding-30">
                        </div>
                        <div>
                            <div>
                                <asp:Button ID="Button1" runat="server" Text="ثبت نام" CssClass="col-md-2 btn btn-info btn-lg btn-block" PostBackUrl="~/account/regisration.aspx" />
                            </div>
                        </div>
                    </fieldset>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

