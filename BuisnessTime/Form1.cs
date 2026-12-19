using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BuisnessTime
{
    
    public partial class Form1 : Form
    {
        int invoiceNum;
        double subTotal, total, tax;
        string invoiceFirst, invoiceSeccond, storeCode, clientName, ocr;


        public Form1()
        {
            InitializeComponent();
            storeCode = "";
            clientName = "";
            tax = 0;
            ocr = "0";
            invoiceNum = 1;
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
        }

        private void storeCodeTxt_TextChanged(object sender, EventArgs e)
        {
            storeCode = storeCodeTxt.Text;
            InvoiceUpdate();
            exampleTxt.Text = invoiceFirst + invoiceSeccond;
        }

        private void ocrTxt_TextChanged(object sender, EventArgs e)
        {
            ocr = ocrTxt.Text;
            InvoiceUpdate();
            exampleTxt.Text = invoiceFirst + invoiceSeccond;
        }

        private void clientNameTxt_TextChanged(object sender, EventArgs e)
        {
            clientName = clientNameTxt.Text;
            InvoiceUpdate();
            exampleTxt.Text = invoiceFirst + invoiceSeccond;
        }

        private void createBtn_Click(object sender, EventArgs e)
        {
            InvoiceUpdate();
            exampleTxt.Text = invoiceFirst + invoiceSeccond;
            invoiceNum++;
        }
    }
}
