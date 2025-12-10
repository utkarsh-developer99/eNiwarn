using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout;
using iText.Kernel.Colors;
using System.Drawing;
using Microsoft.Exchange.WebServices.Data;
using iText.IO.Image;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Kernel.Font;
using iText.IO.Font;
using Microsoft.AspNetCore.Hosting;
using System.Globalization;
using System.IO;


namespace eNiwarn.Models
{
    public class PDFService
    {        
        public (byte[],int,string) GeneratePDF(Invoice invoice)
        {
            try
            {
                //Define your memory stream which will temporarily hold the PDF
                using (MemoryStream stream = new MemoryStream())
                {
                    //Initialize PDF writer
                    PdfWriter writer = new PdfWriter(stream);
                    //Initialize PDF document
                    PdfDocument pdf = new PdfDocument(writer);
                    // Initialize document
                    Document document = new Document(pdf);
                    // Add content to the document
                    // Header

                    //Table tableHeader = new Table(new float[] { 3, 1, 1, 1 });
                    Table tableHeader = new Table(1);
                    tableHeader.SetWidth(UnitValue.CreatePercentValue(100));

                    // Create the cell that will hold all the content (OfficeName, Address, PinCode)
                    Cell officeInfoCell = new Cell(1, 1) // Single cell in the first column
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBackgroundColor(new DeviceRgb(10, 98, 187))
                        .SetPadding(10); // Optional: To add padding inside the cell

                    // Add the Office Name paragraph
                    officeInfoCell.Add(new Paragraph($"{invoice.OfficeName}")
                        .SetFontSize(20)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the Address and State Name paragraph
                    officeInfoCell.Add(new Paragraph($"{invoice.Address} {invoice.StateName}")
                        .SetFontSize(8)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the Pin Code paragraph
                    officeInfoCell.Add(new Paragraph($"{invoice.PinCode}")
                        .SetFontSize(8)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the single cell to the table
                    tableHeader.AddCell(officeInfoCell);

                    document.Add(tableHeader);


                    // Create the cell that will hold all the content (table Receipt)
                    Table tableReceipt = new Table(1);
                    tableReceipt.SetWidth(UnitValue.CreatePercentValue(100));

                    Cell officeInfoCell2 = new Cell(1, 1) // Single cell in the first column
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBackgroundColor(new DeviceRgb(255, 255, 255))
                        .SetPadding(10); // Optional: To add padding inside the cell

                    officeInfoCell2.Add(new Paragraph($"INVOICE DATE : {invoice.InvoiceDate.ToString()}")
                    .SetTextAlignment(TextAlignment.LEFT)
                    .SetFontSize(10));

                    officeInfoCell2.Add(new Paragraph("Receipt Details")
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetFontSize(14));
                    officeInfoCell2.Add(new Paragraph("(As per the MoJS guidelines dated 24.09.2020 vide SO No. 3289(E) and amendments dated 29.09.2023 vide SO No. 1509(E)) ")
                       .SetTextAlignment(TextAlignment.CENTER)
                     .SetFontSize(8));
                   
                    //    .SetTextAlignment(TextAlignment.CENTER)
                    //  .SetFontSize(10)
                    //  .SetFontColor(ColorConstants.BLUE) // Optional: set color to blue for a link appearance
                    //  .SetUnderline()); // Optional: underline for a link appearance

                    officeInfoCell2.Add(new Paragraph($"RECEIPT ID : {invoice.ReceiptID.ToString()}")
                        .SetTextAlignment(TextAlignment.RIGHT)
                        .SetFontColor(ColorConstants.GRAY)
                        .SetBold()
                        .SetUnderline()
                        .SetMarginTop(5));


                    // Add the single cell to the table
                    tableReceipt.AddCell(officeInfoCell2);
                    document.Add(tableReceipt);



                    // Create a new table with two columns: one for the row header and one for the data
                    Table tableDetails = new Table(2); // 2 columns: one for headers, one for data
                    tableDetails.SetWidth(UnitValue.CreatePercentValue(100));

                    // Add the first row (header and data)
                    tableDetails.AddCell(new Cell().Add(new Paragraph("Application Number :")).SetFontSize(13));  // Header (row1)
                    tableDetails.AddCell(new Cell().Add(new Paragraph($"{invoice.ApplicationNumber}")));            // Data (aaaa)

                    // Add the second row (header and data)
                    tableDetails.AddCell(new Cell().Add(new Paragraph("Project Name :")).SetFontSize(13));  // Header (row2)
                    tableDetails.AddCell(new Cell().Add(new Paragraph($"{invoice.ProjectName}")));            // Data 

                    // Add the third row (header and data)
                    tableDetails.AddCell(new Cell().Add(new Paragraph("App Type Category :")).SetFontSize(13));  // Header  .SetBold()
                    tableDetails.AddCell(new Cell().Add(new Paragraph($"{invoice.AppTypeDesc}")));            // Data 


                    // Add the third row (header and data)
                    tableDetails.AddCell(new Cell().Add(new Paragraph("Application Type :")).SetFontSize(13));  // Header (row3)
                    tableDetails.AddCell(new Cell().Add(new Paragraph($"{invoice.AppPurposeDesc}")));            // Data

                    // Add the third row (header and data)
                    tableDetails.AddCell(new Cell().Add(new Paragraph("PAN No. of Firm/Individual :")).SetFontSize(13));  // Header
                    tableDetails.AddCell(new Cell().Add(new Paragraph($"{invoice.CompanyPANCardNo}")));            // Data 

                    // Add the third row (header and data)
                    tableDetails.AddCell(new Cell().Add(new Paragraph("GSTIN No. of Firm/Individual :")).SetFontSize(13));  // Header 
                    tableDetails.AddCell(new Cell().Add(new Paragraph($"{invoice.CompanyGSTNo}")));            // Data 



                    // Add the table to the document
                    document.Add(tableDetails);


                    // Create a table with 4 columns: S.No., Description, Transaction Date, Amount
                    Table table = new Table(new float[] { 1, 3, 2, 2 });
                    table.SetWidth(UnitValue.CreatePercentValue(100));

                    // Add header cells with alignment and background color
                    table.AddHeaderCell(new Cell().Add(new Paragraph("S.No."))
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBackgroundColor(new DeviceRgb(10, 98, 187))
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    table.AddHeaderCell(new Cell().Add(new Paragraph("Description"))
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBackgroundColor(new DeviceRgb(10, 98, 187))
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    table.AddHeaderCell(new Cell().Add(new Paragraph("Transaction Date"))
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBackgroundColor(new DeviceRgb(10, 98, 187))
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    table.AddHeaderCell(new Cell().Add(new Paragraph("Amount (Rs.)"))
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBackgroundColor(new DeviceRgb(10, 98, 187))
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Counter for serial number
                    int serialNumber = 1;

                    // Loop through each item in the invoice and add its details to the table
                    foreach (var item in invoice.Items)
                    {
                        // Add serial number
                        table.AddCell(new Cell().Add(new Paragraph(serialNumber.ToString()))
                            .SetTextAlignment(TextAlignment.CENTER));

                        // Add item description
                        table.AddCell(new Cell().Add(new Paragraph(item.DescriptionName))
                            .SetTextAlignment(TextAlignment.LEFT));

                        // Add transaction date (you can replace 'item.TransactionDate' with the correct field)
                        // table.AddCell(new Cell().Add(new Paragraph(item.TransactionDate.ToString("dd/MM/yyyy")))
                        table.AddCell(new Cell().Add(new Paragraph(item.TransactionDate.ToString("dd/MM/yyyy")))
                            .SetTextAlignment(TextAlignment.CENTER));

                        // Add amount (total price in INR)
                        table.AddCell(new Cell().Add(new Paragraph(item.Amount.ToString("C", new System.Globalization.CultureInfo("en-IN"))))
                            .SetTextAlignment(TextAlignment.RIGHT));

                        // Increment serial number
                        serialNumber++;
                    }

                    // Add the table to the document
                    document.Add(table);


                    // Total Amount
                    document.Add(new Paragraph($"Total Paid Amount: {invoice.TotalAmount.ToString()}")
                        .SetTextAlignment(TextAlignment.RIGHT));




                    // Add a blank space (optional)
                    document.Add(new Paragraph(" "));

                    // Create a horizontal line separator
                    LineSeparator line = new LineSeparator(new SolidLine());

                    // Add the line to the document
                    document.Add(line);


                    // Combine with the relative path to the font
                    string fontPath = Path.Combine(invoice.wwwPathFile, "hindifonts", "Noto-Sans-Devanagari-Regular.ttf");

                    // Load the font that supports Hindi (Devanagari script)

                    PdfFont font = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);

                    // Add a blank space (optional)
                    document.Add(new Paragraph(" "));

                    Table tableFooter = new Table(new float[] { 3, 1, 1, 1 });
                    tableFooter.SetWidth(UnitValue.CreatePercentValue(100));

                    // Create the cell that will hold all the content (OfficeName, Address, PinCode)
                    Cell FooterCell = new Cell(1, 1) // Single cell in the first column
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBackgroundColor(new DeviceRgb(10, 98, 187))
                        .SetPadding(10); // Optional: To add padding inside the cell

                    // Add the Office Name paragraph
                    FooterCell.Add(new Paragraph("सेंट्रल ग्राउंड वाटर अथॉरिटी,मिनिस्ट्री ऑफ़ जल शक्ति, कस्मर्स कैंपस, ओलोफ पालमे मार्ग, हौज़ ख़ास,नई दिल्ली-110016")
                          .SetFont(font)
                        .SetFontSize(12)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the Address and State Name paragraph
                    FooterCell.Add(new Paragraph("Central Ground Water Authority,Ministry of Jal Shakti, CSMRS Campus, Olof Palme Marg, Hauz Khas, New Delhi-110016")
                        .SetFontSize(12)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the Pin Code paragraph
                    FooterCell.Add(new Paragraph("Phone: (011) 23383824 Fax: 23382051, 23386743")
                        .SetFontSize(12)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the Pin Code paragraph
                    FooterCell.Add(new Paragraph("Website: https://cgwa.mowr.gov.in/")
                        .SetFontSize(12)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the Office Name paragraph
                    FooterCell.Add(new Paragraph("पानी बचाएं जीवन बचाएं")
                          .SetFont(font)
                        .SetFontSize(12)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the Pin Code paragraph
                    FooterCell.Add(new Paragraph("SAVE WATER - SAVE LIFE")
                        .SetFontSize(12)
                        .SetFontColor(new DeviceRgb(255, 255, 255)));

                    // Add the single cell to the table
                    tableFooter.AddCell(FooterCell);

                   document.Add(tableFooter);


                    // Close the Document
                    document.Close();
                    return (stream.ToArray(),1,"Found Seccess");
                }
            }
            catch (Exception ex)
            {
                return (null,0, ex.Message + " Generate PDF - " + ex.InnerException);
            }
        }
    }

   
    public class Invoice
    {
        public Invoice()
        {
            Items = new List<InvoiceItem>();   
        }
        public string? InvoiceNumber { get; set; }
        public string? ReceiptID { get; set; }
        public string? InvoiceDate { get; set; } = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        public string? OfficeName { get; set; }
        public string? Address { get; set; }
        public string? StateName { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? ProjectName { get; set; }
        public string? AppTypeDesc { get; set; }
        public string? AppPurposeDesc { get; set; }
        public string? CompanyPANCardNo { get; set; }
        public string? CompanyGSTNo { get; set; }
        public string? wwwPathFile { get; set; }
        public string? PinCode { get; set; }       
        public List<InvoiceItem> Items { get; set; }
        public decimal TotalAmount { get; set; }
       
    }
    public class InvoiceItem
    {
        public string? DescriptionName { get; set; }
        public DateTime TransactionDate { get; set; }        
        public decimal Amount { get; set; }
        
    }
}
