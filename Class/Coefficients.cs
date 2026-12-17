using System;
using System.ComponentModel;

namespace ProjectTAU.Class
{
    public class Coefficients:INotifyPropertyChanged

    {
        #region INotify

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        private int _a0;
        public int A0
        {
            get { return _a0; }
            set
            {
                _a0 = value;
                OnPropertyChanged(nameof(A0));
            }
        }

        private int _a1;
        public int A1
        {
            get { return _a1; }
            set
            {
                _a1 = value;
                OnPropertyChanged(nameof(A1));
            }
        }

        private int _a2;
        public int A2
        {
            get { return _a2; }
            set
            {
                _a2 = value;
                OnPropertyChanged(nameof(A2));
            }
        }

        private int _a3;
        public int A3
        {
            get { return _a3; }
            set
            {
                _a3 = value;
                OnPropertyChanged(nameof(A3));
            }
        }

        private int _a4;
        public int A4
        {
            get { return _a4; }
            set
            {
                _a4 = value;
                OnPropertyChanged(nameof(A4));
            }
        }

        private int _a5;
        public int A5
        {
            get { return _a5; }
            set
            {
                _a5 = value;
                OnPropertyChanged(nameof(A5));
            }
        }

        private int _b0;
        public int B0
        {
            get { return _b0; }
            set
            {
                _b0 = value;
                OnPropertyChanged(nameof(B0));
            }
        }

        private int _b1;
        public int B1
        {
            get { return _b1; }
            set
            {
                _b1 = value;
                OnPropertyChanged(nameof(B1));
            }
        }

        private int _b2;
        public int B2
        {
            get { return _b2; }
            set
            {
                _b2 = value;
                OnPropertyChanged(nameof(B2));
            }
        }

        private int _b3;
        public int B3
        {
            get { return _b3; }
            set
            {
                _b3 = value;
                OnPropertyChanged(nameof(B3));
            }
        }

        private int _b4;
        public int B4
        {
            get { return _b4; }
            set
            {
                _b4 = value;
                OnPropertyChanged(nameof(B4));
            }
        }
        private int _b5;
        public int B5
        {
            get { return _b5; }
            set
            {
                _b5 = value;
                OnPropertyChanged(nameof(B5));
            }
        }

        public bool ANullCheck()
        {
            return A0 == 0 && A1 == 0 && A2 == 0 && A3 == 0 && A4 == 0 && A5 == 0;
        }

        public string IsSustainability()
        {
            double a5 = (double)A5;
            double a4 = (double)A4;
            double a3 = (double)A3;
            double a2 = (double)A2;
            double a1 = (double)A1;
            double a0 = (double)A0;
            if (A5 != 0 && A4 != 0 && A3 != 0 && A2 != 0 && A1 != 0 && A0!=0)
            {
                double e1 = (a0 * a3) / (a1 * a2);
                double e2 = (a1 * a4) / (a2 * a3);
                double e3 = (a2 * a5) / (a3 * a4);
                if (e1 < 0.468 && e2 < 0.468 && e3 < 0.468)
                {
                    return ("По критерию Липатова-Соколова система устойчива, " + $"e1={e1}; " + $"e2={e2}; " + $"e3={e3}");
                }
                else
                {
                    return "По критерию Липатова-Соколова система НЕ устойчива, " + $"e1={e1}; " + $"e2={e2}; " + $"e3={e3}";
                }

            }
            if (A5 != 0 && A4 != 0 && A3 != 0 && A2 != 0 && A1 != 0 && A0 == 0)
            {
                double e1 = (a1 * a4) / (a2 * a3);
                double e2 = (a2 * a5) / (a3 * a4);
                if (e1 < 0.468 && e2 < 0.468)
                {
                    return "По критерию Липатова-Соколова система устойчива, " + $"e1={e1}; " + $"e2={e2}";
                }
                else
                {
                    return "По критерию Липатова-Соколова система НЕ устойчива, " + $"e1={e1}; " + $"e2={e2}";
                }
            }
            if (A5 != 0 && A4 != 0 && A3 != 0 && A2 != 0 && A1 == 0 && A0 == 0)
            {
                double e1 = (a2 * a5) / (a3 * a4);
                if (e1 < 0.468)
                {
                    return "По критерию Липатова-Соколова система устойчива, " + $"e1={e1}";
                }
                else
                {
                    return "По критерию Липатова-Соколова система НЕ устойчива, " + $"e1={e1}";
                }
            }
            if (A5 != 0 && A4 != 0 && A3 != 0 && A2 == 0 && A1 == 0 && A0 == 0)
            {
                if (A5>0 && A4>0 && A3>0)
                {
                    return "По критерию Липатова-Соколова система устойчива";
                }
                else
                {
                    return "По критерию Липатова-Соколова система НЕ устойчива";
                }
            }

            if (A5 != 0 && A4 != 0 && A3 == 0 && A2 == 0 && A1 == 0 && A0 == 0)
            {
                if (A5 > 0 && A4>0)
                {
                    return "По критерию Липатова-Соколова система устойчива";
                }
                else
                {
                    return "По критерию Липатова-Соколова система НЕ устойчива";
                }
            }
            if (A5 != 0 && A4 == 0 && A3 == 0 && A2 == 0 && A1 == 0 && A0 == 0)
            {
                if (A5 > 0)
                {
                    return "По критерию Липатова-Соколова система устойчива";
                }
                else
                {
                    return "По критерию Липатова-Соколова система НЕ устойчива";
                }
            }

            else
            {
                return "Система не устойчива, т.к перед одним из операторов p нулевой коэффициент";
            }
        }

        public double RealPart(double w)
        {
            double real = 
                (A1*B1*Math.Pow(w, 8)
                -A1*B3*Math.Pow(w, 6)
                +A1*B5*Math.Pow(w, 4)
                -A3*B1*Math.Pow(w, 6)
                +A3*B3*Math.Pow(w, 4)
                -A3*B5*Math.Pow(w, 2)
                +A5*B1*Math.Pow(w, 4)
                -A5*B3*Math.Pow(w, 2)
                +A5*B5
                +A0*B0*Math.Pow(w, 10)
                -A0*B2*Math.Pow(w, 8)
                +A0*B4*Math.Pow(w, 6)
                -A2*B0*Math.Pow(w, 8)
                +A2*B2*Math.Pow(w, 6)
                -A2*B4*Math.Pow(w, 4)
                +A4*B0*Math.Pow(w, 6)
                -A4*B2*Math.Pow(w, 4)
                +A4*B4*Math.Pow(w, 2))/
                ((Math.Pow((A1*Math.Pow(w, 4)
                -A3*Math.Pow(w, 2)+A5),2))+Math.Pow((A0*Math.Pow(w, 5)-A2*Math.Pow(w, 3)+A4*w) ,2));
          
            return real;
        }

        public double ImagePart(double w)
        {
            double image = ((A1 * B0 * Math.Pow(w, 9)
                - A1 * B2 * Math.Pow(w, 7)
                + A1 * B4 * Math.Pow(w, 5)
                - A3 * B0 * Math.Pow(w, 7)
                + A3 * B2 * Math.Pow(w, 5)
                - A3 * B4 * Math.Pow(w, 3)
                + A5 * B0 * Math.Pow(w, 5)
                - A5 * B2 * Math.Pow(w, 3)
                + A5 * B4 * w
                - B1 * A0 * Math.Pow(w, 9)
                + A0 * B3 * Math.Pow(w, 7)
                - A0 * B5 * Math.Pow(w, 5)
                + A2 * B1 * Math.Pow(w, 7)
                - A2 * B3 * Math.Pow(w, 5)
                + A2 * B5 * Math.Pow(w, 3)
                - A4 * B1 * Math.Pow(w, 5)
                + A4 * B3 * Math.Pow(w, 3)
                - A4 * B5 * w))
                / ((Math.Pow((A1 * Math.Pow(w, 4)
                - A3 * Math.Pow(w, 2) + A5), 2)) + Math.Pow((A0 * Math.Pow(w, 5) - A2 * Math.Pow(w, 3) + A4 * w), 2));
            return image;
        }
    }
}
