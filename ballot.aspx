<%@ Page Language="C#" MasterPageFile="~/ballot.master" AutoEventWireup="true" CodeFile="ballot.aspx.cs"
    Inherits="ballot" ValidateRequest="false" %>

    <asp:Content runat="server" ContentPlaceHolderID="cphmain">
        <style type="text/css">
            .material-placeholder:has(> .ballot-img-col.active) {
                width: 90vw !important;
            }

            .ballot-img-col {
                max-width: 100% !important;
            }

            .ballot-img-col.active {
                max-width: 90vw !important;
                /* width: 90vw !important; */
            }

            [type="checkbox"]+label:before,
            [type="checkbox"]:not(.filled-in)+label:after {
                content: '';
                position: absolute;
                top: 0;
                left: 0;
                width: 30px;
                height: 30px;
                z-index: 0;
                border: 2px solid #5a5a5a;
                border-radius: 1px;
                margin-top: 2px;
                transition: .2s;
            }

            .hide {
                display: none;
            }

            footer {
                position: fixed;
                left: 0px;
                bottom: 0px;
                height: 30px;
                width: 100%;
            }

            a:hover {
                color: white;
            }

            .navbar-fixed{
                width: 50%;
                margin: auto;
            }
            .print-hide{
                width: 50%;
            }

            @media only screen and (max-width: 600px) {
                .navbar-fixed{
                width: 100%;
                margin: auto;
            }
            .print-hide{
                width: 100%;
            }

                #badge {
                    margin-right: -32px;
                }

                h2 {
                    font-size: 22px;
                    margin-left: 7px;
                }

                #address {
                    font-size: 13px;
                    margin-left: 62px;
                    margin-top: -13px;
                }

                #italic {
                    font-size: 10px;
                    margin-left: 62px;
                    margin-top: -26px;
                }

                .utc {
                    font-size: 10px;
                    text-transform: capitalize;
                    font-weight: 600;
                    margin-top: -64px;
                    color: #ffc20a;
                    margin-left: 33px;
                }

                #card {
                    height: auto;
                    width: 100%;
                    margin-left: 0px;
                }

                #card3 {
                    height: auto;
                    width: 100%;
                    margin-left: 0px;
                    margin-top: 20%;
                }

                #card4 {
                    height: auto;
                    width: 100%;
                    margin-left: 0px;
                }

                #card2 {
                    height: auto;
                    width: 100%;
                    margin-left: 0px;
                }

                #left {
                    margin-left: -2px;
                    margin-top: -27px;
                }

                #right {
                    margin-left: 25px;
                }

                #time {
                    font-size: 14px;
                    margin: 2px;
                }

                #orgname {
                    font-size: 23px;
                }

                #tollno {
                    font-size: 14px;
                }

                .card-content {
                    width: 100%;
                    margin: auto;
                    padding: 0 12px;
                }

                .time {
                    display: block;
                }

                .orgname1 {
                    display: block;

                }
            }


            @media only screen and (min-width: 601px) {
                .navbar-fixed{
                width: 100%;
                margin: auto;
            }
            .print-hide{
                width: 100%;
            }
                h2 {
                    font-size: 18px;
                }

                #address {
                    font-size: 16px;
                    margin-left: 55px;
                    margin-top: -13px;
                }

                .row .col.offset-m2 {
                    margin-left: 10.666667%;
                }

                .row .col.m5 {
                    width: 73.666667%;
                }

                #italic {
                    font-size: 11px;
                    margin-left: 50px;
                    margin-top: -26px;
                }

                .utc {
                    font-size: 12px;
                    text-transform: capitalize;
                    font-weight: 600;
                    margin-top: -125px;
                    color: #ffc20a;
                    margin-left: 382px;
                }

                #left {
                    margin-left: -28px;
                    margin-top: -27px;
                }

                #right {
                    margin-left: -31px;
                    margin-top: 18px;
                }

                #card {
                    height: auto;
                    margin-left: 10%;
                    width: 75%;
                }

                #card3 {
                    /* height: auto;
                    margin-left: 26%;
                    width: 48%; */
                    margin-top: 5%;
                }

                #card4 {
                    height: auto;
                    margin-left: 26%;
                    width: 48%;
                }

                #card2 {
                    height: auto;
                    margin-left: 13%;
                    width: 75%;
                }

                #time {
                    font-size: 17px;
                    margin: 2px;
                }

                #orgname {
                    font-size: 25px;
                }

                #tollno {
                    font-size: 17px;
                }

                .card-content {
                    width: 100%;
                    margin: auto;
                    padding: 0px 12px;
                }

                .time {
                    display: block;
                }

                .orgname1 {
                    display: block;

                }
            }


            @media only screen and (min-width: 993px) {
                .navbar-fixed{
                width: 50%;
                margin: auto;
            }
            .print-hide{
                width: 50%;
            }

                h2 {
                    font-size: 22px;
                    margin-top: 31px;
                }

                .row .col.offset-m2 {
                    margin-left: 32.666667%;
                }

                .row .col.m5 {
                    width: 34.666667%;
                }

                #address {
                    font-size: 14px;
                    margin-left: 55px;
                }

                #italic {
                    font-size: 13px;
                    margin-left: 50px;
                }

                .utc {
                    font-size: 11.5px;
                    text-transform: capitalize;
                    font-weight: 600;
                    margin-top: 7px;
                    color: #ffc20a;
                    margin-left: -1px;
                }

                #left {
                    margin-left: 121px;
                    margin-top: -4px;
                }

                #right {
                    margin-left: -50px;
                }

                #card {
                    height: auto;
                    margin-left: 26%;
                    width: 48%;
                }

                #card3 {
                    /* height: auto;
                    margin-left: 26%;
                    width: 48%; */
                    margin-top: 2%;
                }

                #card4 {
                    height: auto;
                    margin-left: 26%;
                    width: 48%;
                }

                #card2 {
                    height: auto;
                    margin-left: 24%;
                    width: 52%;
                }

                #time {
                    font-size: 16px;
                    margin: 2px;
                }

                #orgname {
                    font-size: 27px;
                }

                .orgname1 {
                    display: flex;

                }

                #tollno {
                    font-size: 16px;
                }

                .card-content {
                    width: 50%;
                    margin: auto;
                    padding: 0;
                }

                .time {
                    display: flex;
                }
            }
        </style>
        <%--countdown timmer --%>
            <style>
                #countdown {
                    width: 100%;
                    height: 150px;
                    text-align: center;
                    background: #222;
                    background-image: -webkit-linear-gradient(top, #222, #333, #333, #222);
                    background-image: -moz-linear-gradient(top, #222, #333, #333, #222);
                    background-image: -ms-linear-gradient(top, #222, #333, #333, #222);
                    background-image: -o-linear-gradient(top, #222, #333, #333, #222);
                    border: 1px solid #111;
                    border-radius: 5px;
                    box-shadow: 0px 0px 8px rgba(0, 0, 0, 0.6);
                    /*margin: auto;*/
                    padding: 24px 0;
                    position: relative;
                    top: 0;
                    bottom: 0;
                    left: 0;
                    right: 0;
                }

                #countdown:before {
                    content: "";
                    width: 8px;
                    height: 65px;
                    background: #444;
                    background-image: -webkit-linear-gradient(top, #555, #444, #444, #555);
                    background-image: -moz-linear-gradient(top, #555, #444, #444, #555);
                    background-image: -ms-linear-gradient(top, #555, #444, #444, #555);
                    background-image: -o-linear-gradient(top, #555, #444, #444, #555);
                    border: 1px solid #111;
                    border-top-left-radius: 6px;
                    border-bottom-left-radius: 6px;
                    display: block;
                    position: absolute;
                    top: 48px;
                    left: -10px;
                }

                #countdown:after {
                    content: "";
                    width: 8px;
                    height: 65px;
                    background: #444;
                    background-image: -webkit-linear-gradient(top, #555, #444, #444, #555);
                    background-image: -moz-linear-gradient(top, #555, #444, #444, #555);
                    background-image: -ms-linear-gradient(top, #555, #444, #444, #555);
                    background-image: -o-linear-gradient(top, #555, #444, #444, #555);
                    border: 1px solid #111;
                    border-top-right-radius: 6px;
                    border-bottom-right-radius: 6px;
                    display: block;
                    position: absolute;
                    top: 48px;
                    right: -10px;
                }

                ul#countdown li span {
                    min-width: 60px;
                    max-width: 100%;
                    font: bold 48px 'Droid Sans', Arial, sans-serif;
                    text-align: center;
                    color: #111;
                    background-color: #ddd;
                    background-image: -webkit-linear-gradient(top, #bbb, #eee);
                    background-image: -moz-linear-gradient(top, #bbb, #eee);
                    background-image: -ms-linear-gradient(top, #bbb, #eee);
                    background-image: -o-linear-gradient(top, #bbb, #eee);
                    border-top: 1px solid #fff;
                    border-radius: 3px;
                    box-shadow: 0px 0px 12px rgba(0, 0, 0, 0.7);
                    margin: 0 7px;
                    padding: 18px 0;
                    display: inline-block;
                    position: relative;
                }

                ul#countdown li span:before {
                    content: "";
                    width: 100%;
                    height: 13px;
                    background: #111;
                    display: block;
                    padding: 0 3px;
                    position: absolute;
                    top: 41%;
                    left: -3px;
                    z-index: -1;
                }

                ul#countdown li span:after {
                    content: "";
                    width: 100%;
                    height: 1px;
                    background: #eee;
                    border-top: 1px solid #333;
                    display: block;
                    position: absolute;
                    top: 48%;
                    left: 0;
                }
            </style>
            <style>
                h1 {
                    font-family: Georgia, serif;
                    margin-bottom: 1em;
                }

                h1 {
                    font-size: 2em;
                    line-height: 3em;
                }

                /* ---------- LAYOUT ---------- */

                .container {
                    width: 100%;
                    text-align: center;
                    margin: 0 auto;
                }

                #logo img {
                    margin: 2em 0;
                }

                .timer-area {
                    background: transparent url('../images/timer-area-pattern.png') left top;
                    text-align: center;
                    padding-top: 2em;
                    margin-bottom: 4em;
                }

                .timer-area h1 {
                    color: white;
                }

                #countdown {
                    width: 100%;
                    /*margin-top:10%;*/
                    /*height: 112px;*/
                    text-align: center;
                    background: #222;
                    background-image: -webkit-linear-gradient(top, #222, #333, #333, #222);
                    background-image: -moz-linear-gradient(top, #222, #333, #333, #222);
                    background-image: -ms-linear-gradient(top, #222, #333, #333, #222);
                    background-image: -o-linear-gradient(top, #222, #333, #333, #222);
                    border: 1px solid #111;
                    border-radius: 5px;
                    box-shadow: 0px 0px 8px rgba(0, 0, 0, 0.6);
                    /*margin: auto;*/
                    padding: 24px 0;
                    position: relative;
                    top: 0;
                    bottom: 0;
                    left: 0;
                    right: 0;
                }

                /* ---------- TIMER ---------- */

                ul#countdown li {
                    display: inline-block;
                    /* < !-- background: transparent url('../../../images/timer-piece.png') no-repeat left top;
                    --> */
                    text-align: center;
                }

                ul#countdown li span {
                    font-size: 3em;
                    font-weight: bold;
                    position: relative;
                }

                ul#countdown li span::before {
                    content: '';
                    width: 100%;
                    height: 1px;
                    position: absolute;
                    top: 31px;
                }

                ul#countdown li p.timeRefDays,
                ul#countdown li p.timeRefHours,
                ul#countdown li p.timeRefMinutes,
                ul#countdown li p.timeRefSeconds {
                    margin-top: .8em;
                    color: #FFFFFF;
                    text-transform: uppercase;
                    font-size: 1em;
                }
            </style>
            <style>
                .s3 table {
                    font-family: Montserrat, sans-serif, Arial;
                    font-size: 1rem;
                    text-align: left;
                }

                .s3 th,
                .s3 td {
                    padding: 10px;
                    border: 1px solid black;
                }

                .s3 th {
                    background-color: #f2f2f2;
                    font-weight: bold;
                }

                .s3 td {
                    font-weight: normal;
                }
            </style>
            <div class="loader">
                <div class="loader-body"></div>
                <script type="text/javascript">
                    $(document).ready(function () {
                        $('.loader').hide();
                        $(window).bind('beforeunload', function () {
                            $('.loader').hide();
                        });
                    });
                </script>
            </div>
            <div class="navbar-fixed">
                <nav class="print-hide">

                    <div class="nav-wrapper">

                        <div runat="server" id="divDefNav" class="row">
                            <div class="nav-wrapper container" style="">
                                <h5 class="center" style="margin:0px !important;padding-top:8px;font-size:2.5rem">
                                    <img class="img" src="/online-voting-system/img/secured-voting-logo.png"
                                        style="height:56px" id="logo" /><br />

                                </h5>
                            </div>


                        </div>
                        <div runat="server" id="divOrgNav" class="row" visible="false">

                            <div class="nav-wrapper" style="padding: 8px 16px; background-color: #1a243d;">
                                <div class="center orgname1"
                                    style="margin:0px !important; justify-content: space-between; align-items: center; "
                                    id="orgname">
                                    <div style="display: flex; align-content: center;">
                                        <img class="img" src="<%= hfOrgLogoURL.Value %>"
                                            style="height:64px;width:64px; border-radius: 50%; border: 2px solid #FFFFFF; margin-right:8px; background-color: white;" />
                                        <span style="font-family: 'Montserrat', sans-serif, arial; font-size: 2rem;">
                                            <%= hfOrgName.Value %>
                                        </span>
                                    </div>
                                    <!-- <div style="text-align: left;">
                                        <h6 style="font-family: 'Montserrat', sans-serif, arial;">Voting
                                            Event Id&nbsp:&nbsp<%= hfElectionId.Value %></h6>
                                           
                                    </div> -->
                                </div>
                                <div id="google_translate_element" class="w3-bottom w3-padding"></div>
                                <script type="text/javascript">
                                    function googleTranslateElementInit() {
                                        new google.translate.TranslateElement({ pageLanguage: 'en', layout: google.translate.TranslateElement.FloatPosition.TOP_RIGHT }, 'google_translate_element');
                                    }

                                </script>
                            </div>
                        </div>
                </nav>
            </div>

            <main class="">
                <div class='col s6 offset-s3 valign' id="card3">
                    <div class="container">
                        <div class="card-content" style="text-align: left;">
                            <h2 class=""
                                style=" margin: 0;font-weight:600;font-family:Montserrat, sans-serif, arial">
                                <%= hfElectionTitle.Value %><span class="new badge" data-badge-caption="">Your IP:
                                        <%= (new MiHelper()).getIPAddress(this.Page) %>
                                    </span>
                            </h2>
                            <div class="time" style=" justify-content: space-between;">
                                <div class="">
                                    <p class="" id="time"><span style="
                                        font-weight: 700;
                                    ">Voting Time:</span> <%=
                                            hfStartAtLocal.Value %>&nbsp to &nbsp<%=
                                            hfEndAtLocal.Value %>
                                    </p>
                                    <p class="" id="time"><span style="
                                        font-weight: 700;
                                    ">Time
                                        Zone :</span><%= hfTimeZone.Value %>
                                    </p>

                                    <p class="pDescription" style="margin: 0px 16px 16px 16px"></p>
                                </div>
                                <div class="">
                                    <!-- <p
                                        style="font-weight: 700; font-family: 'Montserrat', sans-serif, arial;font-weight:600">
                                        Time
                                        Zone : <%= hfTimeZone.Value %>
                                    </p> -->
                                    <!-- <p
                                        style="font-weight: 700; font-family: 'Montserrat', sans-serif, arial;font-weight:600">
                                        Voting
                                        Event Id&nbsp:&nbsp<%= hfElectionId.Value %>
                                    </p> -->
                                </div>

                            </div>

                        </div>


                    </div>
                </div>
                <div runat="server" id="divcancelled" visible="false" class="row">
                    <asp:HiddenField runat="server" ID="HiddenField1" />
                    <div class="col s12 m6 offset-m3" style="margin-top:-40px;">
                        <div class="card z-depth-5">
                            <div class="card-content">
                                <p runat="server" id="pcancelledelection" class="center" visible="false"></p>
                            </div>
                            <div class="card-action right-align">
                                <a href="/online-voting-system/index.html" id="close1"
                                    style="text-decoration:none;text-transform:none">Close</a>
                            </div>
                        </div>
                    </div>
                </div>
                <div runat="server" id="divExpired" visible="false" class="row">
                    <asp:HiddenField runat="server" ID="hfElectionStatus" />
                    <div class="col s12 m6 offset-m3" style="margin-top:-20px;">
                        <div class="card z-depth-5" style="margin-top: 5rem;">
                            <div class="card-content">
                                <div>
                                    <span class="card-title">
                                        <%= hfElectionStatus.Value=="Not Started"
                                            ? "Thank you for checking in.  <br><br> The voting will begin in ... "
                                            : "The voting time has ended and this voting event is closed. <br> Please contact your organization for further details."
                                            %>
                                    </span>
                                    <br />
                                    <p runat="server" id="pETimer" class="center"></p>
                                </div>
                                <div class="divider"></div>
                                <p class="center" style="padding:16px 0px; ">This voting link is valid from <b>
                                        <%= hfElectionPeriodLocal.Value %>
                                    </b> </p>
                                <p class="center" style="padding:8px 0px; ">Time Zone: <%= hfTimeZone.Value %>
                                </p>
                            </div>
                            <div class="card-action right-align">
                                <a href="/online-voting-system/index.html" id="close2"
                                    style="text-decoration:none;text-transform:none">Close</a>
                            </div>
                        </div>
                    </div>
                    <script type="text/javascript" src="/js/moment.min.js"></script>
                    <script type="text/javascript"
                        src="https://cdnjs.cloudflare.com/ajax/libs/moment-timezone/0.5.26/moment-timezone-with-data-1970-2030.min.js"></script>
                    <script type="text/javascript">
                        var date1 = <%= hfStartAtUnix.Value %>;
                        // Update the count down every 1 second
                        var x = setInterval(function () {

                            // Get today's date and time
                            //var date2 = moment.utc().tz('Europe/London').unix();
                            var date2 = moment.utc().unix();

                            //console.log('start', countDownDate);
                            //console.log('now', now);

                            // Find the distance between now and the count down date
                            //var distance = countDownDate - now;
                            //console.log('distance', distance);

                            /* Time calculations for days, hours, minutes and seconds
                            var days = Math.floor(distance / (1000 * 60 * 60 * 24));
                            var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
                            var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
                            var seconds = Math.floor((distance % (1000 * 60)) / 1000);
      
                            // Display the result in the element with id="demo"
                            ;*/
                            var delta = Math.abs(date1 - date2);

                            // calculate (and subtract) whole days
                            var days = delta > 86400 ? Math.floor(delta / 86400) : 0;
                            delta -= days * 86400;

                            // calculate (and subtract) whole hours
                            var hours = Math.floor(delta / 3600) % 24;
                            delta -= hours * 3600;

                            // calculate (and subtract) whole minutes
                            var minutes = Math.floor(delta / 60) % 60;
                            delta -= minutes * 60;

                            // what's left is seconds
                            var seconds = delta % 60;
                            seconds = Math.round(seconds);

                            /*let years = date1.diff(date2, 'year');
                            date2.add(years, 'years');
      
                            let months = date1.diff(date2, 'months');
                            date2.add(months, 'months');
      
                            let days = date1.diff(date2, 'days');
                            date2.add(days, 'days');
      
                            let hours = date1.diff(date2, 'hours');
                            date2.add(hours, 'hours');
      
                            let minutes = date1.diff(date2, 'minutes');
                            date2.add(minutes, 'minutes');
      
                            let seconds = date1.diff(date2, 'seconds');*/
                            document.getElementById('<%= pETimer.ClientID %>').innerHTML = "<ul id='countdown'><li><span class='days'>" + days + " </span><p class='timeRefDays'>days</p> </li>   <li><span class='hours'>" + hours + "</span> <p class='timeRefHours'>hours</p> </li> <li><span class='minutes'>" + minutes + "</span> <p class='timeRefMinutes'>minutes</p> </li>    <li><span class='seconds'>" + seconds + "</span> <p class='timeRefSeconds'>seconds</p></li></ul>";
                            // document.getElementById("<%= pETimer.ClientID %>").innerHTML = "Voting Event Starts in " + days + " days " + hours + " hours "
                            //                 + minutes + " minutes " + seconds + " seconds "; 
                            //console.log(years + ' years ' + months + ' months ' + days + ' days ' + hours + ' hours ' + minutes + ' minutes ' + seconds + ' seconds');

                            // If the count down is finished, write some text 
                            if (days == 0 &&
                                hours == 0 &&
                                minutes == 0 &&
                                seconds == 0) {
                                clearInterval(x);
                                $('.loader').show();
                                setTimeout(function () {
                                    //location = location;
                                    var loc = window.location.href;
                                    window.location.href = loc;
                                }, 5000);
                                //document.getElementById("demo").innerHTML = "EXPIRED";
                            }
                        }, 1000);
                    </script>
                </div>
                <div runat="server" id="divGetUser" class="container" visible="false">
                    <div class="row">
                        <div class="col s12 m6 push-m3" style="margin-top:-130px">
                            <div runat="server" id="card1" class="card">
                                <div class="card-content" style="">
                                    <span class="card-title"><b>Member Details</b></span>
                                    <div class="divider"></div>
                                    <blockquote style="background-color:#ddd4cb">If you don't have election id and
                                        member id, contact your organization's election administrator.</blockquote>
                                    <div class="row">
                                        <div class="col s12 input-field">
                                            <asp:TextBox runat="server" ID="tbEID" TextMode="SingleLine"
                                                CssClass="validate"></asp:TextBox>
                                            <label data-error="Incorrect/Invalid" for="<%= tbEID.ClientID %>">Election
                                                ID</label>
                                        </div>
                                        <div class="col s12 input-field">
                                            <asp:TextBox runat="server" ID="tbMID" TextMode="SingleLine"
                                                CssClass="validate"></asp:TextBox>
                                            <label data-error="Incorrect/Invalid" for="<%= tbMID.ClientID %>">Member
                                                ID</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="card-action right-align">
                                    <asp:LinkButton runat="server" ID="lbtnGetUser" OnClick="lbtnGetUser_Click"
                                        Text="Next" CssClass="btn waves-effect "
                                        style="text-transform:none;background-color:#2196F3 !important" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div runat="server" id="divAlreadyVoted" visible="false">
                    <div class="row">
                        <div class="col s12 m6 offset-m3" style="margin-top:20px;">
                            <div class="card-panel center blue-grey white-text">
                                <h4>
                                    <span runat="server" id="spnAlreadyVoted" style="font-size:20px"></span>
                                </h4>
                            </div>
                        </div>
                    </div>
                </div>
                <div runat="server" id="divOTPDisclaimer" class="row" visible="false" style="margin-top:60px;">
                    <div class='col s6 offset-s3 valign' id="card">
                        <div class="card" style='margin-top:-106px;width:100%'>
                            <p
                                style="text-align:center;margin-top:-5px; padding:13px 0px;font-size:20px;font-weight:600;font-family:Montserrat, sans-serif, arial">
                                <%= hfElectionTitle.Value %>
                                    <span class="new badge" data-badge-caption="">Your IP: <%= (new
                                            MiHelper()).getIPAddress(this.Page) %></span>
                            </p>
                            <p class="pDescription" style="margin: 0px 16px 16px 16px"></p>
                        </div>
                    </div>
                    <div class="col s12 m5 offset-m2 l4 offset-l4">
                        <div class="card z-depth-5">
                            <div class="card-content" style="margin-top:-15px">
                                <p runat="server" id="pDisclaimer" class="" style="text-align:justify;">
                                    Welcome to Secured Voting System. This protected unique link will let you cast your
                                    vote for the "<%= hfElectionTitle.Value %>" of "<%= hfOrgName.Value %>" scheduled to
                                            be live between Election Period only. <br /><br />
                                            As a secondary step of security you will be required to enter a one time
                                            password (OTP) sent to your email/mobile.
                                </p>
                                <br />
                            </div>
                            <div class="card-action right-align">
                                <a href="/" class="btn btn-flat waves-effect waves-light left">Cancel</a>
                                <asp:LinkButton runat="server" ID="lbtnSendOTP" OnClick="lbtnSendOTP_Click"
                                    Text="Get OTP" CssClass="btn blue waves-effect waves-light"></asp:LinkButton>
                            </div>
                            <div class="card-content">
                                <blockquote class="teal lighten-1 white-text">Disclaimer: For Mobile Text, some carriers
                                    may charge a small fee for receiving SMS depending upon your service plan.)
                                </blockquote>
                            </div>
                        </div>
                    </div>
                </div>
                <div runat="server" id="divVerification" class="row container" visible="false"
                    style="margin-top: -30px;">
                    <script type="text/javascript">
                        var otpFecthed = false;
                        function fetchAndroidOTP() {
                            var otp = Android.fetchOTP();
                            if (otp !== '') {
                                $('#<%= tbOTP.ClientID %>').val(otp);
                                Materialize.updateTextFields();
                                otpFecthed = true;
                            }
                        }
                        if (typeof Android !== 'undefined') {
                            var otpInterval = setInterval(function () {
                                if (!otpFecthed) {
                                    fetchAndroidOTP();
                                } else {
                                    clearInterval(otpInterval);
                                }
                            }, 1000);
                        }
                    </script>
                    <div class='col s6 offset-s3 valign' id="card2">
                        <div class="card" style='margin-top:-5px;width:100%'>
                            <p
                                style="text-align:center;padding:13px 0px;font-size:20px;font-weight:600;font-family:Montserrat, sans-serif, arial">
                                <%= hfElectionTitle.Value %>
                                    <span class="new badge" data-badge-caption="">Your IP: <%= (new
                                            MiHelper()).getIPAddress(this.Page) %></span>
                            </p>
                            <p class="pDescription" style="margin: 0px 16px 16px 16px; padding-left:16px;"></p>
                        </div>
                    </div>
                    <div class="col s12 m6 offset-m3">
                        <div class="card">
                            <div class="card-content" style="padding-bottom:0px;margin-top:-15px">
                                <span class="card-title" style="font-weight:600">Security Verification</span>
                                <div class="divider"></div>
                                <ul class="collection" style="border:none;">
                                    <li class="collection-item">
                                        <b><span runat="server" id="spnUName" class="title">SecuredVoting
                                                System</span></b>
                                        <a runat="server" visible="false" href="/Ballot.aspx"
                                            class="secondary-content"><i class="material-icons">edit</i></a>
                                    </li>
                                </ul>
                            </div>
                            <div>
                                <div class="card-content" style="padding-top:0px;">
                                    <div class="row">
                                        <div class="col s12">
                                            <blockquote runat="server" id="lblOTPNote" class="blue-grey white-text">
                                            </blockquote>
                                        </div>
                                        <div class="row">
                                            <div class="col s8 input-field">
                                                <asp:TextBox runat="server" ID="tbOTP" TextMode="SingleLine"
                                                    CssClass="validate"></asp:TextBox>
                                                <label data-error="Incorrect or Expired Code.  Please re-enter."
                                                    for="<%= tbOTP.ClientID %>">Enter Validation Code(One Time
                                                    Password)</label>
                                            </div>
                                            <div class="col s3" style="margin-top:4%;">
                                                <asp:LinkButton runat="server" ID="lbtnVerify"
                                                    OnClick="lbtnVerify_Click" Text="Verify"
                                                    CssClass="btn waves-effect waves-light  green "
                                                    style="text-transform:none"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <asp:LinkButton runat="server" ID="lbtnResend" OnClick="lbtnResend_Click"
                                                Text="Resend OTP" CssClass="btn left waves-effect waves-light blue"
                                                style="text-transform:none"></asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                                <div class="card-action right-align"></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div runat="server" id="divBallot" visible="false">
                    
                    <div id="divWvWR" class="row hide" style="margin-bottom:0">
                        <div class="col s12 m6 offset-m3">
                            <div class="card-panel center-align" id="Rotp" runat="server">
                                <p>
                                    <b>Note: </b>For resolution processing anonymous voting is not allowed. Your voting
                                    choice will be declared and revealed to finalize the resolution process by the
                                    concerned auditors and authorized authorities.
                                </p>
                            </div>
                        </div>
                    </div>
                    <asp:Literal runat="server" ID="litBallot"></asp:Literal>
                    <div class="row" style='margin-bottom:0px;'>
                        <div class="col s12 m6 offset-m3" id="AlreadyWvW" runat="server">
                            <div id="divWvWE" class="card-panel hide">
                                <p id="cusdec" class="hide"
                                    style="text-align:justify;  margin-bottom:-30px; margin-bottom:-30px;">
                                    <b>Declaration: </b> The results of this poll can be provided to the initiator of
                                    this poll Mr. Subramanian Natarajan, as and when required by him, at the format
                                    required by him for his analysis, dissemination and onward submission to RP and
                                    courts, as required.<br />
                                </p>
                                <p id="declaration" class="hide" style="text-align:justify">
                                    <b>Declaration: </b>The administrator of your organisation has enabled the following
                                    option which requires voting members be notified and agreed upon to proceed further.
                                    <br />
                                </p>
                                <span id="DclTransparentVoting" class="hide"
                                    style="font-family: 'Montserrat', sans-serif, arial;font-weight:400; margin-left:10px;"><b>&#8594;Transparent
                                        Voting</b> - This means your voted choices will be revealed to finalize the
                                    resolution process or cross verify the results. Please note that your voting choices
                                    are not anonymous in this case.</span>
                                <br />
                                <span id="DclLiveResults" class="hide"
                                    style="font-family: 'Montserrat', sans-serif, arial;font-weight:400; margin-left:10px;"><b>
                                        &#8594; View Live Results</b> - This means monitoring of the voting status and
                                    the results while voting is still in progress. </span>
                                <br />
                                <p id="agreebutton" class="hide" style="text-align:justify;">
                                    This is generally required and accepted for Resolution Voting or Survey Voting.
                                    Please click on "I Agree" Checkbox to continue.
                                </p>
                                <input type="checkbox" id="cbWvW" class="filled-in" />
                                <label for="cbWvW" style="color:black">I agree </label>
                            </div>
                            <div class="card-panel right-align" style="padding:16px 8px;" id="AlreadyVotedContinue"
                                runat="server">
                                <asp:LinkButton runat="server" ID="btnContinue" wvw="n"
                                    OnClientClick="return continueToConfirm();" OnClick="btnContinue_Click"
                                    Text="Continue" CssClass="btn waves-effect waves-light"
                                    style="background-color: #7e57c2;text-decoration:none;text-transform:none" />
                                <a href="javascript:void(0)" class="btn transparent btn-reset left"
                                    style="color: #7e57c2;text-decoration:none;text-transform:none">Reset</a>
                            </div>
                        </div>
                        <div class="row" style='margin-bottom:0px;'>
                            <div class="col s12 m6 offset-m3" id="AlreadyVotedFooter" runat="server">
                                <div class="card-panel"
                                    style="padding:16px 8px;text-align:center;color:white;background-color:rgb(97, 94, 102)">
                                    <a href="/online-voting-system/index.html" style="text-decoration:none"><span
                                            style="text-align:center;text-decoration:none;color:white">Powered by
                                            securedvoting.com</span></a>
                                                <h6 style="font-family: 'Montserrat', sans-serif, arial;">Voting
                                                    Event Id&nbsp:&nbsp<%= hfElectionId.Value %></h6>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <style>
                    .print-only {
                        display: none;
                    }

                    .print-hide {
                        display: block;
                    }

                    @media print {
                        .print-only {
                            display: block;
                        }

                        .print-hide,
                        .modal {
                            display: none;
                        }
                    }
                </style>
                <div runat="server" id="divConfirmBallot" visible="false" style="margin-top:-86px" class="print-hide">
                    <div class='col s6 offset-s3 valign' id="card4">
                        <div class="card" style='margin-top:-141px;width:100%' id="AlreadyVotedConfirm" runat="server">
                            <p
                                style="text-align:center;padding:13px 0px;font-size:20px;font-weight:600;font-family:Montserrat, sans-serif, arial">
                                <%= hfElectionTitle.Value %>
                                    <span class="new badge" data-badge-caption="">Your IP: <%= (new
                                            MiHelper()).getIPAddress(this.Page) %></span>
                            </p>
                            <p class="pDescription" style="margin: 0px 16px 16px 16px"></p>
                        </div>
                    </div>
                    <div class="row" style='margin-bottom:0px;'>
                        <div class="col s12 m6 offset-m3">
                            <div class="card" style="padding:16px 8px;margin-top:30px;">
                                <h5 class="center">Final Selected List</h5>
                                <div class="right-align">
                                    <a href="javascript:void(0)" onclick="window.history.back();"
                                        class="btn transparent left"
                                        style="color: #7e57c2;text-decoration:none;text-transform:none">Change
                                        Selection</a>
                                    <asp:LinkButton runat="server" ID="btnDwnldPreviewTop"
                                        OnClientClick="$('.btn-confirm').removeAttr('disabled'); window.print();"
                                        Text="Print" CssClass="btn waves-effect waves-light"
                                        style="background-color: #7e57c2;text-decoration:none;text-transform:none" />
                                    <asp:LinkButton runat="server" ID="btnConfirmTop" OnClick="btnConfirm_Click"
                                        Text="Submit" CssClass="btn btn-confirm waves-effect waves-light"
                                        style="background-color: #7e57c2;text-decoration:none;text-transform:none" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:Literal runat="server" ID="litConfirmBallot"></asp:Literal>
                    <div class="row print-hide" style='margin-bottom:0px;'>
                        <div class="col s12 m6 offset-m3">
                            <div class="card-panel right-align" style="padding:16px 8px;">
                                <a href="javascript:void(0)" onclick="window.history.back();"
                                    class="btn transparent left"
                                    style="color: #7e57c2;text-decoration:none;text-transform:none">Change Selection</a>
                                <asp:LinkButton runat="server" ID="btnDwnldPreviewBottom"
                                    OnClientClick="$('.btn-confirm').removeAttr('disabled');window.print()" Text="Print"
                                    CssClass="btn waves-effect waves-light"
                                    style="background-color: #7e57c2;text-decoration:none;text-transform:none" />
                                <asp:LinkButton runat="server" ID="btnConfirmBottom" OnClick="btnConfirm_Click"
                                    Text="Submit" CssClass="btn btn-confirm waves-effect waves-light"
                                    style="background-color: #7e57c2;text-decoration:none;text-transform:none" />
                            </div>
                        </div>
                        <div class="row" style='margin-bottom:0px;'>
                            <div class="col s12 m6 offset-m3">
                                <div class="card-panel"
                                    style="padding:16px 8px;text-align:center;color:white;background-color:rgb(97, 94, 102)">
                                    <a href="/online-voting-system/index.html" style="text-decoration:none"><span
                                            style="text-align:center;text-decoration:none;color:white">Powered by
                                            securedvoting.com</span></a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="divDownloadBallotAck" runat="server" style="margin-left:40%" visible="false">
                    <asp:LinkButton ID="btnDwnldAck" runat="server" OnClick="btnDwnldAck_Click"
                        class="btn btn-flat waves-effect waves-light" style="background-color:blue;color:white;">
                        Download My Ballot</asp:LinkButton>
                </div>
                <div runat="server" id="divSuccess" class="row" visible="false" style="margin-top:-118px">
                    <div class="col s12 m6 offset-m3">
                        <div class="card" style="margin-top:30px;">
                            <div class="card-content">
                                <span class="card-title">Success<i class="fa fa-thumbs-up" aria-hidden="true"
                                        style="color:#26869a;font-size:2em;float:right"></i></span>
                                <div class="divider"></div>
                                <p class="center" style="padding:16px 0px">Thank you, Your vote has been casted
                                    successfully </p>
                                <blockquote runat="server" id="bqResult" class="blue-grey white-text hide"></blockquote>
                            </div>
                            <div class="card-action right-align">
                                <a href="/online-voting-system/index.html"
                                    style="text-transform:none;text-decoration:none;background-color:blue;color:white"
                                    id="close3" class="btn btn-flat waves-effect waves-light">Close</a>
                            </div>
                        </div>
                    </div>
                    <div>
                        <asp:Literal runat="server" ID="litSuccessBallot"></asp:Literal>
                    </div>
                </div>
                <div runat="server" id="divPrint" class="print-only"></div>
                <div id="modalAlert" class="modal">
                    <div class="modal-content">
                        <p style="/* margin-top: -35px; */text-align:justify"></p>
                    </div>
                    <div class="modal-footer">
                        <a href="javascript:void(0)" onclick="$('#modalAlert').modal('close');"
                            class="modal-action modal-close waves-effect waves-green btn-flat "
                            style="text-transform:none;background-color:#259eff">OK</a>
                    </div>
                </div>
            </main>
            <script type="text/javascript">
                function continueToConfirm() {
                    if (('<%= hfVotingType.Value %>' == 'E' || '<%= hfVotingType.Value %>' == 'S' || '<%= hfVotingType.Value %>' == 'R') && $('#<%= btnContinue.ClientID %>').attr('wvw') == 'y' && !($('#cbWvW').prop('checked'))) {
                        Materialize.toast('You must agree the declaration to continue', 4000);
                        return false;
                    }
                    return true;
                }
                $(document).ready(function () {

                    $('.pDescription').html(`<%= hfElectionDescription.Value %>`);
                    switch ('<%= hfVotingType.Value %>') {
                        case 'R':
                            //$('#divWvWR').removeClass('hide');  --  Resolution type also transparent voting not allowed by default.  Get user permission                  

                            if ('<%= hfOrgId.Value %>' == 'ORG3177221') {
                                $('#cusdec').removeClass('hide');
                                if ('<%= hfWhoForWhom.Value %>' == 'y' || '<%= hfLiveResults.Value %>' == 'y') $('#divWvWE').removeClass('hide');
                                $('#<%= btnContinue.ClientID %>').attr('wvw', '<%= hfWhoForWhom.Value %>');
                                break;
                            }

                            if ('<%= hfWhoForWhom.Value %>' == 'y' || '<%= hfLiveResults.Value %>' == 'y') {
                                $('#declaration').removeClass('hide');
                                $('#divWvWE').removeClass('hide');
                                $('#agreebutton').removeClass('hide');
                            }


                            if ('<%= hfWhoForWhom.Value %>' == 'y') $('#DclTransparentVoting').removeClass('hide');
                            if ('<%= hfLiveResults.Value %>' == 'y') $('#DclLiveResults').removeClass('hide');
                            $('#<%= btnContinue.ClientID %>').attr('wvw', '<%= hfWhoForWhom.Value %>');

                            break;
                        case 'E':
                            if ('<%= hfWhoForWhom.Value %>' == 'y' || '<%= hfLiveResults.Value %>' == 'y') {
                                $('#declaration').removeClass('hide');
                                $('#divWvWE').removeClass('hide');
                                $('#agreebutton').removeClass('hide');
                            }
                            // if ('<%= hfWhoForWhom.Value %>' == 'y') $('#divWvWE').removeClass('hide');
                            if ('<%= hfWhoForWhom.Value %>' == 'y') $('#DclTransparentVoting').removeClass('hide');
                            if ('<%= hfLiveResults.Value %>' == 'y') $('#DclLiveResults').removeClass('hide');
                            $('#<%= btnContinue.ClientID %>').attr('wvw', '<%= hfWhoForWhom.Value %>');
                            break;
                        case 'S':
                            // if ('<%= hfWhoForWhom.Value %>' == 'y') $('#divWvWE').removeClass('hide');
                            if ('<%= hfWhoForWhom.Value %>' == 'y' || '<%= hfLiveResults.Value %>' == 'y') $('#divWvWE').removeClass('hide');
                            if ('<%= hfWhoForWhom.Value %>' == 'y') $('#DclTransparentVoting').removeClass('hide');
                            if ('<%= hfLiveResults.Value %>' == 'y') $('#DclLiveResults').removeClass('hide');
                            $('#<%= btnContinue.ClientID %>').attr('wvw', '<%= hfWhoForWhom.Value %>');
                            break;
                    }

                    if ($('img.o-logo').attr('src') != '') {
                        $('img.secured-default').hide();
                        $('img.o-logo').show();
                    } else {
                        $('img.secured-default').show();
                        $('img.o-logo').hide();
                    }
                    $('.cb').change(function () {

                        $row = $(this).parent().parent().parent();
                        $numPosts = $row.find('.num-posts').val();
                        $minPosts = $row.find('.min-posts').val();
                        $checkedLength = $row.find('.cb:checkbox:checked').length;

                        if ($checkedLength > $numPosts) {
                            $(this).removeAttr('checked');
                            $('#modalAlert').find('p').text('Maximum of ' + $numPosts + ' <%= hfVotingType.Value == "E" ? "Candidate" : "Choice" %> only can be selected for this option. To change the selection please clear previous selection(s).');
                            $('#modalAlert').modal('open');
                            return false;
                        }
                        if ($row.find('.cb-nota:checkbox')) {
                            $row.find('.nota-text').text('NOTA (None Of The Above)');
                            if ($checkedLength < $numPosts || $checkedLength == $numPosts && $numPosts > 1) {
                                if ($row.find('.cb:checkbox:checked').length >= 1) {
                                    $row.find('.nota-text').text('NOTS (None Other Than Selected)');
                                }
                                if ($row.find('.cb:checkbox:checked').length == 1 && $row.find('.cb-nota:checkbox:checked').length == 1) {
                                    $row.find('.nota-text').text('NOTA (None Of The Above)');
                                }
                            }
                        }
                        $row.find('.spn-selected').text($checkedLength);
                        console.log($numPosts + ' ' + $checkedLength);
                        return true;
                    });

                    $('.spn-clear').click(function () {
                        $row = $(this).parent().parent().parent();
                        $row.find('.cb').removeAttr('checked');
                        $numPosts = $row.find('.num-posts').val();
                        $minPosts = $row.find('.min-posts').val();
                        $checkedLength = $row.find('.cb:checkbox:checked').length;
                        $row.find('.spn-selected').text($checkedLength);
                    });

                    $('.btn-reset').click(function () {
                        $('.cb').removeAttr('checked');
                        $('.spn-selected').text('0');
                    });

                    $('#<%= lbtnGetUser.ClientID %>').click(function () {
                        if ($('#<%= tbEID.ClientID %>').val()) {
                            if ($('#<%= tbMID.ClientID %>').val()) {
                                $(this).addClass('disabled');
                                return true;
                            }
                            $('#<%= tbMID.ClientID %>').addClass('invalid').focus();
                            return false;
                        }
                        $('#<%= tbEID.ClientID %>').addClass('invalid').focus();
                        return false;
                    });

                    $('#<%= btnContinue.ClientID %>').click(function () {
                        $isValid = true;
                        $('.row-pos').each(function () {
                            $row = $(this);
                            $numPosts = $row.find('.num-posts').val();
                            $minPosts = $row.find('.min-posts').val();
                            $posName = $row.find('.pos-name').val();
                            $checkedLength = $row.find('.cb:checkbox:checked').length;
                            $voterscomment = $row.find('.commentbox').val();
                            // console.log($posName + $numPosts + $checkedLength);
                            if ($checkedLength < $minPosts) {
                                if ($row.find('.cb-nota:checkbox')) {

                                    if ($row.find('.cb-nota:checkbox:checked').length !== 1) {

                                        $posName = $posName.replace(/<[^>]+>/g, '');
                                        $(window).scrollTop($row.offset().top);
                                        $('#modalAlert').find('p').html(' <br> <strong> Minimum ' + $minPosts + ' <%= hfVotingType.Value == "E" ? "Candidate" : "Choice" %>(s) must be selected for :  </strong> <br/>' + $posName + '.');
                                        $('#modalAlert').modal('open');
                                        $isValid = false;
                                        return false;
                                    }
                                } else {
                                    $(window).scrollTop($row.offset().top);
                                    $('#modalAlert').find('p').html(' <br> <strong>  Minimum ' + $minPosts + ' <%= hfVotingType.Value == "E" ? "Candidate" : "Choice" %>(s) must be selected for :  </strong> <br/> ' + $posName + '.');
                                    $('#modalAlert').modal('open');
                                    $isValid = false;
                                    return false;
                                }
                            }
                        });
                        return $isValid;
                    });
                });
            </script>
            <script type="text/javascript">
                if (document.layers) {
                    //Capture the MouseDown event.
                    document.captureEvents(Event.MOUSEDOWN);

                    //Disable the OnMouseDown event handler.
                    document.onmousedown = function () {
                        return false;
                    };
                }
                else {
                    //Disable the OnMouseUp event handler.
                    document.onmouseup = function (e) {
                        if (e != null && e.type == "mouseup") {
                            //Check the Mouse Button which is clicked.
                            if (e.which == 2 || e.which == 3) {
                                //If the Button is middle or right then disable.
                                return false;
                            }
                        }
                    };
                }

                //Disable the Context Menu event.
                document.oncontextmenu = function () {
                    return false;
                };
            </script>
            <div runat="server" visible="true">
                <asp:HiddenField runat="server" ID="hfOrgId" Value="" />
                <asp:HiddenField runat="server" ID="hfOrgName" Value=" " />
                <asp:HiddenField runat="server" ID="hfOrgLogoURL" Value="" />
                <asp:HiddenField runat="server" ID="hfOrgAddress" Value="" />
                <asp:HiddenField runat="server" ID="hfBallCardTopMargin" Value="" />
                <asp:HiddenField runat="server" ID="hfBallTopMargin" Value="" />
                <asp:HiddenField runat="server" ID="hfAllowChange" Value="" />

                <asp:HiddenField runat="server" ID="hfElectionId" Value="" />
                <asp:HiddenField runat="server" ID="hfElectionTitle" Value="" />
                <asp:HiddenField runat="server" ID="hfElectionDescription" Value="" />
                <asp:HiddenField runat="server" ID="hfStartAtUnix" Value="" />
                <asp:HiddenField runat="server" ID="hfStartAt" Value="" />
                <asp:HiddenField runat="server" ID="hfEndAt" Value="" />
                <asp:HiddenField runat="server" ID="hfBaseUTCOffset" Value="" />
                <asp:HiddenField runat="server" ID="hfTimeZone" Value="" />
                <asp:HiddenField runat="server" ID="hfStartAtLocal" Value="" />
                <asp:HiddenField runat="server" ID="hfEndAtLocal" Value="" />
                <asp:HiddenField runat="server" ID="hfElectionPeriodLocal" Value="" />

                <asp:HiddenField runat="server" ID="hfIsOTPbySMS" Value="0" />
                <asp:HiddenField runat="server" ID="hfIsNOTA" Value="0" />
                <asp:HiddenField runat="server" ID="hfOTPVia" Value="none" />
                <asp:HiddenField runat="server" ID="hfVotingType" Value="E" />
                <asp:HiddenField runat="server" ID="hfWhoForWhom" Value="n" />

                <asp:HiddenField runat="server" ID="hfSPKey" Value="" />
                <asp:HiddenField runat="server" ID="hfElectorId" Value="" />
                <asp:HiddenField runat="server" ID="hfFirstName" Value="" />
                <asp:HiddenField runat="server" ID="hfLastName" Value="" />
                <asp:HiddenField runat="server" ID="hfEmail" Value="" />
                <asp:HiddenField runat="server" ID="hfMobPrefix" Value="" />
                <asp:HiddenField runat="server" ID="hfMobile" Value="" />

                <asp:HiddenField runat="server" ID="hfSMSOTP" Value="" />
                <asp:HiddenField runat="server" ID="hfSMSOTPSentTimes" Value="0" />
                <asp:HiddenField runat="server" ID="hfOTPEnteredTimes" Value="0" />
                <asp:HiddenField runat="server" ID="hfAlreadyVoted" Value="0" />
                <asp:HiddenField runat="server" ID="hfChangeAllowed" Value="0" />
                <asp:HiddenField runat="server" ID="hfDownloadMyBallot" Value="n" />
                <asp:HiddenField runat="server" ID="hfbasicack" Value="n" />
                <asp:HiddenField runat="server" ID="hfballotack" Value="n" />
                <asp:HiddenField runat="server" ID="hfpdfcont" Value="" />
                <asp:HiddenField runat="server" ID="hfvotedip" Value="" />
                <asp:HiddenField runat="server" ID="hfvotedtime" Value="" />
                <asp:HiddenField runat="server" ID="hfRestrictVotingIP" Value="" />
                <asp:HiddenField runat="server" ID="hfIsVoterComments" Value="" />
                <asp:HiddenField runat="server" ID="hfcomments" Value="" />
                <asp:HiddenField runat="server" ID="hfLiveResults" Value="" />
                <asp:HiddenField runat="server" ID="hfAckB4Confirm" Value="n" />
                <asp:HiddenField runat="server" ID="hfIsEncryptedVotes" Value="n" />
                <asp:HiddenField runat="server" ID="hfVotedNo" Value="" />
            </div>
    </asp:Content>