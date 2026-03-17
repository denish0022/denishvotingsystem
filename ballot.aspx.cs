using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.IO;
using System.Text;
using System.Net.Mail;
using iTextSharp.text; 
using iTextSharp.tool.xml;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Web.Services;
using System.Net;
using System.Text.RegularExpressions;

public partial class ballot : System.Web.UI.Page
{
    private SqlConnection conn;
    private SqlCommand cmd;
    private SqlDataReader reader;
    private SqlDataAdapter sda;
    private string connStr = ConfigurationManager.ConnectionStrings["taskConnectionString"].ConnectionString;
    private string electionId, spkey, orgId, electorId, strVotedAt, startAt, endAt, mobile, mobPrefix, email, name, id, lang, CancelReason;
    private MiHelper miHelper;
    private string checktzname, basicack, ballotack, downloadmyballot, updatedAt, updatedIP,  pdfcontent, cretetable;
    private bool isCanceled, alreadyVoted, allowChangeVote, changingVoteNow = false;
    private string RandomCandidates, allowToViewResult, votingip,checkipexist="n", onlineOnlyEnd="";
    public string  tblvotercomments=" ", voterComments = " ", votedNo = " ", votedIP = "";

    //    public bool IsDaylightSavingTime;

    protected void Page_Load(object sender, EventArgs e)
    {
        miHelper = new MiHelper();
        //spkey = "36e4b401-b790-48a1-8d21-11f0754d4d6f"; /*Request.QueryString["key"];*/
        spkey = Request.QueryString["key"]; 
        electionId =  Request.QueryString["eid"]; 

        if (!IsPostBack)
        {
            //string test = divConfirmBallot.InnerText;
            

            hfElectionStatus.Value = "";
            try
            {
                //  if (string.IsNullOrEmpty(spkey) && string.IsNullOrEmpty(electionId))
                if (string.IsNullOrEmpty(spkey))
                {
                    // divGetUser.Visible = true;
                    Response.Redirect("/GetUniqueLink");
                    return;
                }
                divDefNav.Visible = false;
                if (!string.IsNullOrEmpty(electionId))
                {

                    Response.Redirect("/GetUniqueLink");
                    //getElectionWithID();
                    return;
                }
                getElection();
            }
            catch (Exception ex)

            {
                ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Something went wrong. Please try again. EC001',10000);", true);
                ClientScript.RegisterStartupScript(GetType(), "log", "console.log(\"Exc: " + ex.Message + "\")", true);
                return;
            }
        }
    }
    
    private void checkvotedIP(string elecID)
    {
        int VotesPerIP = 1;
        updatedIP = Request.UserHostAddress;
        updatedIP = (updatedIP == "::1" ? "LocalHost" : updatedIP);
        //ElectorVotes Set IsValid = 0 where electorId = @electorId and ElectionId = @electionId
        //using (conn = new SqlConnection(connStr))
        //{
        //    conn.Open();
            using (cmd = new SqlCommand("select top(1) * from electionoptions where Id=@electionId", conn))
           {
                cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (reader.HasRows)
                    {
                        votingip = reader["VotingIP"].ToString().Trim();
                    basicack = reader["basicack"].ToString().Trim();
                    ballotack = reader["ballotack"].ToString().Trim();
                    downloadmyballot = reader["downloadMyBallot"].ToString().Trim();
                    hfDownloadMyBallot.Value = reader["downloadMyBallot"].ToString().Trim();
                    string test1 = reader["MaxVotesPerIP"].ToString().Trim();
                    VotesPerIP = Convert.ToInt16((reader["MaxVotesPerIP"].ToString().Trim()));

                }
                }
            }

        if (votingip == "y")
            {
                using (cmd = new SqlCommand("select count(*) as IPCount from ElectorVotes where UpdatedIP = @UpdatedIP and ElectionId = @electionId", conn))
                {
                    cmd.Parameters.AddWithValue("@UpdatedIP", updatedIP);
                    cmd.Parameters.AddWithValue("@electionId", elecID);
                    using (reader = cmd.ExecuteReader())
                    {
                        reader.Read();
                        if (Convert.ToInt16(reader["IPCount"].ToString().Trim()) < VotesPerIP   )
                        {
                            checkipexist = "n";
                        }
                        else
                        {
                            checkipexist = "y";
                        }
                    }
                }
            }

        //    conn.Close();
        //}
    }


    private void getElection()
    {
        DateTime startAtD, endAtD, preEnd;
        TimeZoneInfo electzi;

        using (conn = new SqlConnection(connStr))
        {
            conn.Open();
			
//			  using (cmd = new SqlCommand("select top(1) * from ElectorsData WITH (INDEX(eldatabykey)) where SpecialKey=@spkey and IsManualVote = '0'", conn))
          using (cmd = new SqlCommand("select top(1) * from ElectorsData WITH (INDEX(eldatabykey)) where SpecialKey=@spkey", conn))
            {
                cmd.Parameters.AddWithValue("@spkey", spkey);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        Response.Redirect("/online-voting-system/index.html");
                        //ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Invalid URL!',10000)", true);
                        return;
                    }

                    if (reader.HasRows)
                    {

                        if (reader["electionid"].ToString().Trim() == "8010022735")
                        {
                            conn.Close();
                            Response.Redirect("/views/cu/resolution/ballot.aspx?key=" + spkey + "");
                            //ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Invalid URL!',10000)", true);
                            return;
                        }

                        if (reader["electionid"].ToString().Trim() == "1956ret741")
                        {
                            conn.Close();
                            Response.Redirect("/views/am/ballot/ballot.aspx?key=" + spkey + "");
                            //ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Invalid URL!',10000)", true);
                            return;
                        }



                        if  (reader["IsManualVote"].ToString().Trim() == "1")
                        {
                            //display already voted  
                            
                            spnAlreadyVoted.InnerHtml = "You have already opted to vote using Manual Ballot ";
                            hfBallCardTopMargin.Value = "style='margin-top:50px;width:100%'";
                            hfBallTopMargin.Value = "style='margin-top:150px'";
                            divBallot.Visible = false;
                            divAlreadyVoted.Visible = true;
                            divConfirmBallot.Visible = false;
                            divSuccess.Visible = false;
                        }
                    }

                    hfElectionId.Value = reader["electionid"].ToString().Trim();
                    electionId = hfElectionId.Value;
                    hfSPKey.Value = reader["SpecialKey"].ToString().Trim();
                    hfElectorId.Value = reader["Id"].ToString().Trim();
                    hfFirstName.Value = reader["FirstName"].ToString().Trim();
                    hfLastName.Value = reader["LastName"].ToString().Trim();
                    hfAlreadyVoted.Value = reader["IsVoted"].ToString().Trim();
                    alreadyVoted = (reader["IsVoted"].ToString().Trim() == "1" || reader["IsVoted"].ToString().Trim() == "10") ? true : false;

                    if (reader["Email"] != null)
                    {
                        hfEmail.Value = reader["Email"].ToString().Trim();
                    }
                    if (reader["Mobile"] != null && reader["CountryCode"] != null)
                    {
                        hfMobPrefix.Value = reader["CountryCode"].ToString().Trim();
                        hfMobile.Value = reader["Mobile"].ToString().Trim();
                    }
                }
            }
            using (cmd = new SqlCommand("select top(1) * from elections where Id=@electionId", conn))
            {
                cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        divDefNav.Visible = true;
                        ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('This link is valid only during the polling period')", true);
                        return;
                    }

                    string oid = reader["orgid"].ToString().Trim();
           if (oid == "ORG9193132")
           {
               conn.Close();
               Response.Redirect("/views/distribute-weight/ballot/ballot.aspx?key=" + spkey + "");
               return;
           }
		   
                    isCanceled = reader["isactivated"].ToString() == "2" ? true : false;


               
                    if (isCanceled == true)
                    {
                        CancelReason = reader["CancelReason"].ToString();
                    }
                    divDefNav.Visible = false;
                    hfOrgId.Value = reader["OrgId"].ToString().Trim();
                    hfOrgName.Value = (reader["ballottitle"] == null || string.IsNullOrEmpty(reader["ballottitle"].ToString().Trim()) ? "" : reader["ballottitle"].ToString().Trim());
                
                    hfOrgLogoURL.Value = reader["BallotLogo"].ToString().Trim();
                    hfElectionTitle.Value = reader["Title"].ToString().Trim();
                    hfElectionDescription.Value = reader["Description"].ToString().Trim();
                    hfElectionId.Value = reader["Id"].ToString().Trim();
                    hfStartAt.Value = reader["StartAt"].ToString().Trim();
                    hfEndAt.Value = electionId == "4315ana430" ? "2022-07-16 20:30:00" : reader["EndAt"].ToString().Trim();
                    DateTime.TryParse(reader["startat"].ToString().Trim(), out startAtD);
                    DateTime.TryParse(electionId == "4315ana430" ? "2022-07-16 20:30:00" : reader["endat"].ToString().Trim(), out endAtD);
                    DateTime.SpecifyKind(startAtD, DateTimeKind.Utc);
                    hfStartAtUnix.Value = (startAtD - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds + "";
                    hfTimeZone.Value = reader["TimeZone"].ToString().Trim();
                    checktzname = reader["TimeZone"].ToString().Trim();
                    string timeZone = reader["timezone"].ToString().Trim();
                    hfBaseUTCOffset.Value = reader["BaseUtcOffset"].ToString().Trim();

                        //DateTime.TryParse(onlineOnlyEnd, out preEnd);
                        //  if (electionId == "4315ana621" && DateTime.UtcNow > preEnd)
                        //{
                        //    hfEndAt.Value = onlineOnlyEnd;
                        //    DateTime.TryParse(onlineOnlyEnd.Trim(), out endAtD);
                        //}


                        if (hfTimeZone.Value != null  && hfTimeZone.Value != "")
                    {

                        try
                        {
                            TimeZoneInfo electionZone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
                            DateTime electionZoneTime = TimeZoneInfo.ConvertTimeFromUtc(startAtD, electionZone);
                            hfStartAtLocal.Value = electionZoneTime.ToString("MMM-dd-yyyy hh:mm tt");
                            electionZoneTime = TimeZoneInfo.ConvertTimeFromUtc(endAtD, electionZone);
                            hfEndAtLocal.Value = electionZoneTime.ToString("MMM-dd-yyyy hh:mm tt");

                            hfElectionPeriodLocal.Value = "" + hfStartAtLocal.Value + " to " + hfEndAtLocal.Value + " ";
                        }
                        catch
                        {
                            //checktzname = checktzname.Substring(12, checktzname.Length - 12);
                            //checktzname = TZConvert.RailsToWindows(checktzname);
                            if (timeZone.StartsWith("(U"))
                            {
                                checktzname = timeZone.Substring(12, timeZone.Length - 12);
                                checktzname = TZConvert.RailsToWindows(checktzname);
                            }
                            else
                            {
                                checktzname = TZConvert.RailsToWindows(timeZone);
                            }
                            TimeZoneInfo electionZone = TimeZoneInfo.FindSystemTimeZoneById(checktzname);
                            DateTime electionZoneTime = TimeZoneInfo.ConvertTimeFromUtc(startAtD, electionZone);
                            hfStartAtLocal.Value = electionZoneTime.ToString("MMM-dd-yyyy hh:mm tt");

                            electionZoneTime = TimeZoneInfo.ConvertTimeFromUtc(endAtD, electionZone);
                            hfEndAtLocal.Value = electionZoneTime.ToString("MMM-dd-yyyy hh:mm tt");

                            hfElectionPeriodLocal.Value = "" + hfStartAtLocal.Value + " to " + hfEndAtLocal.Value + " " + " ";
                        }
                        //DateTime timeUtc = DateTime.UtcNow;


                        //TimeZoneInfo tst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
                        //TimeZoneInfo tst2 = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                        //if (tst2.IsDaylightSavingTime(startAtD))
                        //{

                        //    baseUtcOffsetDST = tst2.BaseUtcOffset.Add(new TimeSpan(1, 0, 0)).ToString();


                        //}
                    }
                    //hfStartAtLocal.Value = miHelper.convertFromUTC(hfStartAt.Value, hfBaseUTCOffset.ue);
                    //hfEndAtLocal.Value = miHelper.convertFromUTC(hfEndAt.Value, hfBaseUTCOffset.Value);
                    //hfStartAtLocal.Value = miHelper.convertFromUTC(hfStartAt.Value, hfBaseUTCOffset.Value);
                    //hfEndAtLocal.Value = miHelper.convertFromUTC(hfEndAt.Value, hfBaseUTCOffset.Value);
                    //hfElectionPeriodLocal.Value = "" + miHelper.convertFromUTC(hfStartAt.Value, hfBaseUTCOffset.Value) + " to " + miHelper.convertFromUTC(hfEndAt.Value, hfBaseUTCOffset.Value) + " " + hfTimeZone.Value + " ";

                    else
                    {
                        hfTimeZone.Value = "Yet to be set";
                        hfStartAtLocal.Value = "Not Set";
                        hfEndAtLocal.Value = "Not Set";
                    }

                }
            }
             
                checkvotedIP(hfElectionId.Value);
                
            if (isCanceled == true)
            {
                pcancelledelection.InnerHtml = "The voting for this event has been cancelled by the administrator. </br> Cancellation Reason: </br>" + CancelReason + " </br>   Please contact your company or organization administrator if you have any further questions.Thank you.;";
                divcancelled.Visible = true;
                pcancelledelection.Visible = true;
                AlreadyVotedFooter.Visible = false;
                AlreadyWvW.Visible = false;
                AlreadyVotedConfirm.Visible = false;
                Rotp.Visible = false;
                AlreadyVotedContinue.Visible = false;

                //divExpired.Visible = true;
                return;
            }

            if (endAtD < DateTime.UtcNow)
            {
               pETimer.Visible = false;
            }
			
			if (startAtD > DateTime.UtcNow)
            {
                hfElectionStatus.Value = "Not Started";   
            }

			
			
            //conn.Open();
            using (cmd = new SqlCommand("select top(1) * from OrgProfile where Id=@orgId", conn))
            {
                cmd.Parameters.AddWithValue("@orgId", hfOrgId.Value.Trim());
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('This link is valid only during the polling period',10000)", true);
                        return;
                    }
                    hfOrgName.Value = string.IsNullOrEmpty(hfOrgName.Value) ? reader["Name"].ToString().Trim() : hfOrgName.Value;
                    
                    hfOrgLogoURL.Value = !string.IsNullOrEmpty(hfOrgLogoURL.Value) ? hfOrgLogoURL.Value : reader["LogoURL"].ToString().Trim();
                    lang = reader["Language"].ToString().Trim();
                }
            }
            using (cmd = new SqlCommand("select top(1) * from ElectionOptions where Id=@electionId", conn))
            {
                cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('This link is valid only during the polling period',10000)", true);
                        return;
                    }
                    hfOTPVia.Value = reader["otpvia"].ToString().Trim();
                    hfIsNOTA.Value = reader["NOTA"].ToString().Trim();
                    hfWhoForWhom.Value = reader["WhoForWhom"].ToString().Trim();
                    hfIsEncryptedVotes.Value = reader["IsEncryptedVotes"].ToString().Trim();
                    hfVotingType.Value = reader["votingType"].ToString().Trim();
                    hfDownloadMyBallot.Value = reader["DownloadMyBallot"].ToString().Trim();
                    downloadmyballot = hfDownloadMyBallot.Value;
                    hfAckB4Confirm.Value = reader["AckB4Confirm"].ToString().Trim();
                    RandomCandidates = reader["RandomCandidates"].ToString().Trim();
                    allowToViewResult = reader["viewresultbylink"].ToString().Trim();
                    hfAllowChange.Value = reader["changevote"].ToString().Trim();
                    allowChangeVote = reader["changevote"].ToString().Trim() == "y" ? true : false;
                    changingVoteNow = (hfAllowChange.Value == "y" && hfAlreadyVoted.Value == "1");
                    basicack = reader["basicack"].ToString().Trim();
                    ballotack = reader["ballotack"].ToString().Trim();
                    hfballotack.Value = ballotack;
                    downloadmyballot = reader["downloadmyballot"].ToString().Trim(); 
                    hfbasicack.Value = basicack;
                    hfRestrictVotingIP.Value = reader["VotingIP"].ToString().Trim();
                    hfIsVoterComments.Value = reader["VoterComments"].ToString().Trim();
                    hfLiveResults.Value = reader["ResultsInProgress"].ToString().Trim();
                   
                }
            }

            if ((checkipexist == "y" && hfRestrictVotingIP.Value == "y") && (checkipexist == "y" && !changingVoteNow))
            {
                pcancelledelection.InnerHtml = "Max limit reached for this IP. Please contact your organization administrator if you have any further questions. Thank you.";
                divcancelled.Visible = true;
                pcancelledelection.Visible = true;
                AlreadyVotedFooter.Visible = false;
                AlreadyWvW.Visible = false;
                AlreadyVotedConfirm.Visible = false;
                Rotp.Visible = false;
                AlreadyVotedContinue.Visible = false;

                if (hfDownloadMyBallot.Value == "y" && hfElectionId.Value != "2214ion548")
                {
                    divDownloadBallotAck.Visible = true;
                    divExpired.Visible = false;
                }
                else
                {
                    divDownloadBallotAck.Visible = false;
                }
                if (hfRestrictVotingIP.Value == "y")
                {
                    divDownloadBallotAck.Visible = false;
                }
                else if(hfElectionId.Value != "2214ion548")
                {
                    divDownloadBallotAck.Visible = true;
                }

                return;
            }
            using (cmd = new SqlCommand("select top(1) id from ViwOngoingElections where Id=@electionId", conn))
            {
                cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        if (endAtD < DateTime.UtcNow)
                        {
                            if (allowToViewResult == "y")
                            {
                                string path = "/views/" + lang + "/Result/VotingResults.aspx?key=" + electionId + "&Sp=" + spkey + "";
                                Response.Redirect(path);
                            }
                            else
                            {
                                divExpired.Visible = true;
                                Rotp.Visible = false;
                                AlreadyVotedContinue.Visible = false;
                                AlreadyWvW.Visible = false;
                                AlreadyVotedFooter.Visible = false;
                            }
                        }
                        else
                        {
                            divExpired.Visible = true;
                            Rotp.Visible = false;
                            AlreadyVotedContinue.Visible = false;
                            AlreadyWvW.Visible = false;
                            AlreadyVotedFooter.Visible = false;
                            return;
                        }
                        if (hfDownloadMyBallot.Value == "y" && alreadyVoted && hfAlreadyVoted.Value != "10" && hfElectionId.Value != "2214ion548")
                        {
                            divDownloadBallotAck.Visible = true;
                            spnAlreadyVoted.InnerHtml = "You have already cast your vote for this event using IP <br/> " + votedIP;
                            divAlreadyVoted.Visible = true;
                            AlreadyWvW.Visible = true;
                            divExpired.Visible = false;
                        }
                        else
                        {
                            divDownloadBallotAck.Visible = false;
                        }
                        //divDefNav.Visible = true;
                        //ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Access denied. This link is valid only during the polling period')", true);
                        // 
                    }
                    divOrgNav.Visible = true;
                }
            }
            if (endAtD < DateTime.UtcNow)
            {
                if (allowToViewResult == "y")
                {
                    string path = "/views/" + lang + "/Result/VotingResults.aspx?key=" + electionId + "&Sp=" + spkey + "";
                    Response.Redirect(path);
                }
                else
                {
                    divExpired.Visible = true;
                    Rotp.Visible = false;
                    AlreadyVotedContinue.Visible = false;
                    AlreadyWvW.Visible = false;
                    AlreadyVotedFooter.Visible = false;

                    if (hfDownloadMyBallot.Value == "y" && alreadyVoted && hfAlreadyVoted.Value != "10" && hfElectionId.Value != "2214ion548")
                    {
                        divDownloadBallotAck.Visible = true;
                        spnAlreadyVoted.InnerHtml = "You have already cast your vote for this event using IP <br/> " + votedIP;
                        divAlreadyVoted.Visible = true;
                        AlreadyWvW.Visible = true;
                        divExpired.Visible = false;
                    }
                    else
                    {
                        divDownloadBallotAck.Visible = false;
                    }
                    return;
                }
            }
            conn.Close();
        }
        doVerification();
    }

    private void getElectionWithID()
    {
        DateTime startAt, endAt, startAtL, endAtL, preEnd;
        using (conn = new SqlConnection(connStr))
        {
            conn.Open();
            using (cmd = new SqlCommand("select top(1) * from elections where Id=@electionId", conn))
            {
                cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        divDefNav.Visible = true;
                        ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('This link is valid only during the polling period')", true);
                        return;
                    }
                    divDefNav.Visible = false;
                    divOrgNav.Visible = true;
                    orgId = reader["OrgId"].ToString().Trim();
                    hfOrgId.Value = reader["OrgId"].ToString().Trim();
                    hfOrgName.Value = (reader["ballottitle"] == null || string.IsNullOrEmpty(reader["ballottitle"].ToString().Trim()) ? "" : reader["ballottitle"].ToString().Trim());
                    hfElectionTitle.Value = reader["Title"].ToString().Trim();
                    hfElectionId.Value = reader["Id"].ToString().Trim();
                    hfStartAt.Value = reader["StartAt"].ToString().Trim();
                    hfEndAt.Value = reader["EndAt"].ToString().Trim();
                    hfTimeZone.Value = reader["TimeZone"].ToString().Trim();
                    hfBaseUTCOffset.Value = reader["BaseUtcOffset"].ToString().Trim();

                    DateTime.TryParse(reader["startat"].ToString().Trim(), out startAt);
                    DateTime.TryParse(reader["endat"].ToString().Trim(), out endAt);

                    // Use whe online ending time prior to manual ballot
                    // DateTime.TryParse(onlineOnlyEnd, out preEnd);
                    // if (electionId == "4315ana621" && DateTime.UtcNow > preEnd)
                    // {
                    //    hfEndAt.Value = onlineOnlyEnd;
                    //    DateTime.TryParse(onlineOnlyEnd, out endAt);
                       
                    //}





                    string timeZone = reader["timezone"].ToString().Trim();
                    try
                    {
                        TimeZoneInfo electionZone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
                        DateTime electionZoneStartTime = TimeZoneInfo.ConvertTimeFromUtc(startAt, electionZone);
                        DateTime electionZoneEndTime = TimeZoneInfo.ConvertTimeFromUtc(endAt, electionZone);
                        hfStartAtLocal.Value = String.Format("{0:MM-dd-yyyy HH:mm}", electionZoneStartTime);
                        hfEndAtLocal.Value = String.Format("{0:MM-dd-yyyy HH:mm}", electionZoneEndTime);
                        hfElectionPeriodLocal.Value = "" + electionZoneStartTime + " to " + electionZoneEndTime + " " + " ";

                    }
                    catch
                    {

                        //string checktzname = timeZone.Substring(12, timeZone.Length - 12);
                        //checktzname = TZConvert.RailsToWindows(checktzname);
                        if (timeZone.StartsWith("(U"))
                        {
                            checktzname = timeZone.Substring(12, timeZone.Length - 12);
                            checktzname = TZConvert.RailsToWindows(checktzname);
                        }
                        else
                        {
                            checktzname = TZConvert.RailsToWindows(timeZone);
                        }

                        TimeZoneInfo electionZone = TimeZoneInfo.FindSystemTimeZoneById(checktzname);
                        DateTime electionZoneStartTime = TimeZoneInfo.ConvertTimeFromUtc(startAt, electionZone);
                        DateTime electionZoneEndTime = TimeZoneInfo.ConvertTimeFromUtc(endAt, electionZone);
                        hfStartAtLocal.Value = String.Format("{0:MM-dd-yyyy HH:mm}", electionZoneStartTime);
                        hfEndAtLocal.Value = String.Format("{0:MM-dd-yyyy HH:mm}", electionZoneEndTime);
                        hfElectionPeriodLocal.Value = "" + electionZoneStartTime + " to " + electionZoneEndTime + " " + " ";
                    }
                    //hfStartAtLocal.Value = miHelper.convertFromUTC(hfStartAt.Value, hfBaseUTCOffset.Value);
                    //hfEndAtLocal.Value = miHelper.convertFromUTC(hfEndAt.Value, hfBaseUTCOffset.Value);
                    //hfElectionPeriodLocal.Value = "" + miHelper.convertFromUTC(hfStartAt.Value, hfBaseUTCOffset.Value) + " to " + miHelper.convertFromUTC(hfEndAt.Value, hfBaseUTCOffset.Value) + " " + hfTimeZone.Value + " ";
                }
            }
            using (cmd = new SqlCommand("select top(1) Name,LogoURL,Language from OrgProfile where Id=@orgId", conn))
            {
                cmd.Parameters.AddWithValue("@orgId", hfOrgId.Value.Trim());
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('This link is valid only during the polling period.',10000)", true);
                        return;
                    }
                    hfOrgName.Value = string.IsNullOrEmpty(hfOrgName.Value) ? reader["Name"].ToString().Trim() : hfOrgName.Value;
                    hfOrgLogoURL.Value = reader["LogoURL"].ToString().Trim();
                    lang = reader["Language"].ToString().Trim();
                }
            }
            using (cmd = new SqlCommand("select top(1) id from ViwOngoingElections where Id=@electionId", conn))
            {
                cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        //divDefNav.Visible = true;
                        divExpired.Visible = true;
                        Rotp.Visible = false;
                        AlreadyVotedContinue.Visible = false;
                        AlreadyWvW.Visible = false;
                        AlreadyVotedFooter.Visible = false;

                        //ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Access denied. This link is valid only during the polling period')", true);
                        return;
                    }
                    divOrgNav.Visible = true;
                }
            }
            using (cmd = new SqlCommand("select top(1) * from ElectionOptions where Id=@electionId", conn))
            {
                cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (!reader.HasRows)
                    {
                        conn.Close();
                        ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('This link is valid only during the polling period',10000)", true);
                        return;
                    }
                    hfOTPVia.Value = reader["otpvia"].ToString().Trim();
                    hfIsNOTA.Value = reader["NOTA"].ToString().Trim();
                }
            }
            conn.Close();
        }
        divGetUser.Visible = true;
        AlreadyVotedContinue.Visible = false;
        AlreadyVotedFooter.Visible = false;
        tbEID.Text = electionId;
        tbEID.Enabled = false;
    }
    private bool CheckVoted(string eId)
    {
        using (conn = new SqlConnection(connStr))
        {
            conn.Open();
            using (cmd = new SqlCommand("select top(1) IsVoted, VotedAt, VotedIP from Electorsdata where Id=@electorId and ElectionId=@electionId", conn))
            {
                cmd.Parameters.AddWithValue("@electorId", eId);
                cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();

                    if (reader.HasRows && (reader["IsVoted"].ToString() == "1") || (reader["IsVoted"].ToString() == "10"))
                    {

                        alreadyVoted = true;
                        updatedIP = reader["VotedIP"].ToString();
                        votedIP = reader["VotedIP"].ToString();
                        updatedAt = reader["VotedAt"].ToString();

                        if (hfDownloadMyBallot.Value == "y" && hfElectionId.Value != "2214ion548")
                        {
                            divDownloadBallotAck.Visible = true;
                        }
                        else
                        {
                            divDownloadBallotAck.Visible = false;
                        }

                    }

                    if (changingVoteNow)
                    {
                        spnAlreadyVoted.InnerHtml = "You have already cast your vote for this event using the IP <br/> " + reader["VotedIP"].ToString() + "  <br/> If you like to change your vote please choose your options again and confirm. You may close this page to retain your existing vote.";

                        hfBallCardTopMargin.Value = "style='margin-top:-50px;width:100%'";
                        hfBallTopMargin.Value = "style='margin-top:150px'";
                        divBallot.Visible = true;
                        divAlreadyVoted.Visible = true;
                        // AlreadyWvW.Visible = false;

                    }
                    else if (alreadyVoted)
                    {

                       if  (hfAlreadyVoted.Value == "1")
                        { 
                        spnAlreadyVoted.InnerHtml = "You have already cast your vote for this event using IP <br/> " + reader["VotedIP"].ToString();
                        }
                       else if (hfAlreadyVoted.Value == "10")
                        { 
                            spnAlreadyVoted.InnerHtml = "You have already opted to vote using Manual Ballot ";
                        }

                        if ((reader.HasRows && (reader["IsVoted"].ToString() != "1" || (reader["IsVoted"].ToString() != "10"))) && !changingVoteNow)
                        {
                            conn.Close();
                            return false;
                        }

                        hfBallCardTopMargin.Value = "style='margin-top:50px;width:100%'";
                        hfBallTopMargin.Value = "style='margin-top:150px'";
                        divBallot.Visible = false;

                        divAlreadyVoted.Visible = true;
                        divConfirmBallot.Visible = false;
                        divSuccess.Visible = false;
                    }
                }
            }
            conn.Close();
        }
        return false;
    }

    private void doVerification()
    {
        bool mn = false;
        bool em = false;
        string electorId = hfElectorId.Value.Trim();
        bool check = (CheckVoted(electorId));

        if ((alreadyVoted) && (!changingVoteNow))
        {
            AlreadyVotedConfirm.Visible = false;
            AlreadyWvW.Visible = false;
            AlreadyVotedFooter.Visible = false;

            Rotp.Visible = false;
            divBallot.Visible = false;
            divAlreadyVoted.Visible = true;
            divConfirmBallot.Visible = false;
            return;
        }

        string otpTo = hfOTPVia.Value.Trim();
        //string otp = miHelper.getOTP(electionId + electorId);
        if (otpTo == "none" || (string.IsNullOrEmpty(hfEmail.Value) && string.IsNullOrEmpty(hfMobPrefix.Value) && string.IsNullOrEmpty(hfMobile.Value)) || (otpTo == "sms" && (string.IsNullOrEmpty(hfMobPrefix.Value) || string.IsNullOrEmpty(hfMobile.Value))) || (otpTo == "email" && string.IsNullOrEmpty(hfEmail.Value)))
        {
            getCandidates();
            divVerification.Visible = false;
            return;
        }
        string otp = miHelper.getOTP(spkey + hfElectorId.Value);
        //miHelper.log(this, "otp", otp);
        //miHelper.log(this, "otpkey", spkey + hfElectorId.Value);
        if (lbtnSendOTP.CommandArgument == "yes" || otp.StartsWith("-"))
        {
            otp = otp.Replace("-", "");
            string email = string.Empty;
            if ((otpTo == "sms" || otpTo == "both") && (!string.IsNullOrEmpty(hfMobPrefix.Value) && !string.IsNullOrEmpty(hfMobile.Value)))
            {
                if (lbtnSendOTP.CommandArgument == "yes")
                {
                    miHelper.sendMobileOTP(hfMobPrefix.Value.Trim(), hfMobile.Value.Trim(), otp);
                    using(conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        using(cmd = new SqlCommand("update otptable set sentat=@now where otpkey=@otpkey", conn))
                        {
                            cmd.Parameters.AddWithValue("@now", DateTime.UtcNow);
                            cmd.Parameters.AddWithValue("@otpkey", spkey + hfElectorId.Value);
                            cmd.ExecuteNonQuery();
                        }
                        conn.Close();
                    }
                }
                mn = true;
                //lblOTPNote.InnerHtml = "OTP has been successfully sent to your registered email/mobile";
            }
            if ((otpTo == "email" || otpTo == "both") && !string.IsNullOrEmpty(hfEmail.Value))
            {
               var emailTemplate = "<p>Dear Member, <br> <br> Thank you for casting your vote.</p><p>Your One Time Password (OTP) for %electiontitle% is <b>%otp%</b>. <br><br>This is valid for approximately for 2 hours.  You may request new OTP if this gets invalidated. </p><p>%teamname%</p>";
                emailTemplate = emailTemplate
                    .Replace("%electiontitle%", hfElectionTitle.Value)
                    .Replace("%otp%", otp)
                    .Replace("%teamname%", "Thanks and Regards, <br> Support Team, <br> SecuredVoting . Com");
                if (lbtnSendOTP.CommandArgument == "yes")
                {
                    miHelper.sendMailwithdef(hfEmail.Value.Trim(), "OTP for Secured Voting.com", emailTemplate, "OTP");
                    using (conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        using (cmd = new SqlCommand("update otptable set sentat=@now where otpkey=@otpkey", conn))
                        {
                            cmd.Parameters.AddWithValue("@now", DateTime.UtcNow);
                            cmd.Parameters.AddWithValue("@otpkey", spkey + hfElectorId.Value);
                            cmd.ExecuteNonQuery();
                        }
                        conn.Close();
                    }
                }
                em = true;
                email = hfEmail.Value.Trim();
                string emid = email.Split('@')[0];
                string empro = email.Split('@')[1];
                int emidl = email.Length;
                if (emidl > 1)
                {
                    emid = emid.Substring(0, 1);
                    for (int i = 1; i < emidl; i++)
                    {
                        emid += "x";
                    }
                }
                email = emid + "@" + empro;
            }
            if (mn && em)
            {
                lblOTPNote.InnerHtml = "OTP has been successfully sent to your mobile number ending with " + (hfMobile.Value.Trim()).Substring((hfMobile.Value.Trim().Length) - 4, 4) + " and email id " + email;
            }
            else if (mn)
            {
                lblOTPNote.InnerHtml = "OTP has been successfully sent to your mobile number ending with " + (hfMobile.Value.Trim()).Substring((hfMobile.Value.Trim().Length) - 4, 4);
            }
            else
            {
                lblOTPNote.InnerHtml = "OTP has been successfully sent to your email id " + email;
            }
            hfSMSOTP.Value = otp;
            hfSMSOTPSentTimes.Value = "1";
            spnUName.InnerHtml = "Hello " + hfFirstName.Value.Trim();
            divOTPDisclaimer.Visible = false;
            divVerification.Visible = true;
            divBallot.Visible = false;
            Rotp.Visible = false;
            AlreadyVotedContinue.Visible = false;
            AlreadyVotedFooter.Visible = false;
            AlreadyWvW.Visible = false;
        }
        else
        {
            divOTPDisclaimer.Visible = true;
            divBallot.Visible = false;
            AlreadyVotedContinue.Visible = false;
            AlreadyVotedFooter.Visible = false;
            AlreadyWvW.Visible = false;
            Rotp.Visible = false;

        }
    }

    private void getCandidates()
    {
        electionId = hfElectionId.Value.Trim();
        int i = 1;
        string txt = string.Empty;
        string[] votedCandidates;

        using (DataTable dt = new DataTable())
        {
            using (conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (cmd = new SqlCommand("select * from Positions where ElectionId=@electionId order by Hierarchy, id ", conn))
                {
                    cmd.Parameters.AddWithValue("@electionId", electionId);
                    using (sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
                if (dt.Rows.Count < 1)
                {
                    conn.Close();
                    ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Error - Please try again later..',5000)", true);
                    return;
                }
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Id"] != null)
                    {
                        string posId = row["Id"].ToString().Trim();
                        string numPosts = row["NumberOfPosts"].ToString().Trim();
                        string minPosts = row["Min2choose"].ToString().Trim();
                        string posName = row["PositionName"].ToString().Trim();
                        posName = posName.Replace("'", "&#8217");
                        int mxposts, miposts = 0;
                        int.TryParse(numPosts, out mxposts);
                        int.TryParse(minPosts, out miposts);

                        string choicetext = (mxposts > 1 ? " choices" : " choice");
                        if(hfVotingType.Value == "E") {
                            choicetext = (mxposts > 1 ? " candidates" : " candidate");
                        }
                        string selectiontext = "";
                        string tobeselected = "";

                        if (miposts == mxposts)
                        {
                            selectiontext = "Please select " + minPosts + choicetext + "";
                            tobeselected = "" + miposts + " must be selected";

                        }
                        else
                        {
                            selectiontext = "Please select min. of " + minPosts + " or max. of " + numPosts + choicetext + "";
                            tobeselected = "" + miposts + " must be selected. Max upto " + mxposts + "";

                        }
                        if (miposts == 0)
							
						if (electionId == "6688cm2685")
						{
                        selectiontext = " Please select upto " + numPosts + choicetext;
						tobeselected = "You can select up to maximum of " + mxposts + "";      
						}
						else
						{
						selectiontext = " ABSTAIN Enabled for this. You may skip all "+choicetext+".</br> " + "Or you can select upto " + numPosts + choicetext;
                        tobeselected = "You can skip (Abstain) or select up to " + mxposts + "";  
						}
						
						
                       

                        txt += "<div class='row row-pos' style='margin-bottom:0px;'><div class='col s12 m6 offset-m3'><div class='card' style='padding:0px 8px;background: #FFFFFF;    box-shadow: 0px 1px 4px rgba(0, 0, 0, 0.25);border-radius: 12px;'> <div class='row' style='padding:8px 0px;margin:0'><input type='hidden' class='num-posts' value='" + numPosts + "' /><input type='hidden' class='min-posts' value='" + minPosts + "' /><input type='hidden' class='pos-id' value='" + posId + "' /><input type='hidden' class='pos-name'  style='text-align:justify;width:130%;' value='" + posName + "' /><div class='s3 right' style ='width:100%;font-weight:900;overflow-x: auto;'>" + ((hfVotingType.Value == "This-Code-NOTUSED") ? "" : "<span style='font-family:Montserrat, sans-serif, arial;text-align:center;font-size:1.5rem; font-weight: 700;'>" + posName + "</span><span class='new badge' data-badge-caption=''  style='background-color:white; color:#f44336; font-size:1rem;font-weight:800;margin-top: 10px;width:100%;height:100%'>" + selectiontext + "</span>") + "</div><div class='col s9' style='width:100%;margin-left: 10px;margin-top: 10px;'><span class=' spn-selected'> 0</span> Selected Now <br/> (" + tobeselected + ")</div> </div>";
                        electorId = hfElectorId.Value;
                        using (DataTable dtVotedCand = new DataTable())
                        {
                            using (cmd = new SqlCommand("select candidateid from vwvalidvotes where ElectorId=@Electorid Order By candidateid", conn))
                            {
                                cmd.Parameters.AddWithValue("@posId", posId);
                                cmd.Parameters.AddWithValue("@Electorid", electorId);
                                using (sda = new SqlDataAdapter(cmd))
                                {
                                    sda.Fill(dtVotedCand);
                                    votedCandidates = dtVotedCand.Rows.OfType<DataRow>().Select(k => k[0].ToString()).ToArray();
                                }
                            }
                        }

                            using (DataTable dtCand = new DataTable())
                        {
                            using (cmd = new SqlCommand("select * from Candidates where PosId=@posId " + (RandomCandidates == "y" ? " ORDER BY NEWID()" : " Order By Hierarchy, ID"), conn))
                            {
                                cmd.Parameters.AddWithValue("@posId", posId);
                                using (sda = new SqlDataAdapter(cmd))
                                {
                                    sda.Fill(dtCand);
                                }
                            }
                            if (dtCand.Rows.Count < 1)
                            {
                                conn.Close();
                                ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Error - Please try again later..',5000)", true);
                                return;
                            }
                            foreach (DataRow candidate in dtCand.Rows)
                            {
                                if (candidate["Id"] != null)
                                {
                                    string id = candidate["Id"].ToString().Trim();
                                    string fName = candidate["FirstName"].ToString().Trim();
                                    string lName = candidate["LastName"].ToString().Trim();
                                    string photoURL = candidate["UrlPhoto"].ToString().Trim();
                                    string symbolURL = candidate["UrlSymbol"].ToString().Trim();
                                    string moreinfo = candidate["MoreInfo"].ToString().Trim();                                 
                                    string isChecked = ((Array.IndexOf(votedCandidates, id) >= 0) ? "checked" : "");
                                     isChecked = ((votedCandidates.Contains(id)) ? "checked" : "");
                                    txt += "<div class='row valign-wrapper' style='margin:0;'><div class='col s2'><img src='" + symbolURL + "'' class='rounded materialboxed ballot-img-col' /></div><div class='col s6 '><label for='cb" + i + "' style='font-size:15px;color:black;cursor:pointer'>" + fName + " " + lName + "</label></div><div class='col s2'><img src='" + photoURL + "' class='rounded materialboxed ballot-img-col' /></div><div class='input-field col s2' style='margin-top:0px'><input type='checkbox' "+ isChecked + " id='cb" + i + "' name='" + posId + "' value='" + id + "' class='cb' /><label for='cb" + i + "'></label></div></div><div class='row center-align' style='text-align:justify'> " + moreinfo + " </div><div class='row center-align'><div class='divider' style='margin:8px 0px;'></div></div>";
                                    i++;
                                }
                            }

                            if (hfIsVoterComments.Value.Trim() == "y")
                            {
                                txt += "<label for='votercomments' style='font-size:1.1rem;color:black;'   >Reason for your voted choice / Comments (optional):  </label>";
                                txt += "<textarea type = 'textarea'maxlength='200' class='commentbox' id = 'votercomments" + posId + "' name = 'voterComments" + posId + "' value='' style='border-color:red;line-height:30px;width:93%;margin-bottom:10px;' > </textarea >";
                            }  

                            if (hfIsNOTA.Value.Trim() == "y")
                            {
                                txt += "<div class='row' style='margin:0;'><div class='col s2'><img src='/images/Secured_Voting_logo_421x414.png' class='rounded materialboxed ballot-img-col' /></div><div class='col s6 center nota-text'>Abstain/NOTA (None Of The Above)</div><div class='col s2'><img src='/Candidates/Photos/nota.jpg' class='rounded materialboxed ballot-img-col' /></div><div class='input-field col s2' style='margin-top:0px'><input type='checkbox' id='cb" + i + "' name='" + posId + "' value='nota' class='cb cb-nota' /><label for='cb" + i + "'></label></div></div><div class='divider' style='margin:8px 0px;'></div>";
                                i++;
                            }
                            txt += "<div class='row' style='margin:0;'><div class='col s7'><span class=' spn-selected'> </span>" + " Selected Now</div><div class='col s5 right-align'><span class='spn-clear blue-text' style='cursor:pointer;'> Clear Selection</span></div></div><div class='divider' style='margin:8px 0px;'></div>";
                            txt += "</div></div></div>";
                        }
                    }
                }
                conn.Close();
            }
        }
        litBallot.Text = txt;
        divBallot.Visible = true;
        AlreadyVotedContinue.Visible = true;
        AlreadyVotedFooter.Visible = true;
        Rotp.Visible = true;
        // divConfirmBallot.Visible = true;
        AlreadyWvW.Visible = true;
        divDownloadBallotAck.Visible = false;
    }

    protected void lbtnResend_Click(object sender, EventArgs e)
    {
        try
        {
            string mobPrefix = hfMobPrefix.Value.Trim();
            string mobile = hfMobile.Value.Trim();
            string otp = miHelper.getOTP(spkey + hfElectorId.Value);
            otp.Replace("-", "");
            int otpSentTimes;
            int.TryParse(hfSMSOTPSentTimes.Value.Trim(), out otpSentTimes);
            if (otpSentTimes >= 5)
            {
                ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('You have reached maximum try to resend OTP.',5000);", true);
                return;
            }
            string otpTo = hfOTPVia.Value.Trim();
            if (otpTo == "sms" || otpTo == "both")
            {
                miHelper.sendMobileOTP(hfMobPrefix.Value.Trim(), hfMobile.Value.Trim(), otp);
                //lblOTPNote.InnerHtml = "OTP has been successfully sent to your registered email/mobile";
            }
            if (otpTo == "email" || otpTo == "both")
            {
                otp = otp.Replace("-"," ");
				
				var emailTemplate = "<p>Dear Member <br><br> Your OTP for eVoting is <b>%otp%</b></p><p> This is valid for 2 hours. If this gets invalidated you may request new OTP.</p><p>Thanks and Regards <br> Support Team</p><p>%teamname% </p>";
                emailTemplate = emailTemplate.Replace("%otp%", otp).Replace("%teamname%", "Secured Voting.com");
                miHelper.sendMailwithdef(hfEmail.Value.Trim(), "OTP for Secured Voting.com", emailTemplate,"OTP");
            }
            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Your OTP has been Resent successfully.',5000);", true);
            otpSentTimes++;
            hfSMSOTPSentTimes.Value = otpSentTimes.ToString();
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB01-Something went wrong. Please try again. EC002',3000);", true);
            ClientScript.RegisterStartupScript(GetType(), "log", "console.log('Exc: " + ex.Message + "')", true);
        }
    }

    protected void lbtnVerify_Click(object sender, EventArgs e)
    {
        try
        {
            string userOTP = tbOTP.Text.Trim();
            if (!miHelper.verifyOTP(spkey + hfElectorId.Value, userOTP))
            {
                ClientScript.RegisterStartupScript(GetType(), "error", "$(document).ready(function(){$('#" + tbOTP.ClientID + "').addClass('invalid').focus();});", true);
                return;
            }/*
            string mobPrefix = hfMobPrefix.Value.Trim();
            string mobile = hfMobile.Value.Trim();
            string otp = hfSMSOTP.Value.Trim();
            int otpsubmitTimes;
            int.TryParse(hfOTPEnteredTimes.Value.Trim(), out otpsubmitTimes);
            otpsubmitTimes++;
            if (otp != userOTP)
            {
                if (otpsubmitTimes >= 5)
                {
                    ClientScript.RegisterStartupScript(GetType(), "alert", "$(document).ready(function(){modalAlert('<table><tr><td>Warning</td><td><i class=\"fa fa-exclamation-triangle\" aria-hidden=\"true\" style=\"color:#f5de16;font-size:1em;float:right\"></i></td></tr></table>','You have entered incorrect OTP for maximum tries. To generate new OTP, visit your polling link again');});", true);
                    return;
                }
                hfOTPEnteredTimes.Value = otpsubmitTimes.ToString();
                ClientScript.RegisterStartupScript(GetType(), "error", "$(document).ready(function(){$('#" + tbOTP.ClientID + "').addClass('invalid').focus();});", true);
                return;
            }*/
            divVerification.Visible = false;
            getCandidates();
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast(\"MB02-Something went wrong. Please try again. EC003\",3000);", true);
            ClientScript.RegisterStartupScript(GetType(), "log", "console.log(\"Exc: " + ex.Message + "\")", true);
        }
    }

    protected void btnContinue_Click(object sender, EventArgs e)
    {    
        
        try
        {
            
            electionId = hfElectionId.Value.Trim();
            alreadyVoted = (hfAlreadyVoted.Value.Trim() == "1" || hfAlreadyVoted.Value.Trim() == "10");
            allowChangeVote = (hfAllowChange.Value == "y");
            changingVoteNow = (hfAllowChange.Value == "y" && hfAlreadyVoted.Value == "1");
            AlreadyVotedContinue.Visible = false;
            AlreadyVotedConfirm.Visible = false;
            AlreadyVotedFooter.Visible = false;
            AlreadyWvW.Visible = false;
            Rotp.Visible = false;

            if (hfAckB4Confirm.Value == "y")
            {
                btnDwnldPreviewTop.Visible = true;
                btnDwnldPreviewBottom.Visible = true;
            }
            else
            {
                btnDwnldPreviewTop.Visible = false;
                btnDwnldPreviewBottom.Visible = false;
            }

            int i = 1;
            string txt = string.Empty;
            
            using (DataTable dt = new DataTable())
            {
                using (conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("select * from Positions where ElectionId=@electionId order by Hierarchy, id", conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        using (sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                        }
                    }
                    if (dt.Rows.Count < 1)
                    {
                        conn.Close();
                        ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Error - Please try again later..',5000)", true);
                        return;
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Id"] != null)
                        {
                            string posId = row["Id"].ToString().Trim();
                            string numPosts = row["NumberOfPosts"].ToString().Trim();
                            string minPosts = row["Min2choose"].ToString().Trim();
                            string posName = row["PositionName"].ToString().Trim();
                            posName = posName.Replace("'", "&#8217");

                            int mxposts, miposts = 0;
                            int.TryParse(numPosts, out mxposts);
                            int.TryParse(minPosts, out miposts);
                            string choicetext = (mxposts > 1 ? "Choices " : "Choice ");
                            if(hfVotingType.Value == "E") {
                                choicetext = (mxposts > 1 ? " Candidates" : " Candidate");
                            }
                              cretetable += "<table border='0' style='width: 100%;'>";
                             cretetable += "<tr> <td  >" + posName + "</td></tr></table><table  border='0' style='width: 100%;'>";

                            txt += "<div class='row row-pos' style='margin-bottom:0px;'><div class='col s12 m6 offset-m3'><div class='card' style='padding:0px 8px;border-left: 5px solid rgb(103, 58, 183);margin-top:25px;'> <div class='row' style='padding:8px 0px;margin:0'><input type='hidden' class='num-posts' value='" + "Your Selected " + choicetext + "' /><input type='hidden' class='min-posts' value='" + minPosts + "' /><input type='hidden' class='pos-id' value='" + posId + "' /><input type='hidden' class='pos-name' style='text-align:justify;' value='" + posName + "' /><div class='s12' style=' line-height:1;font-weight:600;'>" + ((hfVotingType.Value != "E") ? "" : "<span class='new badge' data-badge-caption='' style='background-color:#f44336;float:right;margin-right:200px;width:40%;font-weight:600;'>" + "Your Selected " + choicetext + " </span>") + "</div><div class='col s12' style='text-align:justify'><span style='font-family:Montserrat, sans-serif, arial;text-align:justify;'>" + posName + "</span><br /></div> </div> <div class='divider' style='margin:8px 0px;'></div>";
                            using (DataTable dtCand = new DataTable())
                            {
                                try
                                {
                                    string[] candidates = Request.Form[posId].Split(',');
                                    tblvotercomments = " ";


                                    if (hfIsVoterComments.Value.Trim() == "y")
                                    {
                                        try
                                        {                                        
                                           tblvotercomments = Request.Form["votercomments" + posId];
                                            if (tblvotercomments != "")
                                            {
                                                tblvotercomments = Regex.Replace(tblvotercomments, @"'[^']+'(?=!\w+)", "");
                                                tblvotercomments = tblvotercomments.Replace("<", " ");
                                                tblvotercomments = tblvotercomments.Replace("javascript:", " ");
                                                tblvotercomments = tblvotercomments.Replace(">", " ");
                                                tblvotercomments = tblvotercomments.Replace("/", " ");
                                                tblvotercomments = tblvotercomments.Trim();
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                            tblvotercomments = "Html Tags found: Reason or Comments truncated. Please re-enter your reason without any HTML or SCRIPT tags. Thanks.";

                                            //tblvotercomments = ex.Message;
                                            //int messageLength = tblvotercomments.Length;
                                            //int reqChar = messageLength - 103;
                                            //if (messageLength > 103)
                                            //{
                                            //    tblvotercomments = tblvotercomments.Substring(100, reqChar);
                                            //    tblvotercomments += "   Note: html tag detected and truncated ";
                                            //}                                            
                                            //    tblvotercomments = Regex.Replace(tblvotercomments, @"'[^']+'(?=!\w+)", "");
                                            //    tblvotercomments = tblvotercomments.Replace("<", " ");
                                            //    tblvotercomments = tblvotercomments.Replace("javascript:", " ");
                                            //    tblvotercomments = tblvotercomments.Replace(">", " ");
                                            //    tblvotercomments = tblvotercomments.Replace("/", " ");
                                            //    tblvotercomments = tblvotercomments.Trim();                                                
                                        }
                                   }
                                        
                                    
                                    for (i = 0; i < candidates.Length; i++)
                                    {
                                        string candidateId = candidates[i];
                                        if (candidateId == "nota")
                                        {
                                            txt += "<div class='row' style='margin:0;'><div class='col s2'><img src='/images/Secured_Voting_logo_421x414.png' width='60' height='60' class='rounded materialboxed' /></div><div class='col s6 center nota-text'>Abstain/NOTA (None Of The Above)</div><div class='col s2'><img src='/Candidates/Photos/nota.jpg' width='60' height='60' class='rounded materialboxed' /></div><div class='input-field col s2' style='margin-top:0px'><input type='checkbox' id='cb" + i + "' name='c" + posId + "' value='nota' class='cb cb-nota' checked='checked' style='display:none;' /></div></div><div class='divider' style='margin:8px 0px;'></div>";
                                        }
                                        else
                                        {
                                            using (cmd = new SqlCommand("select top(1) * from Candidates where Id=@candidateId", conn))
                                            {
                                                cmd.Parameters.AddWithValue("@candidateId", candidateId);
                                                using (reader = cmd.ExecuteReader())
                                                {
                                                    reader.Read();
                                                    if (reader.HasRows)
                                                    {


                                                        string id = reader["Id"].ToString().Trim();
                                                        string fName = reader["FirstName"].ToString().Trim();
                                                        string lName = reader["LastName"].ToString().Trim();
                                                        string photoURL = reader["UrlPhoto"].ToString().Trim();
                                                        string symbolURL = reader["UrlSymbol"].ToString().Trim();
                                                        string currentsite = "https://securedvoting.com";
                                                        string tick = "https://securedvoting.com/images/TickMark.png";

                                                        cretetable += "<tr> <td> <img src='" + currentsite + symbolURL + "' width='60' height='60' class='rounded materialboxed' />  </td><td>" + fName + " " + lName + "</td><td><img src='" + currentsite + photoURL + "' width='60' height='60' class='rounded materialboxed' /></td> <td><img src='" + tick + "' width='30' height='30' class='rounded materialboxed' /></td></tr>";
                                                        txt += "<div class='row' style='margin:0;'><div class='col s2'><img src='" + symbolURL + "' width='60' height='60' class='rounded materialboxed' /></div><div class='col s6 center'>" + fName + " " + lName + "</div><div class='col s2'><img src='" + photoURL + "' width='60' height='60' class='rounded materialboxed' /></div><div class='input-field col s2' style='margin-top:0px'><input type='checkbox' id='cb" + i + "' name='c" + posId + "' value='" + id + "' class='cb' checked='checked' style='display:none;' /></div></div><div class='divider' style='margin:8px 0px;'></div>";

                                     if (hfIsVoterComments.Value.Trim() == "y")
                                        {
                                         
                                          txt += "<label for='votercomments' style='font-size:1.1rem;color:black;'   >Reason Entered:  </label>";
                                          txt += "<div class='row' style='border-color:red; line-height:22px; height:100%;width:93%; margin-bottom:10px; maxlength:190;'><textarea  id='lblvotercomments" + i + "' name='votcomments" + posId + "'>" + tblvotercomments + "</textarea></div>";
                                        }
                                     
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    string dottedline = "<img src = 'https://securedvoting.com/images/dottedline.PNG'";
                                    txt += "</div></div></div>";                                 
                                    cretetable += "</table> <br/> <div>" + dottedline + "</div>";
                                }
                                catch (Exception ex)
                                {
                                    // Error for ZERO candidates selected - Catch only, Do nothing
                                    string dottedline = "<img src = 'https://securedvoting.com/images/dottedline.PNG'";
                                    txt += "</div></div></div></div>";
                                    cretetable += "</table><br/> <br/> <div>" + dottedline + "</div>";
                                }
                            }
                        }
                    }
                    conn.Close();
                }
            }
            
            divBallot.Visible = false;
            pdfcontent= txt;
            hfpdfcont.Value= cretetable;
            litConfirmBallot.Text = txt;
            litSuccessBallot.Text = txt;
            divConfirmBallot.Visible = true;
            litBallot.Text = string.Empty;

            generateBallotPreview();

        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB03-Something went wrong. Please try again. EC004',3000);", true);
            ClientScript.RegisterStartupScript(GetType(), "log", "console.log('Exc: " + ex.Message + "')", true);
        }
    }
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        string[] candidates;
        
        DateTime startAtD, endAtD, preEnd;
        TimeZoneInfo electzi;
      
			DateTime.TryParse(hfStartAt.Value, out startAtD);
            DateTime.SpecifyKind(startAtD, DateTimeKind.Utc);
            DateTime.TryParse(hfEndAt.Value, out endAtD);
            DateTime.SpecifyKind(endAtD, DateTimeKind.Utc);


            using (conn = new SqlConnection(connStr))
            {
                conn.Open();
                     int VotesPerIP = 1;
					 electionId = hfElectionId.Value;

            using (cmd = new SqlCommand("select endat from elections where Id=@electionId", conn))
           {
                electionId = hfElectionId.Value;
				cmd.Parameters.AddWithValue("@electionId", electionId);
                using (reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    if (reader.HasRows)
                    {
					
		//	 DateTime.TryParse(reader["endat"].ToString().Trim(), out endAtD);
//DateTime.TryParse(endat, out endAtD);
                
						if (endAtD < DateTime.UtcNow)
						{
							divConfirmBallot.Visible = false;
							divSuccess.Visible = false;
							ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Election already ended',3000);", true);
							return;
						}

                }
                }
                conn.Close();
            }
			}






            if (endAtD < DateTime.UtcNow)
            {
                divConfirmBallot.Visible = false;
                divSuccess.Visible = false;
                ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Election already ended',3000);", true);
                return;
            }
            int weight = 1;
            electionId = hfElectionId.Value.Trim();
            string electorId = hfElectorId.Value.Trim();
            alreadyVoted = (hfAlreadyVoted.Value.Trim() == "1"  || hfAlreadyVoted.Value.Trim() == "10");
            allowChangeVote = (hfAllowChange.Value == "y");
            changingVoteNow = (hfAllowChange.Value == "y" && hfAlreadyVoted.Value == "1");
            CheckVotedtoConfirm();
            if (alreadyVoted && !changingVoteNow)

            {
                divConfirmBallot.Visible = false;
                divSuccess.Visible = false;
                ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('You have already cast vote for this Election',3000);", true);
                return;
            }

            using (conn = new SqlConnection(connStr))
            {
                conn.Open();
                checkvotedIP(hfElectionId.Value);
                conn.Close();
            }
            if ((checkipexist == "y" && hfRestrictVotingIP.Value == "y" && !changingVoteNow))
            {
                AlreadyVotedConfirm.Visible = false;
                AlreadyWvW.Visible = false;
                AlreadyVotedFooter.Visible = false;

                Rotp.Visible = false;
                divBallot.Visible = false;
                divAlreadyVoted.Visible = true;
                divConfirmBallot.Visible = false;
                divSuccess.Visible = false;
                
                divConfirmBallot.Visible = false;
                divSuccess.Visible = false;
                ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Max limit reached for this IP. Please contact your organization administrator if you have any further questions. Thank you.',3000);", true);
                return;
            }

            if (changingVoteNow)
            {
                using (conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (cmd = new SqlCommand("Update ElectorVotes Set IsValid=0 where electorId=@electorId and ElectionId=@electionId", conn))
                    {
                        cmd.Parameters.AddWithValue("@electorId", electorId);
                        cmd.Parameters.AddWithValue("@electionId", electionId);

                        if (cmd.ExecuteNonQuery() < 1)
                        {
                            conn.Close();
                            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB05A-Something went wrong. Please contact our admin.',8000);", true);
                            return;
                        }
                    }
                }
            }

            int i = 1;
            string txt = string.Empty;
            using (DataTable dt = new DataTable())
            {
                using (conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("select top(1) VotingWeight from Electorsdata where Id=@electorId and ElectionId=@electionId", conn))
                    {
                        cmd.Parameters.AddWithValue("@electorId", electorId);
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        using (reader = cmd.ExecuteReader())
                        {
                            reader.Read();
                            if (reader.HasRows)
                            {
                                Session["weight"] = reader["VotingWeight"].ToString();
                                int.TryParse(reader["VotingWeight"].ToString(), out weight);
                            }
                        }
                    }
                    using (cmd = new SqlCommand("select * from Positions where ElectionId=@electionId order by Hierarchy, id", conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        using (sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                        }
                    }
                    if (dt.Rows.Count < 1)
                    {
                        conn.Close();
                        ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('Error - Please try again later..',5000)", true);
                        return;
                    }
                     updatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                     updatedIP = Request.UserHostAddress;
                    updatedIP = (updatedIP == "::1" ? "LocalHost" : updatedIP);
                    string votingweight = Session["weight"].ToString();

                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Id"] != null)
                        {
                            string posId = row["Id"].ToString().Trim();
                            voterComments = " ";
                            using (DataTable dtCand = new DataTable())
                            {
                                try
                                {
                                    
                                    candidates = Request.Form["c" + posId].Split(',');

                                    if (hfIsVoterComments.Value.Trim() == "y")
                                    {
                                        try
                                        {
                                            voterComments = Request.Form["votcomments" + posId];
                                            if (voterComments != "")
                                            {
                                                voterComments = Regex.Replace(voterComments, @"'[^']+'(?=!\w+)", "");
                                                voterComments = voterComments.Replace("<", " ");
                                                voterComments = voterComments.Replace("javascript:", " ");
                                                voterComments = voterComments.Replace(">", " ");
                                                voterComments = voterComments.Replace("/", " ");
                                                voterComments = voterComments.Replace("Please re-enter your reason without any HTML or SCRIPT tags. Thanks.", " ");  
                                                voterComments = voterComments.Trim();

                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            voterComments = "Html tags found: Reason or Comments truncated."; 

                                            //voterComments = ex.Message;
                                            //int messageLength = voterComments.Length;
                                            //int reqChar = messageLength - 103;
                                            //if (messageLength > 103)
                                            //{
                                            //    voterComments = voterComments.Substring(100, reqChar);
                                            //    voterComments += "  Note: html tag detected and truncated";
                                            //}
                                            //      tblvotercomments = tblvotercomments.Truncate(2);                          
                                            //    voterComments = Regex.Replace(voterComments, @"'[^']+'(?=!\w+)", "");
                                            //    voterComments = voterComments.Replace("<", " ");
                                            //    voterComments = voterComments.Replace("javascript:", " ");
                                            //    voterComments = voterComments.Replace(">", " ");
                                            //    voterComments = voterComments.Replace("/", " ");
                                            //    voterComments = voterComments.Trim();                                        
                                        }
                                    }
                                    else
                                    {
                                        voterComments = "";
                                    }

                                    for (i = 0; i < candidates.Length; i++)
                                    {
                                        string candidateId = candidates[i];
                                        for (int j = 0; j < 1; j++)
                                        {
                                            string q = "insert into ElectorVotes (OrgId,ElectionId,PosId,CandidateId,ElectorId,UpdatedAt,UpdatedIP,VotedWeight, Comments) values (@orgId,@electionId,@posId,@candidateId,@electorId,@updatedAt,@updatedIP,@votingweight,@voterComments)";
                                            if(hfIsEncryptedVotes.Value == "y")
                                            {
                                                q = "insert into ElectorVotes (OrgId,ElectionId,PosId,CandidateId,ElectorId,UpdatedAt,UpdatedIP,VotedWeight, Comments) values (@orgId,@electionId,@posId,@candidateId,HASHBYTES('SHA2_512', @electorId+CAST(@salt AS NVARCHAR(max))),@updatedAt,@updatedIP,@votingweight,@voterComments)";
                                            }
                                            using (cmd = new SqlCommand(q, conn))
                                            {
                                                cmd.Parameters.AddWithValue("@orgId", hfOrgId.Value.Trim());
                                                cmd.Parameters.AddWithValue("@electionId", electionId);
                                                cmd.Parameters.AddWithValue("@posId", posId);
                                                cmd.Parameters.AddWithValue("@candidateId", candidateId);
                                                cmd.Parameters.AddWithValue("@electorId", hfElectorId.Value.Trim());
                                                cmd.Parameters.AddWithValue("@updatedAt", updatedAt);
                                                cmd.Parameters.AddWithValue("@updatedIP", updatedIP);
                                                cmd.Parameters.AddWithValue("@votingweight", votingweight);
                                                cmd.Parameters.AddWithValue("@voterComments", voterComments);
                                                if(hfIsEncryptedVotes.Value == "y")
                                                {
                                                    cmd.Parameters.AddWithValue("@salt", "mippaetovetlas");
                                                }

                                                if (cmd.ExecuteNonQuery() != 1)
                                                {
                                                    conn.Close();
                                 ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB04-Something went wrong. Please contact our admin EC005',8000);", true);
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // No candidate selected - Do nothing
                                }
                            }
                        }
                    }
                    hfvotedip.Value = updatedIP;
                    hfvotedtime.Value = updatedAt;
                    using (cmd = new SqlCommand("update Electorsdata set IsVoted=1,VotedAt=@votedAt,VotedIP=@votedIP where Id=@electorId and ElectionId=@electionId", conn))
                    {
                        cmd.Parameters.AddWithValue("@electorId", hfElectorId.Value.Trim());
                        cmd.Parameters.AddWithValue("@votedAt", updatedAt);
                        cmd.Parameters.AddWithValue("@votedIP", updatedIP);
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        if (cmd.ExecuteNonQuery() != 1)
                        {
                            conn.Close();
                            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB05-Something went wrong. Please contact our admin EC006',8000);", true);
                            return;
                        }
                    }
                    hfAlreadyVoted.Value = "1";
                    string voted = "0";
                    using (cmd = new SqlCommand("select count(id) as voted from electorsdata where electionid=@eid and isvoted in ('1','10')", conn))
                    {
                        cmd.Parameters.AddWithValue("@eid", electionId);
                        using (reader = cmd.ExecuteReader())
                        {
                            reader.Read();
                            if (reader.HasRows)
                            {
                                voted = reader["voted"].ToString().Trim();
                            }
                        }
                    }
                    string registered = "0";
                    using (cmd = new SqlCommand("select count(id) as voted from electorsdata where electionid=@eid", conn))
                    {
                        cmd.Parameters.AddWithValue("@eid", electionId);
                        using (reader = cmd.ExecuteReader())
                        {
                            reader.Read();
                            if (reader.HasRows)
                            {
                                registered = reader["voted"].ToString().Trim();
                            }
                        }
                    }
                    conn.Close();
                    bqResult.InnerHtml = voted + " of " + registered + "members are cast their vote for this election including you.";
                }
            }
            divConfirmBallot.Visible = false;
            divSuccess.Visible = true;
            downloadmyballot = hfDownloadMyBallot.Value;
            if (downloadmyballot == "y" && hfElectionId.Value != "2214ion548")
            {
                divDownloadBallotAck.Visible = true;
            }
            else
            {
                divDownloadBallotAck.Visible = false;
            }
            divBallot.Visible = true;

            if (hfballotack.Value =="y")
            {
                sendballotACk();
            }
            if (hfbasicack.Value == "e" || hfbasicack.Value == "b")
            {
                 sendbasicACk();
            }
        
            if (hfbasicack.Value == "s" || hfbasicack.Value == "b")
            {
                sendbasicACkSms();
            }
        // }
        // catch (Exception ex)
        // {
        //     ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB06-Something went wrong. Please try again. EC007',3000);", true);
        //     ClientScript.RegisterStartupScript(GetType(), "log", "console.log(\"Exc: " + ex.Message + "\")", true);
        // }
    }
    protected void lbtnGetUser_Click(object sender, EventArgs e)
    {
        try
        {
            string eid = tbEID.Text.Trim();
            string mid = tbMID.Text.Trim();
            string spkey = string.Empty;
            using (conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (cmd = new SqlCommand("select top(1) * from electorsdata where electionid=@eid and electorid=@mid", conn))
                {
                    cmd.Parameters.AddWithValue("@eid", eid);
                    cmd.Parameters.AddWithValue("@mid", mid);
                    using (reader = cmd.ExecuteReader())
                    {
                        reader.Read();
                        if (!reader.HasRows)
                        {
                            conn.Close();
                            ClientScript.RegisterStartupScript(GetType(), "alert", "$(document).ready(function(){modalAlert('<table><tr><td>Invalid Credentials</td><td><i class=\"fa fa-exclamation-triangle\" aria-hidden=\"true\" style=\"color:#f5de16;font-size:1em;float:right\"></i></td></tr></table>','You have entered Election ID / Member ID that is incorrect / expired')});", true);
                            return;
                        }
                        spkey = reader["specialkey"].ToString().Trim();
                    }
                }
                using (cmd = new SqlCommand("select top(1) * from electionoptions where id=@eid", conn))
                {
                    cmd.Parameters.AddWithValue("@eid", eid);
                    using (reader = cmd.ExecuteReader())
                    {
                        reader.Read();
                        if (!reader.HasRows)
                        {
                            conn.Close();
                            ClientScript.RegisterStartupScript(GetType(), "alert", "$(document).ready(function(){modalAlert('<table><tr><td>Invalid Election</td><td><i class=\"fa fa-exclamation-triangle\" aria-hidden=\"true\" style=\"color:#f5de16;font-size:1em;float:right\"></i></td></tr></table>','You have entered Election ID / Member ID that is incorrect / expired')});", true);
                            return;
                        }
                        if (reader["commonlink"] != null && reader["commonlink"].ToString() != "y")
                        {
                            conn.Close();
                            ClientScript.RegisterStartupScript(GetType(), "alert", "$(document).ready(function(){modalAlert('<table><tr><td>Not Available</td><td><i class=\"fa fa-exclamation-triangle\" aria-hidden=\"true\" style=\"color:#f5de16;font-size:1em;float:right\"></i></td></tr></table>','Sorry! Your election is not configured for open ballot. Contact your election administrator or visit " + Request.Url.Scheme + "://" + Request.Url.Authority + "/GetUniqueLink.aspx to get your voting link.')});", true);
                            return;
                        }
                    }
                }
                conn.Close();
            }
            Response.Redirect("/ballot.aspx?key=" + spkey);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB07-Something went wrong. Please try again. EC009');", true);
        }
    }
    protected void lbtnSendOTP_Click(object sender, EventArgs e)
    {
        lbtnSendOTP.CommandArgument = "yes";
        AlreadyVotedContinue.Visible = false;

        AlreadyWvW.Visible = false;
        divOTPDisclaimer.Visible = false;
        getElection();
        try
        {
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB08-Something went wrong. Please try again. EC010');", true);
        }
    }
    private void CheckVotedtoConfirm()
    {
        string electorId = hfElectorId.Value.Trim();
        bool check = (CheckVoted(electorId));

        if ((alreadyVoted) && (!changingVoteNow))
        {
            AlreadyVotedConfirm.Visible = false;
            AlreadyWvW.Visible = false;
            AlreadyVotedFooter.Visible = false;

            Rotp.Visible = false;
            divBallot.Visible = false;
            divAlreadyVoted.Visible = true;
            divConfirmBallot.Visible = false;
            divSuccess.Visible = false;
            return;
        }
    }

    private void sendbasicACk()
    {
       if(!string.IsNullOrEmpty(hfEmail.Value))
            {
            var emailTemplate = "<p>Dear Member, <br><br> Thank you for casting your vote. <br><br> Your vote has been successfully registered and counted for the voting event ID: %electionid% - %electiontitle% . <p>%teamname%</p>";
            emailTemplate = emailTemplate
			
               .Replace("%electionid%", hfElectionId.Value)
			   .Replace("%electiontitle%", hfElectionTitle.Value)
               .Replace("%teamname%", "Best Regards <br> Support Team <br> www.securedvoting.com  <br><br> Online & Manual Voting Solution providers for - Company Resolutions | Association Elections | General Survey | Bylaw Amendment | And More...");
			   string ackSubj = "Vote Cast Acknowledgement for " + hfElectionId.Value + " - " + hfElectionTitle.Value;
            miHelper.sendMail(hfEmail.Value.Trim(), ackSubj, emailTemplate);
        }
        if (!string.IsNullOrEmpty(hfMobPrefix.Value) && !string.IsNullOrEmpty(hfMobile.Value))
        {
            string msg = "Thank you for voting. Your choices registered successfully for event id: " + hfElectionId.Value;
          //  miHelper.sendMobileAck(hfMobPrefix.Value.Trim(), hfMobile.Value.Trim(), msg);
        }
    }

    private void sendbasicACkSms()
    {
        if (!string.IsNullOrEmpty(hfMobPrefix.Value) && !string.IsNullOrEmpty(hfMobile.Value))
        {
            string electionTitle = hfElectionTitle.Value.Trim();
            if (electionTitle.Length > 29)
            {
                electionTitle = electionTitle.Substring(0, 26) + "...";
            }
            
            string message = string.Format(@"Your vote has been successfully casted for {0}
-iNodesys", electionTitle);
            miHelper.sendSMS(hfMobPrefix.Value.Trim(), hfMobile.Value.Trim(), message);
            
            // string msg = "Thank you for voting. Your choices registered successfully for event id: " + hfElectionId.Value;
            //  miHelper.sendMobileAck(hfMobPrefix.Value.Trim(), hfMobile.Value.Trim(), msg);
        }
        else if (hfElectionId.Value == "3543lth173")
        {
            sendbasicACk();
        }
    }
    
    private void sendballotACk()
    {
        string host = HttpContext.Current.Request.Url.Host;
        string langpath = "../../ballotack/ballotack.html";
        string body = File.ReadAllText(HttpContext.Current.Server.MapPath(langpath));
        string logourl = "<img src='https://securedvoting.com" + hfOrgLogoURL.Value + "'  height='50' margin-top='30px' margin-left='10px' />";
        body = body.Replace("%content%", hfpdfcont.Value).Replace("%votedno%", hfVotedNo.Value).Replace("%electionName%",hfElectionTitle.Value).Replace("%logoURL%", logourl).Replace("%OrgName%", hfOrgName.Value);
        body = body.Replace("%electiontimezone%", hfTimeZone.Value).Replace("%Voting Event Id%", hfElectionId.Value);
        string poweredBy = (hfOrgId.Value == "ORG3986164" ? " Al Bastaki Training and Consutation " : " SecuredVoting.Com -  Online Voting Solution Providers");
        string poweredByLogo = (hfOrgId.Value == "ORG3986164" ? "/Organisation/albastaki.png" : "/images/Result-Certified.png");
        poweredByLogo = "<img src='https://securedvoting.com" + poweredByLogo + "'  height='50px' margin-top='30px' margin-left='10px' />";
        
        if (hfTimeZone.Value != null)
        {
            string timeZone = hfTimeZone.Value;
            DateTime updatedTime = Convert.ToDateTime(updatedAt);

            try
            {

                TimeZoneInfo electionZone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
                DateTime electionZoneTime = TimeZoneInfo.ConvertTimeFromUtc(updatedTime, electionZone);
                updatedAt = electionZoneTime.ToString("MMM-dd-yyyy hh:mm tt");
            }
            catch
            {
                //checktzname = checktzname.Substring(12, checktzname.Length - 12);
                //checktzname = TZConvert.RailsToWindows(checktzname);
                if (timeZone.StartsWith("(U"))
                {
                    checktzname = timeZone.Substring(12, timeZone.Length - 12);
                    checktzname = TZConvert.RailsToWindows(checktzname);
                }
                else
                {
                    checktzname = TZConvert.RailsToWindows(timeZone);
                }
                TimeZoneInfo electionZone = TimeZoneInfo.FindSystemTimeZoneById(checktzname);
                DateTime electionZoneTime = TimeZoneInfo.ConvertTimeFromUtc(updatedTime, electionZone);
                updatedAt = electionZoneTime.ToString("MMM-dd-yyyy hh:mm tt");

            }
        }

        body = body.Replace("%votedip%", hfvotedip.Value).Replace("%votedtime%", updatedAt)
            .Replace("%poweredBy%", poweredBy)
            .Replace("%poweredByLogo%", poweredByLogo);


        var emailTemplate = "<p>Dear Member, <br><br> Thank you for casting your vote. <br><br> Your vote has been successfully registered and counted for the voting event ID: %electionid% - %electiontitle% . <p>%teamname%</p>";
        emailTemplate = emailTemplate
            .Replace("%electionid%", hfElectionId.Value)
            .Replace("%electiontitle%", hfElectionTitle.Value)
            .Replace("%teamname%", "Best Regards <br> Support Team <br> www.securedvoting.com <br><br> Online and Hybrid Voting Solution providers for - Company Resoltions | Associaiton Elections | General Survey | And More...")
            .Replace("%poweredBy%", poweredBy)
            .Replace("%poweredByLogo%", poweredByLogo);
        

        Literal litResultDummy = new Literal();
        litResultDummy.Text = body;
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        litResultDummy.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 30f, 30f, 30f, 30f);
        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        MemoryStream memoryStream = new MemoryStream();
        PdfWriter.GetInstance(pdfDoc, memoryStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        byte[] bytes = memoryStream.ToArray();
        Attachment att = new Attachment(new MemoryStream(bytes), "Ballot-Acknowledgement-" + hfElectionId.Value + ".pdf");
        memoryStream.Close();
		string ackSubj = "Vote Cast Acknowledgement for " + hfElectionId.Value + " - " + hfElectionTitle.Value;
        miHelper.sendMail(hfEmail.Value.Trim(), ackSubj, emailTemplate, att);
    }
    private void DOWNLOADballotACk()

    {

        if (hfAlreadyVoted.Value == "1")
        {
            getVotedChoices();
            hfpdfcont.Value = cretetable;
            hfvotedip.Value = updatedIP;
            hfvotedtime.Value = updatedAt;
            hfVotedNo.Value = votedNo;
        }

        string host = HttpContext.Current.Request.Url.Host;
        string langpath = "../../ballotack/ballotack.html";
        string body = File.ReadAllText(HttpContext.Current.Server.MapPath(langpath));
        string logourl = "<img src='https://securedvoting.com" + hfOrgLogoURL.Value + "'  height='50px' margin-top='30px' margin-left='10px' />";
        string poweredBy = (hfOrgId.Value == "ORG3986164" ? " Al Bastaki Training and Consutation " : " SecuredVoting.Com -  Online Voting Solution Providers");
        string poweredByLogo = (hfOrgId.Value == "ORG3986164" ? "/Organisation/albastaki.png" : "/images/Result-Certified.png");
        poweredByLogo =  "<img src='https://securedvoting.com" + poweredByLogo + "'  height='50px' margin-top='30px' margin-left='10px' />";


        body = body.Replace("%content%", hfpdfcont.Value).Replace("%votedno%", hfVotedNo.Value).Replace("%electionName%", hfElectionTitle.Value).Replace("%logoURL%", logourl).Replace("%OrgName%", hfOrgName.Value);
        body = body.Replace("%electiontimezone%", hfTimeZone.Value).Replace("%Voting Event Id%", hfElectionId.Value);
        body = body.Replace("%votedip%", hfvotedip.Value).Replace("%votedtime%", updatedAt+" (UTC)")
                        .Replace("%poweredBy%", poweredBy)
            .Replace("%poweredByLogo%", poweredByLogo);

        var emailTemplate = "<p>Dear Member, <br><br> Thank you for casting your vote. <br><br> Your vote has been successfully registered and counted for the voting event ID: %electionid% - %electiontitle% . <p>%teamname%</p>";
        emailTemplate = emailTemplate
            .Replace("%electionid%", hfElectionId.Value)
            .Replace("%electiontitle%", hfElectionTitle.Value)
            .Replace("%teamname%", "Best Regards <br> Support Team <br> www.securedvoting.com <br><br> Online and Hybrid Voting Solution providers for - Company Resoltions | Associaiton Elections | General Survey | And More...")
            .Replace("%poweredBy%", poweredBy)
            .Replace("%poweredByLogo%", poweredByLogo);

        Literal litResultDummy = new Literal();
        litResultDummy.Text = body;
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        litResultDummy.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 30f, 30f, 30f, 30f);
        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        MemoryStream memoryStream = new MemoryStream();
        PdfWriter.GetInstance(pdfDoc, memoryStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        byte[] bytes = memoryStream.ToArray();
        memoryStream.Close();
       
        Response.Clear();
        Response.ContentType = "application/pdf"; 
        Response.AddHeader("Content-Disposition", "attachment; filename=Ballot-Acknowledgement-" + hfElectionId.Value + ".pdf");
        Response.ContentType = "application/pdf";
        Response.Buffer = true;
        Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
        Response.BinaryWrite(bytes);
        Response.End();
        Response.Close();
      }

    protected void getVotedChoices ()

    {


        string[] candidates;
        try
        {
            string electorId = hfElectorId.Value.Trim();
            electionId = hfElectionId.Value.Trim();

            //using (conn = new SqlConnection(connStr))
            //{
            //    conn.Open();
            //    using (cmd = new SqlCommand("select count(distinct electorid) as votedsofar from vwvalidvotes where updatedat <= (select top 1 updatedat from vwvalidvotes where electorid = 'ELECTOR00000000000000000382502') and electionid = '1741log390' and sno < (select top 1 sno from vwvalidvotes where electorid = 'ELECTOR00000000000000000382502' order by sno)", conn))
            //    {
            //        cmd.Parameters.AddWithValue("@electionId", electionId);
            //        cmd.Parameters.AddWithValue("@electorId", electorId);
            //        string votedSoFar = reader.[reader]

            //    }
            //}



            int i = 1;
            string txt = string.Empty;
            using (DataTable dt = new DataTable())
            {
                using (conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("select * from Positions where ElectionId=@electionId order by Hierarchy, id", conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        using (sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                        }
                    }
                    if (dt.Rows.Count < 1)
                    {
                        conn.Close();
                        return;
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Id"] != null)
                        {
                            string posId = row["Id"].ToString().Trim();
                            string numPosts = row["NumberOfPosts"].ToString().Trim();
                            string minPosts = row["Min2choose"].ToString().Trim();
                            string posName = row["PositionName"].ToString().Trim();
                            posName = posName.Replace("'", "&#8217");

                            int mxposts, miposts = 0;
                            int.TryParse(numPosts, out mxposts);
                            int.TryParse(minPosts, out miposts);
                            string choicetext = (mxposts > 1 ? "Choices " : "Choice ");
                            if(hfVotingType.Value == "E") {
                                choicetext = (mxposts > 1 ? " Candidates" : " Candidate");
                            }
                            cretetable += "<table border='0' >";
                            cretetable += "<tr> <td  >" + posName + "</td></tr></table><table border='0' >";

                            txt += "<div class='row row-pos' style='margin-bottom:0px;'><div class='col s12 m6 offset-m3'><div class='card' style='padding:0px 8px;border-left: 5px solid rgb(103, 58, 183);margin-top:25px;'> <div class='row' style='padding:8px 0px;margin:0'><input type='hidden' class='num-posts' value='" + "Your Selected " + choicetext + "' /><input type='hidden' class='min-posts' value='" + minPosts + "' /><input type='hidden' class='pos-id' value='" + posId + "' /><input type='hidden' class='pos-name' style='text-align:justify;' value='" + posName + "' /><div class='s12' style=' line-height:1;font-weight:600;'>" + ((hfVotingType.Value != "E") ? "" : "<span class='new badge' data-badge-caption='' style='background-color:#f44336;float:right;margin-right:200px;width:40%;font-weight:600;'>" + "Your Selected " + choicetext + " </span>") + "</div><div class='col s12' style='text-align:justify'><span style='font-family:Montserrat, sans-serif, arial;text-align:justify;'>" + posName + "</span><br /></div> </div> <div class='divider' style='margin:8px 0px;'></div>";
                            using (DataTable dtCand = new DataTable())
                            {
                                try
                                {

                                 using (cmd = new SqlCommand("select candidateid from vwvalidvotes where ElectionId=@electionId and posid = @posid and ElectorId=@electorid order by candidateid", conn))
                                    {
                                        cmd.Parameters.AddWithValue("@electionId", electionId);
                                        cmd.Parameters.AddWithValue("@electorid", electorId);
                                        cmd.Parameters.AddWithValue("@posid", posId);
                                        using (sda = new SqlDataAdapter(cmd))
                                        {
                                            sda.Fill(dtCand);
                                            candidates = dtCand.Rows.OfType<DataRow>().Select(k => k[0].ToString()).ToArray();
                                        }                                      
                                    }

                                    for (i = 0; i < candidates.Length; i++)
                                    {
                                        string candidateId = candidates[i];
                                        if (candidateId == "nota")
                                        {
                                            txt += "<div class='row' style='margin:0;'><div class='col s2'><img src='/images/Secured_Voting_logo_421x414.png' width='60' height='60' class='rounded materialboxed' /></div><div class='col s6 center nota-text'>Abstain/NOTA (None Of The Above)</div><div class='col s2'><img src='/Candidates/Photos/nota.jpg' width='60' height='60' class='rounded materialboxed' /></div><div class='input-field col s2' style='margin-top:0px'><input type='checkbox' id='cb" + i + "' name='c" + posId + "' value='nota' class='cb cb-nota' checked='checked' style='display:none;' /></div></div></div><div class='divider' style='margin:8px 0px;'></div>";
                                        }
                                        else
                                        {
                                            using (cmd = new SqlCommand("select top(1) * from Candidates where Id=@candidateId", conn))
                                            {
                                                cmd.Parameters.AddWithValue("@candidateId", candidateId);
                                                using (reader = cmd.ExecuteReader())
                                                {
                                                    reader.Read();
                                                    if (reader.HasRows)
                                                    {
                                                        string id = reader["Id"].ToString().Trim();
                                                        string fName = reader["FirstName"].ToString().Trim();
                                                        string lName = reader["LastName"].ToString().Trim();
                                                        string photoURL = reader["UrlPhoto"].ToString().Trim();
                                                        string symbolURL = reader["UrlSymbol"].ToString().Trim();
                                                        string currentsite = "https://securedvoting.com";
                                                        string tick = "https://securedvoting.com/images/TickMark.png";
                                                        cretetable += "<tr> <td> <img src='" + currentsite + symbolURL + "' width='60' height='60' class='rounded materialboxed' />  </td><td>" + fName + " " + lName + "</td><td><img src='" + currentsite + photoURL + "' width='60' height='60' class='rounded materialboxed' /></td> <td><img src='" + tick + "' width='30' height='30' class='rounded materialboxed' /></td></tr>";
                                                        txt += "<div class='row' style='margin:0;'><div class='col s2'><img src='" + symbolURL + "' width='60' height='60' class='rounded materialboxed' /></div><div class='col s6 center'>" + fName + " " + lName + "</div><div class='col s2'><img src='" + photoURL + "' width='60' height='60' class='rounded materialboxed' /></div><div class='input-field col s2' style='margin-top:0px'><input type='checkbox' id='cb" + i + "' name='c" + posId + "' value='" + id + "' class='cb' checked='checked' style='display:none;' /></div></div><div class='divider' style='margin:8px 0px;'></div>";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    string dottedline = "<img src = 'https://securedvoting.com/images/dottedline.PNG'>";
                                    txt += "</div></div></div></div>";
                                    cretetable += "</table> <br/> <div>" + dottedline + "</div>";
                                }
                                catch (Exception ex)
                                {
                                    // Error for ZERO candidates selected - Close Div
                                    string dottedline = "<img src = 'https://securedvoting.com/images/dottedline.PNG'>";
                                    txt += "</div></div></div></div>";
                                    cretetable += "</table> <br/> <div>" + dottedline + "</div>";

                                }
                            }
                        }
                    }

                    using (cmd = new SqlCommand("select top(1) VotedIP, VotedAt from Electorsdata where Id=@electorId and ElectionId=@electionId", conn))
                    {
                        cmd.Parameters.AddWithValue("@electorId", electorId);
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        using (reader = cmd.ExecuteReader())
                        {
                            reader.Read();
                            if (reader.HasRows)
                            {
                                updatedIP = reader["VotedIP"].ToString();
                                updatedAt = reader["VotedAt"].ToString();
                            }
                        }
                    }

                    string voted = "";
                    int BallotNo = 0;
                    using (cmd = new SqlCommand("select count(distinct electorid) as votedsofar from vwvalidvotes where updatedat <= (select top 1 updatedat from vwvalidvotes where electorid=@electorid) and electionid =@eid and sno < (select top 1 sno from vwvalidvotes where electorid=@electorid order by sno)", conn))
                    {
                        cmd.Parameters.AddWithValue("@eid", electionId);
                        cmd.Parameters.AddWithValue("@electorid", electorId);
                        using (reader = cmd.ExecuteReader())
                        {
                            reader.Read();
                            if (reader.HasRows)
                            {
                                string VotedSoFar = reader["votedsofar"].ToString().Trim();
                                BallotNo = Int32.Parse(VotedSoFar) + 1;
                            }
                        }
                    }
                    votedNo = " - #" + BallotNo.ToString().Trim();

                    hfVotedNo.Value = votedNo;
                    conn.Close();
                }
            }


        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(GetType(), "toast", "Materialize.toast('MB03-Something went wrong. Please try again. EC004',3000);", true);
            ClientScript.RegisterStartupScript(GetType(), "log", "console.log('Exc: " + ex.Message + "')", true);
        }
    }

    protected void btnDwnldAck_Click(object sender, EventArgs e)
    {
        DOWNLOADballotACk();
    }

    protected void btnDwnldPreview_Click(object sender, EventArgs e)
    {
        DOWNLOADballotPreview();
    }

    private string generateBallotPreview()
    {
        if (hfAlreadyVoted.Value == "1")
        {
            getVotedChoices();
            hfpdfcont.Value = cretetable;
            hfvotedip.Value = updatedIP;
            hfvotedtime.Value = updatedAt;
        }

        string ip = Request.UserHostAddress;
        ip = (ip == "::1" ? "LocalHost" : ip);
        updatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        string host = HttpContext.Current.Request.Url.Host;
        string langpath = "preview-print.html";
        string body = File.ReadAllText(HttpContext.Current.Server.MapPath(langpath));
        string logourl = "<img src='https://securedvoting.com" + hfOrgLogoURL.Value + "'  height='50px' margin-top='30px' margin-left='10px' />";
        body = body.Replace("%content%", hfpdfcont.Value).Replace("%electionName%", hfElectionTitle.Value).Replace("%logoURL%", logourl).Replace("%OrgName%", hfOrgName.Value);
        body = body.Replace("%electiontimezone%", hfTimeZone.Value).Replace("%Voting Event Id%", hfElectionId.Value);
        string poweredBy = (hfOrgId.Value == "ORG3986164" ? " Al Bastaki Training and Consutation " : " SecuredVoting.Com -  Online Voting Solution Providers");
        string poweredByLogo = (hfOrgId.Value == "ORG3986164" ? "/Organisation/albastaki.png" : "/images/Result-Certified.png");
        poweredByLogo = "<img src='https://securedvoting.com" + poweredByLogo + "'  height='50px' margin-top='30px' margin-left='10px' />";

        if (hfTimeZone.Value != null)
        {
            string timeZone = hfTimeZone.Value;

            try
            {
                DateTime updatedTime = Convert.ToDateTime(updatedAt);

                TimeZoneInfo electionZone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
                DateTime electionZoneTime = TimeZoneInfo.ConvertTimeFromUtc(updatedTime, electionZone);
                updatedAt = electionZoneTime.ToString("MMM-dd-yyyy hh:mm tt");
            }
            catch
            {
                //checktzname = checktzname.Substring(12, checktzname.Length - 12);
                //checktzname = TZConvert.RailsToWindows(checktzname);
                if (timeZone.StartsWith("(U"))
                {
                    checktzname = timeZone.Substring(12, timeZone.Length - 12);
                    checktzname = TZConvert.RailsToWindows(checktzname);
                }
                else
                {
                    checktzname = TZConvert.RailsToWindows(timeZone);
                }
                TimeZoneInfo electionZone = TimeZoneInfo.FindSystemTimeZoneById(checktzname);
                //DateTime electionZoneTime = TimeZoneInfo.ConvertTimeFromUtc(updatedTime, electionZone);
                //updatedAt = electionZoneTime.ToString("MMM-dd-yyyy hh:mm tt");

            }
        }

        body = body.Replace("%votedip%", ip).Replace("%votedtime%", updatedAt)
            .Replace("%poweredBy%", poweredBy)
            .Replace("%poweredByLogo%", poweredByLogo);

        divPrint.InnerHtml = body;

        return body;
    }

    private void DOWNLOADballotPreview()

    {
        Literal litResultDummy = new Literal();
        litResultDummy.Text = generateBallotPreview();
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        litResultDummy.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 30f, 30f, 30f, 30f);
        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        MemoryStream memoryStream = new MemoryStream();
        PdfWriter.GetInstance(pdfDoc, memoryStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        byte[] bytes = memoryStream.ToArray();
        memoryStream.Close();

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "attachment; filename=Ballot-Acknowledgement-" + hfElectionId.Value + ".pdf");
        Response.ContentType = "application/pdf";
        Response.Buffer = true;
        Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
        Response.BinaryWrite(bytes);
        Response.End();
        Response.Close();
    }


}