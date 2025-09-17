<%@ Page Title="" Language="C#" MasterPageFile="~/account/login.Master" AutoEventWireup="true" CodeBehind="Forget.aspx.cs" Inherits="WebApplicationImpora2222025.account.Forget" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div id="success_message" runat="server" role="alert" class="alert alert-success padding-40" visible="false">
        <button type="button" class="close" data-dismiss="alert" aria-label="Close">
            <span aria-hidden="true">&times;</span>
        </button>
        <strong>موفق!</strong>
        <asp:Label ID="success_Label" runat="server" Text=""></asp:Label>
        <br />

    </div>

    <div id="warning_message" runat="server" class="alert alert-warning padding-40" visible="false">
        <button type="button" class="close" data-dismiss="alert" aria-label="Close">
            <span aria-hidden="true">&times;</span>
        </button>
        <strong>توجه!</strong>
        <asp:Label ID="warning_Label" runat="server" Text=""></asp:Label>



    </div>
    <asp:Panel ID="Panel1" runat="server">
        <div class="login" id="register_panel" runat="server">
            <div class="row">
                <div class="main-login col-xs-10 col-xs-offset-1 col-sm-8 col-sm-offset-2 col-md-4 col-md-offset-4">
                    <div class="box-login ">
                        <fieldset>

                            <div style="font-size: 100%;" dir="rtl">
                                <div>
                                    <div class="text-center">فراموشی رمز عبور </div>
                                </div>
                                
                               
                                <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label3" runat="server" AssociatedControlID="mobile_number1">شماره تلفن همراه<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <em>شماره تلفن همراه با اعداد انگلیسی وارد شود</em>
                                        <asp:TextBox ID="mobile_number1" runat="server" CssClass="form-control" MaxLength="11" TextMode="Phone"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate="mobile_number1" CssClass="btn-block" ErrorMessage="شماره تلفن همراه لازم است" ForeColor="Red" ToolTip="شماره تلفن همراه لازم است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>
                              
                            </div>
                        

                            <div>
                                <div style="color: Red;">
                                    <asp:Literal ID="Literal1" runat="server" EnableViewState="False"></asp:Literal>
                                </div>
                            </div>

                            <div>
                                 <p id="demo"></p>
                                <asp:Button  ID="Button2" runat="server" Text="ارسال کد تایید" CssClass="col-md-2 btn btn-success btn-lg btn-block" OnClick="Button2_Click" ValidationGroup="CreateUserWizard1" />
                            </div>
                        </fieldset>
                    </div>


                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="Panel2" runat="server">

        <div class="login" id="Div1" runat="server">
            <div class="row">
                <div class="main-login col-xs-10 col-xs-offset-1 col-sm-8 col-sm-offset-2 col-md-4 col-md-offset-4">
                    <div class="box-login ">
                        <fieldset>

                            <div style="font-size: 100%;" dir="rtl">
                                <div>
                                    <div class="text-center">کد تایید </div>
                                </div>

                                <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label1" runat="server" >کد تایید<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <em style="font-size: small">کد تایید ارسالی به تلفن همراه خود را وارد نمایید</em>
                                    <div>
                                        <asp:TextBox ID="txt_code" runat="server" CssClass="form-control" ReadOnly="False" MaxLength="4" TextMode="Number"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_code" CssClass="btn-block" ErrorMessage="کد تایید لازم است" ForeColor="Red" ToolTip="" ValidationGroup="CreateUserWizard2">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div>
                                    <asp:Label ID="lbl_code" runat="server" Text="" Visible="false"></asp:Label>
                                    <asp:Button ID="Button3" runat="server" Text="ارسال" CssClass="col-md-2 btn btn-success btn-lg btn-block" ValidationGroup="CreateUserWizard2" OnClick="Button3_Click" />
                                </div>
                            </div>
                        </fieldset>
                    </div>
                </div>
            </div>
        </div>

    </asp:Panel>
    <asp:Panel ID="Panel3" runat="server">


        <div class="login" id="Div2" runat="server">
            <div class="row">
                <div class="main-login col-xs-10 col-xs-offset-1 col-sm-8 col-sm-offset-2 col-md-4 col-md-offset-4">
                    <div class="box-login ">
                        <fieldset>

                            <div style="font-size: 100%;" dir="rtl">
                                <div>
                                    <div class="text-center">تعیین رمز عبور </div>
                                </div>




                                <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label4" runat="server" AssociatedControlID="Password">رمز عبور<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="Password" runat="server" TextMode="Password" CssClass="form-control" ControlToValidate="Password" MaxLength="50"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate="Password" CssClass="btn-block" ErrorMessage="رمز عبور مورد نياز است" ForeColor="Red" ToolTip="رمز عبور مورد نياز است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label5" runat="server" AssociatedControlID="ConfirmPassword">تکرار رمز عبور<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="ConfirmPassword" runat="server" TextMode="Password" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ControlToValidate="ConfirmPassword" CssClass="btn-block" ErrorMessage="تکرار رمز عبور مورد نياز است" ForeColor="Red" ToolTip="تکرار رمز عبور مورد نياز است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>





                                <div>

                                    <asp:Button ID="Button4" runat="server" Text="ثبت" CssClass="col-md-2 btn btn-success btn-lg btn-block" ValidationGroup="CreateUserWizard2" OnClick="Button4_Click" />
                                </div>
                            </div>
                        </fieldset>
                    </div>
                </div>
            </div>
        </div>


    </asp:Panel>

</asp:Content>