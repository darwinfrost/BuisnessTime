using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace BuisnessTime
{
    
    public partial class Form1 : Form
    {
        const int MAXPARTS = 50;
        int invoiceNum, numParts;
        double subTotal, total, tax;
        string invoiceFirst, invoiceSeccond, storeCode, clientName, ocr;



        string[] parts = new string[MAXPARTS];
        


        public Form1()
        {
            InitializeComponent();
            storeCode = "";
            clientName = "";
            tax = 0.18;
            ocr = "0";
            invoiceNum = 1;
            numParts = 0;
            subTotal = 0;
            total = 0;
            InvoiceUpdate();
        }

        public void InvoiceUpdate()
        {
                        invoiceFirst = "________________________________________________\r\n" +
            " Napa Auto Parts| NAPA Auto Parts - " + storeCode + "\r\n" +
            "                           | " + DateTime.Now.ToString() + "|Invoice# " + invoiceNum.ToString() + "\r\n" +
            "________________________________________________\r\n" +
            " SOLD TO: " + clientName + "                  |           OCR\r\n" +
            "                                    |            " + ocr + "\r\n" +
            "________________________________________________\r\n" +
            "PART NUMBER\t|DESCRIPTION\t|Quantity     |PRICE   |\r\n";

                        invoiceSeccond = "________________________________________________\n" +
                        "Subtotal: " + subTotal.ToString() + "     TAX: " + tax.ToString() + "%     Total: " + total.ToString() + "\n" +
                        "________________________________________________";

            if (numParts > 0)
            {
                string partsTxt = "";

                for (int index = 0; index < numParts; index++)
                {
                    partsTxt = partsTxt + parts[index];
                }

                exampleTxt.Text = invoiceFirst + partsTxt + invoiceSeccond;
            }
            else
            {
                exampleTxt.Text = invoiceFirst + invoiceSeccond;
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            if (partNumberTxt.Text.Length > 0 && quantityTxt.Text.Length > 0 && priceTxt.Text.Length > 0 && numParts < MAXPARTS)
            {
                parts[numParts] = partNumberTxt.Text.PadRight(28) + "|" + descTxt.Text.PadRight(32) + "|" + quantityTxt.Text.PadRight(15)+ "|" + priceTxt.Text+"|"+"\r\n";
                numParts++;
                subTotal += Math.Round(double.Parse(priceTxt.Text) * int.Parse(quantityTxt.Text), 2);
                total = Math.Round(subTotal + (subTotal * tax), 2);
                partNumberTxt.Text = "";
                descTxt.Text = "";
                quantityTxt.Text = "";
                priceTxt.Text = "";
                InvoiceUpdate();
            }
        }

        private void storeCodeTxt_TextChanged(object sender, EventArgs e)
        {
            storeCode = storeCodeTxt.Text;
            InvoiceUpdate();
        }

        private void ocrTxt_TextChanged(object sender, EventArgs e)
        {
            ocr = ocrTxt.Text;
            InvoiceUpdate();
        }

        private void clientNameTxt_TextChanged(object sender, EventArgs e)
        {
            clientName = clientNameTxt.Text;
            InvoiceUpdate();
        }

        private void createBtn_Click(object sender, EventArgs e)
        {
            InvoiceUpdate();

            try
            {
                StreamWriter sw = new StreamWriter("Invoice"+invoiceNum.ToString()+".txt");
                sw.WriteLine(exampleTxt.Text);
                sw.Close();
            }

            catch (Exception exep)
            {
                Console.WriteLine("Exception: " + exep.Message);
            }
            storeCodeTxt.Text = "";
            storeCode = "";
            ocrTxt.Text = "";
            ocr = "";
            clientNameTxt.Text = "";
            clientName = "";
            numParts = 0;
            invoiceNum++;
            InvoiceUpdate();
        }
    }
}
