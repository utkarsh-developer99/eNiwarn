using Azure.Core;
using Azure;
using eNiwarn.Domain.Entities.ApiLayer;
using eNiwarn.Domain.Entities.Common;
using Microsoft.Extensions.Options;
using NuGet.Common;
using System.Text;
using System.Web;
using System.Xml;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Globalization;
using System.Security.Cryptography.Xml;
using eNiwarn.Domain.Entities.Payment;
using System.Net.Http.Headers;
using System.Text.Json;

namespace eNiwarn.Models
{
	public static class Utility
	{
		public static string CreateXMLForApplication(eNiwarn.Domain.Entities.PP.ApplicationBasicDetails obj_ApplicationBasicDetails,
			eNiwarn.Domain.Entities.Payment.OnlinePayment obj_OnlinePayment,
			List<eNiwarn.Domain.Entities.Payment.OnlinePaymentDetails> list_OnlinePaymentDetails,
			List<M_PaymentHeads> list_M_PaymentHeads,
			IOptions<OnlinePaymentKeys> onlinePaymentKeys)
		{
			decimal totalAmount = 0;
			totalAmount = list_OnlinePaymentDetails.Sum(x => x.Amount);

			string strOnlonePaymentXMLDetail = null;
			try
			{


				// obj_NTRPMapping = new NOCAP.BLL.Master.NTRPMapping(14794, 1);
				StringBuilder builder = new StringBuilder();
				XmlWriter writer = XmlWriter.Create(builder);
				//Start XM DOcument
				//writer.WriteStartDocument(true);



				#region ROOT
				//ROOT Element
				writer.WriteStartElement("BharatKoshPayment");
				writer.WriteAttributeString("DepartmentCode", onlinePaymentKeys.Value.DepartmentCode);
				writer.WriteAttributeString("Version", "1.0");

				#region Submit
				//Submit Element
				writer.WriteStartElement("Submit");
				#region OrderBatch
				//Start OrderBatch
				writer.WriteStartElement("OrderBatch");
				writer.WriteAttributeString("TotalAmount", Round(obj_OnlinePayment.TotalAmount).ToString());
				writer.WriteAttributeString("Transactions", obj_OnlinePayment.Transactions.ToString());
				writer.WriteAttributeString("merchantBatchCode", obj_OnlinePayment.MerchantBatchCode);
				#region Order
				for (int i = 0; i < list_OnlinePaymentDetails.Count; i++)
				{
					//Start Order
					writer.WriteStartElement("Order");
					writer.WriteAttributeString("InstallationId", onlinePaymentKeys.Value.InstallationId);
					if (i == 0)
						writer.WriteAttributeString("OrderCode", obj_OnlinePayment.MerchantBatchCode);
					else
						writer.WriteAttributeString("OrderCode", "");

					#region CartDetails
					//Start CartDetails
					writer.WriteStartElement("CartDetails");

					//Start Description
					writer.WriteStartElement("Description");
					// writer.WriteString(new NOCAP.BLL.Master.WaterChargeType(obj_OnlinePaymentDetails.water).WaterChargeTypeDesc);
					writer.WriteEndElement();     //Description Element


					//Start Amount
					writer.WriteStartElement("Amount");
					writer.WriteAttributeString("value", Round(list_OnlinePaymentDetails[i].Amount).ToString());
					writer.WriteAttributeString("exponent", "0");
					writer.WriteAttributeString("CurrencyCode", onlinePaymentKeys.Value.CurrencyCode);

					writer.WriteEndElement();     //Amount Element

					//Start Amount
					writer.WriteStartElement("OrderContent");

					writer.WriteString(list_M_PaymentHeads.Find(x => x.PaymentHeadCode == list_OnlinePaymentDetails[i].PaymentTypeCode).OrderContent.ToString());
					writer.WriteEndElement();     //OrderContent Element

					//Start PaymentTypeId
					writer.WriteStartElement("PaymentTypeId");
					//writer.WriteString(list_OnlinePaymentDetails[i].PaymentTypeId.ToString());
					writer.WriteString(list_M_PaymentHeads.Find(x => x.PaymentHeadCode == list_OnlinePaymentDetails[i].PaymentTypeCode).NTRPPaymentCode.ToString());
					writer.WriteString("");
					writer.WriteEndElement();     //PaymentTypeId Element


					//Start PAOCode
					writer.WriteStartElement("PAOCode");
					writer.WriteString(onlinePaymentKeys.Value.PAOCode);// obj_OnlinePaymentDetails.PAOCode);//imran
					writer.WriteEndElement();     //PAOCode Element

					//Start DDOCode
					writer.WriteStartElement("DDOCode");
					writer.WriteString(onlinePaymentKeys.Value.DDOCode);
					writer.WriteEndElement();     //DDCode Element

					writer.WriteEndElement();     //CartDetails Element
					#endregion

					#region aymentMethodMask
					//Start PaymentMethodMask
					writer.WriteStartElement("PaymentMethodMask");

					//Start Include
					writer.WriteStartElement("Include");
					switch (obj_OnlinePayment.PaymentMethodMode)
					{
						case Domain.Entities.Common.EnumComman.PaymentMethodMode.OffLine:
							writer.WriteAttributeString("Code", "OffLine");
							break;
						case Domain.Entities.Common.EnumComman.PaymentMethodMode.OnLine:
							writer.WriteAttributeString("Code", "OnLine");
							break;
						case Domain.Entities.Common.EnumComman.PaymentMethodMode.NotDefined:
							writer.WriteAttributeString("Code", "");
							break;
					}

					writer.WriteEndElement();     //Include Element
					writer.WriteEndElement();     //PaymentMethodMask Element
					#endregion


					#region Shopper
					//Start Shopper
					writer.WriteStartElement("Shopper");

					//Start Include
					writer.WriteStartElement("ShopperEmailAddress");
					writer.WriteString(obj_ApplicationBasicDetails.PPUserEmail);
					writer.WriteEndElement();     //ShopperEmailAddress Element
					writer.WriteEndElement();     //Shopper Element
					#endregion

					#region Shipping Address
					//Start ShippingAddress
					writer.WriteStartElement("ShippingAddress");
					//Start Address
					writer.WriteStartElement("Address");

					//Start FirstName
					writer.WriteStartElement("FirstName");
					writer.WriteString(obj_ApplicationBasicDetails.companyProfile.CompanyName);
					writer.WriteEndElement();     //FirstName Element
												  //Start LastName
					writer.WriteStartElement("LastName");

					writer.WriteString(obj_ApplicationBasicDetails.companyProfile.CompanyName);
					writer.WriteEndElement();     //LastName Element
												  //Start Address1
					writer.WriteStartElement("Address1");
					writer.WriteString(obj_ApplicationBasicDetails.companyProfile.CompanyName);
					writer.WriteEndElement();     //Address1 Element
												  //Start Address2
					writer.WriteStartElement("Address2");
					writer.WriteString(obj_ApplicationBasicDetails.companyProfile.CompanyName);
					writer.WriteEndElement();     //Address2 Element

					//Start PostalCode
					writer.WriteStartElement("PostalCode");
					writer.WriteString(obj_ApplicationBasicDetails.Pincode.ToString());
					writer.WriteEndElement();     //PostalCode Element

					//Start City
					writer.WriteStartElement("City");
					writer.WriteString(obj_ApplicationBasicDetails.districts.DistrictName);

					writer.WriteEndElement();     //City Element

					//Start StateRegion
					writer.WriteStartElement("StateRegion");
					writer.WriteString(obj_ApplicationBasicDetails.states.StateName);
					writer.WriteEndElement();     //StateRegion Element
												  //Start State
					writer.WriteStartElement("State");
					writer.WriteString(obj_ApplicationBasicDetails.states.StateName);
					writer.WriteEndElement();     //State Element

					//Start CountryCode
					writer.WriteStartElement("CountryCode");
					writer.WriteString("INDIA");
					writer.WriteEndElement();     //CountryCode Element


					//Start MobileNumber
					writer.WriteStartElement("MobileNumber");
					writer.WriteString(obj_ApplicationBasicDetails.PPUserMobile);
					writer.WriteEndElement();     //MobileNumber Element

					writer.WriteEndElement();     //Address Element
					writer.WriteEndElement();     //ShippingAddress Element
					#endregion

					#region Billing Address
					//Start BillingAddress
					writer.WriteStartElement("BillingAddress");
					//Start Address
					writer.WriteStartElement("Address");

					//Start FirstName
					writer.WriteStartElement("FirstName");

					writer.WriteString(obj_ApplicationBasicDetails.companyProfile.CompanyName);
					writer.WriteEndElement();     //FirstName Element
												  //Start LastName
					writer.WriteStartElement("LastName");
					writer.WriteString(obj_ApplicationBasicDetails.companyProfile.CompanyName);
					writer.WriteEndElement();     //LastName Element
												  //Start Address1
					writer.WriteStartElement("Address1");

					writer.WriteString(obj_ApplicationBasicDetails.companyProfile.CompanyName);


					writer.WriteEndElement();     //Address1 Element
												  //Start Address2
					writer.WriteStartElement("Address2");

					writer.WriteString(obj_ApplicationBasicDetails.companyProfile.CompanyName);

					writer.WriteEndElement();     //Address2 Element

					//Start PostalCode
					writer.WriteStartElement("PostalCode");

					writer.WriteString(obj_ApplicationBasicDetails.Pincode.ToString());

					writer.WriteEndElement();     //PostalCode Element

					//Start City
					writer.WriteStartElement("City");
					writer.WriteString(obj_ApplicationBasicDetails.districts.DistrictName);
					writer.WriteEndElement();     //City Element

					//Start StateRegion
					writer.WriteStartElement("StateRegion");
					writer.WriteString(obj_ApplicationBasicDetails.states.StateName);
					writer.WriteEndElement();     //StateRegion Element
												  //Start State
					writer.WriteStartElement("State");
					writer.WriteString(obj_ApplicationBasicDetails.states.StateName);
					writer.WriteEndElement();     //State Element

					//Start CountryCode
					writer.WriteStartElement("CountryCode");
					writer.WriteString("INDIA");
					writer.WriteEndElement();     //CountryCode Element


					//Start MobileNumber
					writer.WriteStartElement("MobileNumber");
					writer.WriteString(obj_ApplicationBasicDetails.PPUserMobile);
					writer.WriteEndElement();     //MobileNumber Element

					writer.WriteEndElement();     //Address Element
					writer.WriteEndElement();     //BillingAddress Element
					#endregion

					#region StatementNarrative
					//Start StatementNarrative
					writer.WriteStartElement("StatementNarrative");
					writer.WriteEndElement();     //StatementNarrative Element
					#endregion

					#region Remarks
					//Start Remarks
					writer.WriteStartElement("Remarks");
					writer.WriteEndElement();     //Remarks Element
					#endregion

					writer.WriteEndElement();     //Order Element
					#endregion
				}




				writer.WriteEndElement();     //OrderBatch Element
				#endregion
				writer.WriteEndElement();     //Submit Element
				#endregion
				writer.WriteEndElement();     //ROOT Element
				#endregion

				//End XML Document
				writer.WriteEndDocument();

				//Close writer
				writer.Close();
				return strOnlonePaymentXMLDetail = builder.ToString();
			}
			catch (Exception ex)
			{ return strOnlonePaymentXMLDetail; }
		}

        public static XmlDocument SignedXml(XmlDocument xmlDoc, IOptions<OnlinePaymentKeys> onlinePaymentKeys)
        {
            string CertificateKey = onlinePaymentKeys.Value.eNiwaranDOCSigPrivateKey;
            X509Store certificate = new X509Store(StoreLocation.CurrentUser);
            try
            {
                certificate.Open(OpenFlags.ReadOnly);
                RSA rsaKey = null;
                string checkCertificate = "";
                X509Certificate2 certx = null;
                foreach (X509Certificate2 cert in certificate.Certificates)
                {
                    if (cert.Subject.Contains(CertificateKey))
                    {
                        if (cert.HasPrivateKey)
                        {
                            // Retrieve private key                  
                            rsaKey = cert.GetRSAPrivateKey();
                        }
                        certx = cert;
                        checkCertificate = GetDateTimeValue(certx.NotAfter.ToString("yyyy-MM-dd")) >= GetDateTimeValue(DateTime.Now.ToString("yyyy-MM-dd")) ? "Valid " : "Expired";
                        break;
                    }
                }
                if (rsaKey == null && checkCertificate == "Expired")
                    throw new Exception("Valid certificate was not found or Expired");

                // Use rsaKey for signing operations here

                // Sign the XML document. 
                SignXml(xmlDoc, rsaKey, certx);
                return xmlDoc;
            }
            catch (CryptographicException ex)
            {
                // Log or handle the cryptographic exception
                return null;
            }
            catch (Exception ex)
            {
                // Log or handle the general exception
                return null;
            }
            finally
            {
                certificate.Close();
            }
        }
        private static void SignXml(XmlDocument xmlDoc, RSA Key, X509Certificate2 Cert)
		{
			// Check arguments. 
			if (xmlDoc == null)
				throw new ArgumentException("xmlDoc");
			if (Key == null)
				throw new ArgumentException("Key");

			// Create a SignedXml object.
			SignedXml signedXml = new SignedXml(xmlDoc);
			// SignedXml signedXml = new SignedXml(xmlDoc);

			// Add the key to the SignedXml document.
			signedXml.SigningKey = Key;
			// *** Create a KeyInfo structure
			KeyInfo keyInfo = new KeyInfo();
			// *** Specifically use the issuer and serial number for the data rather than the default
			KeyInfoX509Data keyInfoData = new KeyInfoX509Data();
			keyInfoData.AddIssuerSerial(Cert.Issuer, Cert.GetSerialNumberString());
			keyInfoData.AddCertificate(Cert);

			keyInfo.AddClause(keyInfoData);


			// *** provide the certficate info that gets embedded - note this is only
			// *** for specific formatting of the message to provide the cert info
			signedXml.KeyInfo = keyInfo;

			// Create a reference to be signed.
			Reference reference = new Reference();
			reference.Uri = "";

			// Add an enveloped transformation to the reference.
			XmlDsigEnvelopedSignatureTransform env = new XmlDsigEnvelopedSignatureTransform();
			reference.AddTransform(env);

			// Add the reference to the SignedXml object.
			signedXml.AddReference(reference);

			// Compute the signature.
			signedXml.ComputeSignature();

			// Get the XML representation of the signature and save 
			// it to an XmlElement object.
			XmlElement xmlDigitalSignature = signedXml.GetXml();

			// Append the element to the XML document.
			xmlDoc.DocumentElement.AppendChild(xmlDoc.ImportNode(xmlDigitalSignature, true));

		}
		private static DateTime GetDateTimeValue(string DateTimeValue)
		{
			string str_DateTimeValue = Convert.ToDateTime(DateTimeValue).ToString("yyyy-MM-dd h:mm tt");
			DateTime dt = DateTime.ParseExact(str_DateTimeValue, "yyyy-MM-dd h:mm tt", CultureInfo.InvariantCulture);
			return dt;
		}
		public static StringBuilder ReadyToSendXml(XmlDocument xmlDoc, IOptions<OnlinePaymentKeys> onlinePaymentKeys)
		{
			StringBuilder sb = new StringBuilder();
			try
			{
				// XmlDocument xmlDoc = new XmlDocument();
				// xmlDoc.LoadXml(XMLstr);
				// xmlDoc = SignedXml(xmlDoc, onlinePaymentKeys);


				foreach (XmlNode node in xmlDoc)
				{
					if (node.NodeType == XmlNodeType.XmlDeclaration)
					{
						xmlDoc.RemoveChild(node);
					}
				}
				string xmlDocBase64 = Convert.ToBase64String(Encoding.Default.GetBytes(xmlDoc.OuterXml));

				sb.Append("<html>");
				sb.AppendFormat(@"<body onload='document.forms[""form""].submit()'>");
				sb.AppendFormat("<form name='form' action='{0}' method='post' >", onlinePaymentKeys.Value.BharatkoshPaymentUrl);
				sb.AppendFormat("<input type='hidden' name='bharrkkosh' value='{0}'>", HttpUtility.HtmlEncode(xmlDocBase64));
				sb.Append("</form>");
				sb.Append("</body>");
				sb.Append("</html>");
				return sb;
				// Response.Write(sb.ToString());
				//Response.End();
			}
			catch (ThreadAbortException ex)
			{ return sb; }
			catch (Exception ex)
			{
				return sb;
			}
			finally
			{


			}

		}

		public static int Round(decimal value)
		{
			double decimalpoints = (double)Math.Abs(value - Math.Floor(value));
			if (decimalpoints > 0.0)
				return (int)Math.Floor(value) + 1;

			else
				return (int)Math.Round(value);

		}
		public static XmlNodeList GetRSAKey(XmlDocument xmlDoc, IOptions<OnlinePaymentKeys> onlinePaymentKeys)
		{
			try
			{
				string CertificateKey = onlinePaymentKeys.Value.BharatkoshPublicKey;
				X509Store certificate = new X509Store(StoreLocation.CurrentUser);


				certificate = new X509Store(StoreLocation.LocalMachine);
				certificate.Open(OpenFlags.ReadOnly);
				RSACryptoServiceProvider rsaKey = null;
				string checkCertificate = "";
				X509Certificate2 certx = new X509Certificate2();
				foreach (X509Certificate2 cert in certificate.Certificates)
				{
					if (cert.Subject.Contains(CertificateKey))
					{

						// retrieve private key                  
						rsaKey = (RSACryptoServiceProvider)cert.PrivateKey;
						// rsaKey = cert.GetRSAPrivateKey();
						certx = cert;
						checkCertificate = GetDateTimeValue(certx.NotAfter.ToString("yyyy-MM-dd")) >= GetDateTimeValue(DateTime.Now.ToString("yyyy-MM-dd")) ? "Valid " : "Expired";
						break;
					}
				}
				if (checkCertificate == "Expired")
					throw new Exception("Valid certificate was not found or Expired");
				if (rsaKey == null && checkCertificate == "Expired")
					throw new Exception("Valid certificate was not found or Expired");
				string strResult = string.Empty;
				bool flag_SuccessFail = VerifyXml(xmlDoc, rsaKey, ref strResult);
				XmlNodeList elemList = xmlDoc.GetElementsByTagName("orderStatus");

				return elemList;
			}
			catch (Exception ex)
			{
				return null;
			}
		}
		private static bool VerifyXml(XmlDocument xmlDoc, RSA rsKey, ref string strResult)
		{
			bool flag_SuccessFail = false;
			try
			{
				if (xmlDoc == null)
					strResult = "Xml file is null";
				if (rsKey == null)
					strResult = "Key is null";
				// Format the document to ignore white spaces.
				xmlDoc.PreserveWhitespace = true;
				// Create a new SignedXml object and pass it
				// the XML document class.
				SignedXml signedXml = new SignedXml(xmlDoc);
				XmlNodeList nodeList = xmlDoc.GetElementsByTagName("Signature");

				if (nodeList.Count <= 0)
				{
					strResult = "Verification failed: No Signature was found in the document.";
				}

				if (nodeList.Count >= 2)
				{
					throw new CryptographicException("Verification failed: More that one signature was found for the document.");
				}


				signedXml.LoadXml((XmlElement)nodeList[0]);
				if (signedXml.CheckSignature(rsKey))
				{
					flag_SuccessFail = true;
				}
				else
				{
					flag_SuccessFail = false;
				}
				return flag_SuccessFail;
			}
			catch (Exception ex)
			{
				return flag_SuccessFail;
			}
		}
		public async static Task<(TransactionDetails, int)> GetDuplicateTransactionByNumber(IOptions<NOCAPAPI> _NOCAPAPIKeys, string transactionNumber)
		{
			TransactionDetails obj_TransactionDetails = null;
			int APIStatus = 0;
			string tokenResponse = "";
			var obj_SaltResponse = await GetClientSalt(_NOCAPAPIKeys.Value.SaltAPI.ClientSaltAPIUrl, "nic_test");
			var obj = await GetWebAPIUserSalt(_NOCAPAPIKeys.Value.SaltAPI.WebAPIUserSaltAPIUrl, "BhuNeerApp");
			if (obj_SaltResponse.Item2 == 1 && obj.Item2 == 1)
			{

				using (HttpClient client = new HttpClient())
				{

					// string transactionNumber = "2001250027543";


					// Prepare form data (adjust these keys based on API documentation)
					var requestData = new FormUrlEncodedContent(new[]
					{
				new KeyValuePair<string, string>("grant_type", _NOCAPAPIKeys.Value.TokenAPI.grant_type),
				new KeyValuePair<string, string>("username", _NOCAPAPIKeys.Value.TokenAPI.username),
				new KeyValuePair<string, string>("password",GenerateSHA512String(obj.Item1.ResponseMessage+ GenerateSHA512String(_NOCAPAPIKeys.Value.TokenAPI.password).ToLower())),
				new KeyValuePair<string, string>("Scope", _NOCAPAPIKeys.Value.TokenAPI.Scope),
				new KeyValuePair<string, string>("client_id",_NOCAPAPIKeys.Value.TokenAPI.client_id),
				new KeyValuePair<string, string>("client_secret",GenerateSHA512String(obj_SaltResponse.Item1.ResponseMessage+ GenerateSHA512String(_NOCAPAPIKeys.Value.TokenAPI.client_secret).ToLower()))


			});
					// Set content type
					client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

					// Make the request
					HttpResponseMessage response = await client.PostAsync(_NOCAPAPIKeys.Value.TokenAPI.TokenAPIUrl, requestData);

					if (response.IsSuccessStatusCode)
					{
						tokenResponse = await response.Content.ReadAsStringAsync();
						var tokenObj = System.Text.Json.JsonSerializer.Deserialize<TokenResponse>(tokenResponse, new JsonSerializerOptions
						{
							PropertyNameCaseInsensitive = true
						});
						var request = new HttpRequestMessage(HttpMethod.Get, _NOCAPAPIKeys.Value.TransactionAPIUrl);
						request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenObj.access_token);
						request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
						var formContent = new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("TransactionNumber", transactionNumber) });
						request.Content = formContent;

						response = await client.SendAsync(request);

						if (response.IsSuccessStatusCode)
						{
							APIStatus = 1;
							tokenResponse = await response.Content.ReadAsStringAsync();
							obj_TransactionDetails = System.Text.Json.JsonSerializer.Deserialize<TransactionDetails>(tokenResponse, new JsonSerializerOptions
							{
								PropertyNameCaseInsensitive = true
							});
						}
					}
					return (obj_TransactionDetails, APIStatus);
				}
			}
			return (obj_TransactionDetails, APIStatus);
		}
		public async static Task<(SaltResponse, int)> GetClientSalt(string Url, string username)
		{
			string tokenResponse = "";
			SaltResponse obj_SaltResponse = null;
			int APIStatus = 0;
			using (HttpClient client = new HttpClient())
			{
				var requestData = new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("WAClientUserName", username), });
				client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				HttpResponseMessage response = await client.PostAsync(Url, requestData);
				if (response.IsSuccessStatusCode)
				{
					APIStatus = 1;
					tokenResponse = await response.Content.ReadAsStringAsync();
					obj_SaltResponse = System.Text.Json.JsonSerializer.Deserialize<SaltResponse>(tokenResponse, new JsonSerializerOptions
					{
						PropertyNameCaseInsensitive = true
					});


				}
				return (obj_SaltResponse, APIStatus);
			}
		}
		public async static Task<(SaltResponse, int)> GetWebAPIUserSalt(string Url, string username)
		{
			string tokenResponse = "";
			SaltResponse obj_SaltResponse = null;
			int APIStatus = 0;
			using (HttpClient client = new HttpClient())
			{
				var requestData = new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("WAUserName", username), });
				client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				HttpResponseMessage response = await client.PostAsync(Url, requestData);
				if (response.IsSuccessStatusCode)
				{
					APIStatus = 1;
					tokenResponse = await response.Content.ReadAsStringAsync();
					obj_SaltResponse = System.Text.Json.JsonSerializer.Deserialize<SaltResponse>(tokenResponse, new JsonSerializerOptions
					{
						PropertyNameCaseInsensitive = true
					});


				}
				return (obj_SaltResponse, APIStatus);
			}
		}
		private static string GenerateSHA512String(string inputString)
		{
			SHA512 sha512 = SHA512Managed.Create();
			byte[] bytes = Encoding.UTF8.GetBytes(inputString);
			byte[] hash = sha512.ComputeHash(bytes);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; (i <= (hash.Length - 1)); i++)
			{
				stringBuilder.Append(hash[i].ToString("X2"));
			}
			return stringBuilder.ToString();

		}
        public static bool IsPdfFile(IFormFile filePath)
        {
            try
            {
                if (filePath.FileName != "" && filePath.FileName != null)
                {
                    string fileExtension = System.IO.Path.GetExtension(filePath.FileName).ToLower();
                    System.IO.BinaryReader br = new System.IO.BinaryReader(filePath.OpenReadStream());
                    string fileclass = "";
                    byte[] buffer;
                    buffer = br.ReadBytes(5);
                    var enc = new ASCIIEncoding();
                    var header = enc.GetString(buffer);
                    if (header.Trim() == "%PDF" || header.Trim() == "%PDF-")
                    {
                        return true;
                    }
                    return false;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
