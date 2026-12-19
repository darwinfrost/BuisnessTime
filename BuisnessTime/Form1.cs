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
        int invoiceNum, ocr;
        double subTotal, total, tax;
        string invoiceFirst, invoiceSeccond, storeCode, clientName;

        private void createBtn_Click(object sender, EventArgs e)
        {
            exampleTxt.Text = invoiceFirst + invoiceSeccond;
            invoiceNum++;
        }

        public Form1()
        {
            InitializeComponent();
            storeCode = "";
            clientName = "";
            tax = 0;
            ocr = 0;
            invoiceNum = 1;
            subTotal = 0;
            total = 0;
            invoiceFirst = "________________________________________________\r\n" +
            " Napa Auto Parts| NAPA Auto Parts - "+storeCode+"\r\n" +
            "                           | "+DateTime.Now.ToString()+"|Invoice# "+invoiceNum.ToString()+"\r\n" +
            "________________________________________________\r\n" +
            " SOLD TO: "+clientName+"                  |           OCR\r\n" +
            "                                    |            "+ocr.ToString()+"\r\n" +
            "________________________________________________\r\n" +
            "PART NUMBER\t|DESCRIPTION\t|Quantity     |PRICE   |\r\n";
            invoiceSeccond = "________________________________________________\n" +
            "Subtotal: "+subTotal.ToString()+"     TAX: "+tax.ToString()+"%     Total: "+total.ToString()+"\n" +
            "________________________________________________";
        }
    }
}
