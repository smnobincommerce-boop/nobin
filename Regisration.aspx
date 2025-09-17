<%@ Page Title="" Language="C#" MasterPageFile="~/account/login.Master" AutoEventWireup="true" CodeBehind="Regisration.aspx.cs" Inherits="WebApplicationImpora2222025.account.Regisration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:Label ID="Lbl_introducer" runat="server" Text="" Visible="false"></asp:Label>



    <%--    <input id="send" type="button" onclick="sendFunction()" value="send" />--%>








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
                                    <div class="text-center">ثبت نام </div>
                                </div>

                                <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label2" runat="server" AssociatedControlID="name">نام و نام خانوادگی<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="name" runat="server" CssClass="form-control" ReadOnly="False" MaxLength="50"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate="name" CssClass="btn-block" ErrorMessage="  نام و نام خانوادگی لازم است" ForeColor="Red" ToolTip="  نام و نام خانوادگی لازم است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                    </div>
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
                           <%--     <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label6" runat="server" AssociatedControlID="name">نوع کاربری<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <asp:RadioButtonList ID="RadioButtonList1" runat="server">

                                            <asp:ListItem Value="1">من یک متخصص در حوزه ساختمان هستم. و میخواهم پروژه دریافت کنم.</asp:ListItem>
                                            <asp:ListItem Value="2">من یک کارفرما/پیمان کار هستم و میخواهم درخواست خدمات تخصصی بدهم.</asp:ListItem>
                                            <asp:ListItem Value="3">من از کارمندان نوبین می باشم.</asp:ListItem>
                                            <asp:ListItem Value="4">من از معرفان نوبین می باشم. </asp:ListItem>
                                        </asp:RadioButtonList>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="RadioButtonList1" CssClass="btn-block" ErrorMessage="  نوع کاربری لازم است" ForeColor="Red" ToolTip="  نوع کاربری لازم است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>--%>
                                <%-- <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label4" runat="server" AssociatedControlID="Password">رمز عبور<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="Password" runat="server"  TextMode="Password" CssClass="form-control" ControlToValidate="Password" MaxLength="50"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate="Password" CssClass="btn-block" ErrorMessage="رمز عبور مورد نياز است"  ForeColor="Red" ToolTip="رمز عبور مورد نياز است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                         </div>
                                </div>--%>
                                <%-- <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label5" runat="server" AssociatedControlID="ConfirmPassword">تکرار رمز عبور<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="ConfirmPassword" runat="server"  TextMode="Password" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ControlToValidate="ConfirmPassword" CssClass="btn-block" ErrorMessage="تکرار رمز عبور مورد نياز است"  ForeColor="Red" ToolTip="تکرار رمز عبور مورد نياز است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>--%>
                                <%-- <div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label7" runat="server" AssociatedControlID="txt_email">ایمیل<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txt_email" runat="server"  CssClass="form-control" MaxLength="50"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_email" CssClass="btn-block" ErrorMessage="ایمیل شما مورد نياز است"  ForeColor="Red" ToolTip="سمت شما در شرکت مورد نياز است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>--%>
                                <%--<div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label6" runat="server" AssociatedControlID="DropDownList1">انتخاب سوال امنیتی<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                         <div>
                                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" >
                                            <asp:ListItem Selected="True"></asp:ListItem>
                                            <asp:ListItem Value="1">نام اولین مدرسه شما چه بود؟</asp:ListItem>
                                            <asp:ListItem Value="2">نام مادربزرگ پدری شما چه بود/هست؟</asp:ListItem>
                                            <asp:ListItem Value="3">نام دوست صمیمی شما چه بود/هست؟</asp:ListItem>
                                            <asp:ListItem Value="3">نام بهترین غذایی که شما دوست دارید؟</asp:ListItem>

                                        </asp:DropDownList>

                                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="DropDownList1" ErrorMessage=".لطفا تعیین نماييد" ValidationGroup="Login1" BorderColor="#FF99CC" BorderStyle="Solid"  ToolTip=".لطفا تعیین نماييد" ID="RequiredFieldValidator2"></asp:RequiredFieldValidator>
                                    </div>      </div>
                                </div>--%>

                                <%--<div>
                                    <div style="" class="text-right">
                                        <asp:Label ID="Label1" runat="server" AssociatedControlID="txt_answer">پاسخ سوال امنیتی<span class="symbol required" dir="rtl"></span></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="txt_answer" runat="server"  CssClass="form-control" MaxLength="50"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_answer" CssClass="btn-block" ErrorMessage="پاسخ مورد نياز است"  ForeColor="Red" ToolTip="سمت شما در شرکت مورد نياز است" ValidationGroup="CreateUserWizard1">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>--%>

                                <%--<div class="form-group">
                                    <div class="row ">
                                        <div class=" form-group">
                                            <div class="row">
                                                <div class="col-sm-12">
                                                    عبارت داخل تصویر را وارد نمایید.
                                                </div>

                                            </div>
                                            <div class="row">
                                                <div class="col-sm-12">
                                                    <asp:Image ID="Image1_captcha" runat="server" />
                                                    <asp:ImageButton ID="ImageButton1_refresh" runat="server" ImageUrl="~/img/refresh_img.png" OnClick="ImageButton1_refresh_Click" Height="20" ImageAlign="Middle" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-12">
                                                     <asp:TextBox ID="TextBox_captcha" runat="server" TextMode="Password" Width="150" CssClass=" form-group" ></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="" ControlToValidate="TextBox_captcha" ValidationGroup="CreateUserWizard1" Display="Dynamic">Please enter the text.</asp:RequiredFieldValidator>
                                                    <asp:Label ID="txt_captcha" runat="server" Text="" Visible="False"></asp:Label>
                                                    <asp:Label ID="Label_captcha" runat="server" Text="" Visible="false" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>
                                           
                                        </div>
                                    </div>
                                </div>--%>

                                <%--<div>
                                    <div>
                                        <div id="dvCaptcha">
                                        </div>
                                        <div class="g-recaptcha" data-sitekey="6Lf300kUAAAAAERp64x6Dw5V1IFf7kgTVzNdVATC"></div>

                                        <asp:RequiredFieldValidator ID="rfvCaptcha" ErrorMessage="Captcha validation is required." ControlToValidate="g-recaptcha"
                                            runat="server" ForeColor="Red" Display="Dynamic" />
                                        <br />
                                        <br />
                                        <asp:Button ID="btnSubmit" Text="Submit" runat="server" />
                                    </div>
                                </div>--%>
                            </div>
                            <%--<div>
                                <div>
                                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="Password" ControlToValidate="ConfirmPassword" CssClass="btn-block" Display="Dynamic" ErrorMessage="رمز عبور و تاييد رمز عبور بايد يکسان باشند"  ForeColor="Red" ValidationGroup="CreateUserWizard1"></asp:CompareValidator>

                                </div>
                            </div>--%>

                            <div>
                                <div style="color: Red;">
                                    <asp:Literal ID="Literal1" runat="server" EnableViewState="False"></asp:Literal>
                                </div>
                            </div>

                            <div>
                                <p id="demo"></p>
                                <asp:Button ID="Button2" runat="server" Text="ارسال کد تایید" CssClass="col-md-2 btn btn-success btn-lg btn-block" OnClick="Button2_Click" ValidationGroup="CreateUserWizard1" />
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
                                        <asp:Label ID="Label1" runat="server" AssociatedControlID="name">کد تایید<span class="symbol required" dir="rtl"></span></asp:Label>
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
                                        <asp:TextBox ID="Password" runat="server" TextMode="Password" CssClass="form-control" MaxLength="50"></asp:TextBox>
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
