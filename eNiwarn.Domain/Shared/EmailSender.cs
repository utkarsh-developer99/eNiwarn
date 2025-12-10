using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using eNiwarn.Domain.Entities;

namespace eNiwarn.Domain.Shared
{
    public class EmailSender
    {
        public GeneralException SendEmailActivation(string email, string EmailOTP, int MobileOTP)
        {
            try
            {
                //Set mail SMTP settings
                SmtpClient client = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential("anilk8523nic@gmail.com", "zqmkpsnqdzldekrk")
                };

                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress("anilk8523nic@gmail.com"),
                    Subject = "eNiwarn Test Activation",
                    //Fix localhost port
                    Body = "Ready eNiwarn Test Email OTP :"+ EmailOTP + " </br> and This is Mobile OTP :"+ MobileOTP + " OTP is valid for 5 minutes",
                    To = { email },
                    IsBodyHtml = true
                };

                client.Send(mailMessage);
                client.Dispose();
                return new GeneralException(true);
            }
            catch (Exception ex)
            {
                return new GeneralException(false, ex.Message);
            }

        }
      

        public string SMSPhone()
        {
            String result;
            string apiKey = "Mzg3OTM0NzA3MDcwNmM0ZTZlNzg0OTZlNTU3NzM5NGM=";
            string numbers = "919999003616"; // in a comma seperated list
            string message = "This is your message";
            string sender = "TXTLCL";

            String url = "https://api.textlocal.in/send/?apikey=" + apiKey + "&numbers=" + numbers + "&message=" + message + "&sender=" + sender;
            //refer to parameters to complete correct url string

            StreamWriter myWriter = null;
            HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(url);

            objRequest.Method = "POST";
            objRequest.ContentLength = Encoding.UTF8.GetByteCount(url);
            objRequest.ContentType = "application/x-www-form-urlencoded";
            try
            {
                myWriter = new StreamWriter(objRequest.GetRequestStream());
                myWriter.Write(url);
            }
            catch (Exception e)
            {
                return e.Message;
            }
            finally
            {
                myWriter.Close();
            }

            HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();
            using (StreamReader sr = new StreamReader(objResponse.GetResponseStream()))
            {
                result = sr.ReadToEnd();
                // Close and clean up the StreamReader
                sr.Close();
            }
            return result;
        }

    }
}
