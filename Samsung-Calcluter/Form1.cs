using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace practice
    {
        public partial class frm_cal : Form
        {
           
            private bool lastWasEqual = false;

            public frm_cal()
            {
                InitializeComponent();          
             }

          private void but_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            string key = btn.Text;
            if (lastWasEqual)
            {
                txt_cal.Text = "";
                txt_result.Text = "";
                lastWasEqual = false;
            }

           
           if (char.IsDigit(key, 0))
            {
                txt_cal.Text += key;
            }
        }

        private void but_Click2(object sender, EventArgs e)

        {
            Button btn = sender as Button;
            if (btn == null) return;
            string symbol = btn.Text;

            char lastChar = txt_cal.Text.Length > 0 ? txt_cal.Text[txt_cal.Text.Length - 1] : '\0';

            if (symbol == ".")
            {
                int i = txt_cal.Text.Length - 1;
                bool foundDecimal = false;
                while (i >= 0)
                {
                    char c = txt_cal.Text[i];
                    if (c == '.')
                    {
                        foundDecimal = true;

                        break;
                    }
                    //اذا قابل +-*/ يوقف البحث
                    if (!(char.IsDigit(c)))
                        break;

                    i--;
                }
                if (!foundDecimal)
                {
                    if (txt_cal.Text.Length == 0)
                        txt_cal.Text += "0.";
                    else if (!(char.IsDigit(lastChar)))
                    {
                        txt_cal.Text += "0.";

                    }

                    else txt_cal.Text += ".";

                }
                return;
            }

            // في حال آخر زر كان = وضغط المستخدم عملية حسابية
            if (lastWasEqual && txt_result.Text != "" &&
                (symbol == "+" || symbol == "-" || symbol == "×" || symbol == "*" || symbol == "÷" || symbol == "/"))
            {
                txt_cal.Text = txt_result.Text;
             
                txt_result.Text = "";
                lastWasEqual = false;
            }

            if (symbol == "+" || symbol == "-" || symbol == "×" || symbol == "*" || symbol == "÷" || symbol == "/")
            {
                string op = symbol == "×" ? "*" : (symbol == "÷" ? "/" : symbol);

                if (txt_cal.Text.Length == 0 && op == "-")
                {
                    txt_cal.Text = "-";
                    return;
                }
                else if (txt_cal.Text.Length == 0)
                {
                    txt_cal.Text = "";
                    return;
                }
                //منع عمليتين متتاليتين 
                if (txt_cal.Text.Length > 0 && (lastChar == '+' || lastChar == '-' || lastChar == '*' || lastChar == '/'))
                {//يستبدل العملية السابقه بالجديده
                    txt_cal.Text = txt_cal.Text.Substring(0, txt_cal.Text.Length - 1) + op;
                }
                else
                {
                    txt_cal.Text += op;
                }
                return;
            }

            if (symbol == "%")
            {
                if (txt_cal.Text == "")
                    return;

                string lastNumber = "";
                int i = txt_cal.Text.Length - 1;

                while (i >= 0 && char.IsDigit(txt_cal.Text[i]))
                {
                    lastNumber = txt_cal.Text[i] + lastNumber;
                    i--;
                }

                if (lastNumber == "")
                    return;

                double num = double.Parse(lastNumber) / 100.0;

                double current;
                if (txt_result.Text == "")
                    current = num;
                else
                    current = double.Parse(txt_result.Text) * num;

                txt_result.Text = current.ToString();

                txt_cal.Text += "%";
            }

            if (symbol == "C")
            {
                txt_cal.Text = "";
                txt_result.Text = "";
                lastWasEqual = false;
                return;
            }

            if (symbol == "⌫")
            {
                if (txt_cal.Text.Length > 0)
                {
                    txt_cal.Text = txt_cal.Text.Substring(0, txt_cal.Text.Length - 1);
                }
                return;
            }
            if (symbol == "( )")
            {
                if (txt_cal.Text.Length == 0)
                {
                    txt_cal.Text += "(";
                    return;
                }

                char LastChar = txt_cal.Text[txt_cal.Text.Length - 1];

                int openCount = txt_cal.Text.Count(c => c == '(');
                int closeCount = txt_cal.Text.Count(c => c == ')');

                // إغلاق القوس
                if (openCount > closeCount && (char.IsDigit(LastChar) || LastChar == ')'))
                {
                    txt_cal.Text += ")";
                    return;
                }

                // فتح القوس بعد رقم = ضرب تلقائي
                if (char.IsDigit(lastChar) || lastChar == ')')
                {
                    txt_cal.Text += "*(";
                    return;
                }

                // فتح القوس بعد عملية
                if (lastChar == '+' || lastChar == '-' || lastChar == '*' || lastChar == '/')
                {
                    txt_cal.Text += "(";
                    return;
                }
            }

            if (symbol == "+/-")
            {
                int i = txt_cal.Text.Length - 1;
                if (i < 0)
                {
                    txt_cal.Text += "(-";
                    return;
                }
                //شرط اذا اخر ادخال كان رقم
                if (char.IsDigit(txt_cal.Text[i]))
                {//نهاية الرقم
                    int end = i;
                    //بداية البحث
                    int start = end;
                    //نحدد بداية الرقم 
                    while (start >= 0 && (char.IsDigit(txt_cal.Text[start]) || txt_cal.Text[start] == '.')) start--;
                    start++;
                    //استخراج الرقم
                    string number = txt_cal.Text.Substring(start, end - start + 1);
                    //نحول الرقم الى سالب
                    txt_cal.Text = txt_cal.Text.Substring(0, start) + "(-" + number + ")";
                    return;
                }
                else
                {
                    txt_cal.Text += "(-";
                    return;
                }
            }




            if (symbol == "=")
            {

                
                // إذا ضغط = مرة ثانية → انقل النتيجة إلى شاشة العملية
                if (lastWasEqual && txt_result.Text != "")
                {
                    txt_cal.Text = txt_result.Text;

                    txt_result.Text = "";
                   
                    lastWasEqual =false;
                    return;
                }
                    // لو لا توجد عملية لا تحسب
                    if (txt_cal.Text.Length == 0)
                    return;

                // تجهيز المعادلة للحساب
                string expr = txt_cal.Text.Replace("×", "*").Replace("÷", "/");

                // تنفيذ العملية الحسابية
                DataTable dt = new DataTable();
               txt_result.Text = dt.Compute(expr, "").ToString();

                // تسجيل أن آخر زر كان =
                lastWasEqual = true;
                return;
            }
        }
    

    private void frm_cs_Load(object sender, EventArgs e)
        {

        }


        private void txt_cal_TextChanged(object sender, EventArgs e)
        {

        }       
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void but_exsit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
  

        

      

