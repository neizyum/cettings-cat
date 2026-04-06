using static settings_app.squid;

namespace settings_app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e) { }

        /// <summary>проверит положительное число нет и вернет его со знаком для отображения </summary>
        static string tos(double a)
        {
            if (a >= 0) return $"+{a}";
            return $"{a}";
        }
        /// <summary>вся телега с изменением текстбокса, возвращает исходные состояния и проверки тутже на число</summary>
        private void check(TextBox tb)
        {
            button1.Enabled = true;
            tb.ForeColor = Color.Black;

            Ansver.Text = "Enter numbers . . .";
            label1.Text = "ax²+bx+c=0";
            info.Visible = false;

            //if (tb.Text != "")
            //{
            //    try { double.Parse(tb.Text); }
            //    catch (FormatException)
            //    {
            //        button1.Enabled = false;
            //        tb.ForeColor = Color.Red;
            //    }
            //}

        }
        private void button1_Click_1(object sender, EventArgs e)
        {


            try
            {
                var cc = new squid(TBA.Text, TBB.Text, TBC.Text);
                double x1 = cc.x1();
                double x2 = cc.x2();
                Ansver.Text = $"{(!double.IsNaN(x1) ? x1.ToString()+"\n": "")}{(!double.IsNaN(x2) ? x2.ToString() : "")}"; //иснан говорит нан это или нет | условие ? тру : фалс  
                string sb = tos(cc.b);
                string sc = tos(cc.c);

                switch (cc.getType()) // в зависимости от типа уравнения выводится инфа
                {
                    case 1:
                        label1.Text = $"{cc.a}x²{sb}x{sc}=0";
                        break;
                    case 2:
                        label1.Text = $"{cc.b}x{sc}=0";
                        break;
                    case 3:
                        label1.Text = $"{cc.a}x²{sc}=0";
                        break;
                    case 4:
                        label1.Text = $"x({cc.a}x{sb})=0";
                        break;
                    case 5:
                        label1.Text = $"{cc.a}x²{sb}x{sc}=0";
                        info.Text = $"D = {cc.D}";
                        info.Visible = true;
                        break;
                    case -1:
                        label1.Text = $"{cc.c}x=0";
                        break;
                    case -3:
                        label1.Text = $"{cc.a}x²{sc}=0";
                        break;
                    case -5:
                        label1.Text = $"{cc.a}x²{sb}x{sc}=0";
                        info.Text = $"D = {cc.D}";
                        info.Visible = true;
                        break;
                }
            }
            catch (InfinityRoots ex) { Ansver.Text = ex.Message; label1.Text = "0x=0";}
            catch (CantParse ex) 
            { 
                Ansver.Text = ex.Message.Split(';')[1];

                int bin = Convert.ToInt32(ex.Message.Split(";")[0],2); //0b111
                if ((bin & 0b001) != 0) TBC.ForeColor = Color.Red;
                if ((bin & 0b010) != 0) TBB.ForeColor = Color.Red;
                if ((bin & 0b100) != 0) TBA.ForeColor = Color.Red;
            }
            catch (NoRoots ex) { Ansver.Text = $"No roots, {ex.Message}";}
        }
        private void TBA_TextChanged(object sender, EventArgs e)
        { check((TextBox)sender); }
    }
}
