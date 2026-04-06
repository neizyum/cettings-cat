using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace settings_app
{
    internal class squid
    {
        // ошибки аборта
        public class CantParse : Exception {public CantParse( string msg): base(msg) { }}
        public class NoRoots : Exception {public NoRoots(string msg) : base(msg) { }}
        public class InfinityRoots : Exception { public InfinityRoots() : base("x - любое число") { } }

        public double a { get; set;}
        public double b { get; set;}
        public double c { get; set; }

        public squid(double A, double B, double C) 
        {
            a = A;
            b = B;
            c = C;
        }
        public squid(string A , string B, string C)
        {
            string[] ret = {"",""};
            try { a = Parsed(A); ret[0] += "0"; } catch (FormatException) { ret[1] += "a - не число\n"; ret[0] += "1"; }
            try { b = Parsed(B); ret[0] += "0"; } catch (FormatException) { ret[1] += "b - не число\n"; ret[0] += "1"; }
            try { c = Parsed(C); ret[0] += "0"; } catch (FormatException) { ret[1] += "c - не число"; ret[0] += "1"; }
            string msg = string.Join(";", ret); // жоин обьединяет элементы и пишет через ; там через сплит разделяется обратно

            if (ret[0] != "000") throw new CantParse(msg);
        }

        public double D { get { return b * b - 4 * a * c; }}

        /// <summary>тайп как тайп</summary>
        /// <returns>0. any <br/>1. x=0 <br/> 2. x=-c/b (bx+c) <br/> 3. sqrt(-c/a) (ax^2+c) <br/> 4. -b/a (x(ax+b)) <br/> 5:D <br/> no roots <br/> -1(cx=0) -3(sqrt-) -5(D-)</returns>
        public int getType()
        {
            if (a == 0 && b == 0 && c == 0) return 0;
            if ((a != 0 && b == 0 && c == 0) || (a == 0 && b != 0 && c == 0)) return 1;
            if (a == 0 && b == 0 && c != 0) return -1;
            if (a == 0 && b != 0 && c != 0) return 2;
            if (a != 0 && b == 0 && c != 0)
            {
                if (-c / a < 0) return -3;
                return 3;
            }
            if (a != 0 && b != 0 && c == 0) return 4;
            if (D < 0) return -5;
            return 5;
        }
        public string Type()
        {
            switch (getType())
            {
                case 0: return "x - любое число";
                case 1: return "0x = 0";
                case 2: return "bx + c";
                case 3: return "ax^2+c";
                case 4: return "x(ax+b)";
                case 5: return "b^2 - 4ac";
                case -1: return "коофицент c != 0, невозможно";
                case -3: return "ax^2+c, отрицательный корень";
                case -5: return "b^2 - 4ac, отрицательный дискриминант";
                default: throw new Exception("неизвестная ошибка, прошу зарепортить на гитхабе (ссылко) или написать мне в тг (ссылко)");
            }
        }
        public double x1()
        {
            switch (getType())
            {
                case 0: throw new InfinityRoots();
                case 1: return 0;
                case 2: return -c/b;
                case 3: return Math.Sqrt(-c/a);
                case 4: return 0;
                case 5: return -b+ D /2*a;
                case -1: throw new NoRoots ("c != 0");
                case -3: throw new NoRoots ("отрицательный квадратный корень");
                case -5: throw new NoRoots ("отрицательный дискриминант");
                default: throw new Exception ("неизвестная ошибка, прошу зарепортить на гитхабе (ссылко) или написать мне в тг (ссылко)");
            }
        }
        public double x2()
        {
            switch (getType())
            {
                case 0: return double.NaN;
                case 1: return double.NaN;
                case 2: return double.NaN;
                case 3: return -Math.Sqrt(-c / a);
                case 4: return -b/a;
                case 5: return -b - D / 2 * a;
                case -1: throw new NoRoots ("c != 0");
                case -3: throw new NoRoots ("отрицательный квадратный корень");
                case -5: throw new NoRoots ("отрицательный дискриминант");
                default: throw new Exception ("неизвестная ошибка, прошу зарепортить на гитхабе (ссылко) или написать мне в тг (ссылко)");
            }
        }
        static double Parsed(string a)
        {
            if (a.Replace(" ","") == "") return 0;
            return double.Parse(a.Replace(',', '.'));
        }
    }
}
