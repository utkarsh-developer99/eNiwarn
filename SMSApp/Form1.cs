using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Runtime.Remoting.Messaging;
namespace SMSApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMobileNo.Text != "" && txtMobileNo.Text.Length == 10)
                {
                    SendSMSToNo(txtMobileNo.Text);
                }
                else
                {
                    MessageBox.Show("Error in Mobile No")
;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        private void SendSMSToNo(string MobileNo)
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (s, ce, ca, p) => true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = "https://smsgw.sms.gov.in/failsafe/HttpLink?username=nocagw.auth&pin=$Gd5Kp%231&message=NOCAP- One Time Password (OTP) is :656598 -CGWA&mnumber=" + MobileNo + "&signature=NOCOTP&dlt_entity_id=1001515520000017409&dlt_template_id=1007161718802381027";
                HttpWebRequest request = WebRequest.CreateHttp(url);
                request.Method = "GET";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        // Get a reader capable of reading the response stream
                        using (StreamReader myStreamReader = new StreamReader(responseStream, Encoding.UTF8))
                        {
                            // Read stream content as string
                            string responseJSON = myStreamReader.ReadToEnd();
                            MessageBox.Show(responseJSON);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception" + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtEmail.Text != "")
                {
                    sendmailForCreateUser(txtEmail.Text);
                }
                else
                {
                    MessageBox.Show("Please enter Email");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public static void sendmailForCreateUser(string MailTo)
        {
            #region Send Mail
            try
            {
                string FROM_MAIL = ConfigurationManager.AppSettings["FROM_MAIL"];
                string SMTP_HOST_IP = ConfigurationManager.AppSettings["SMTP_HOST_IP"];
                int SMTP_HOST_PORT = Convert.ToInt32(ConfigurationManager.AppSettings["SMTP_HOST_PORT"]);
                string NETWORK_USER_NAME = ConfigurationManager.AppSettings["NETWORK_USER_NAME"];
                string NETWORK_PASSWORD = ConfigurationManager.AppSettings["NETWORK_PASSWORD"];


                MailMessage message = new MailMessage();
                ServicePointManager.ServerCertificateValidationCallback += (s, ce, ca, p) => true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;//| SecurityProtocolType.Tls| SecurityProtocolType.Tls11| SecurityProtocolType.Tls12;

                SmtpClient smtp = new SmtpClient(SMTP_HOST_IP, SMTP_HOST_PORT);

                message.From = new MailAddress(FROM_MAIL);
                message.Subject = "Test Alert";
                message.To.Add(new MailAddress(MailTo.Trim()));
                message.IsBodyHtml = true;
                message.BodyEncoding = Encoding.UTF8;
                message.Body = "Hi Akash. Welcome to NIC.";
                smtp.UseDefaultCredentials = false;
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(NETWORK_USER_NAME, NETWORK_PASSWORD);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                try
                {

                    smtp.Send(message);
                    MessageBox.Show("Mail Sent Successfully");

                }
                catch (SmtpException ex)
                {
                    MessageBox.Show("SEND MAIL FAILURE: " + ex.Message + " StatusCode: " + ex.StatusCode + " " + ex.InnerException?.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EXCEPTION :" + ex.Message);
            }
            #endregion


        }


        public void SendOnGmail(string ToEmail)
        {
            try
            {
                string FromUser = "bhuneerapp@gmail.com";
                MailMessage mail = new MailMessage();
                mail.To.Add(ToEmail);
                mail.From = new MailAddress(FromUser);
                mail.Subject = "MAIL TESTING";
                string Body = "Hi " + ToEmail + ", Welcome to Bhuneer App.";
                mail.Body = Body;
                mail.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("bhuneerapp@gmail.com", "azby hawn phby iybb"); // Enter seders User name and password       
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mail);
                }
                catch (SmtpException ex)
                {
                    MessageBox.Show("EXCEPTION :" + ex.StatusCode.ToString() + "- " + ex.Message.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EXCEPTION :" + ex.Message);
            }
        }

        private void btnGmail_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtGmail.Text != "" && txtGmail.Text != null)
                {
                    SendOnGmail(txtGmail.Text.Trim());
                }
                else
                {
                    MessageBox.Show("Please Enter email first ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EXCEPTION :" + ex.Message);
            }
        }
    }
}
