using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace examensb1
{
    class Vector
    {

        const int MAX = 50;
        private int[] v;
        private int n;



        public Vector()
        {
            n = 0;
            v = new int[MAX];

        }


        public void CargarRnd(int n1, int a, int b)
        {

            Random r = new Random();

            n = n1;

            for (int i = 1; i <= n; i++)
            {
                v[i] = r.Next(a, b);
            }
        }

        //public void CargarManual(int n1)
        //{

        //    n = n1;

        //    for (int i = 1; i <= n; i++)
        //    {
        //        v[i] = Conversions.ToInteger(Interaction.InputBox("", "", ""));
        //    }
        //}



        public string Descargar()
        {
            string s = "";

            for (int i = 1; i <= n; i++)
            {

                s = s + v[i] + "  |  ";
            }

            return s;
        }

        //examen

        //p1

        public void Ejercicio1(ref Vector R)
        {
            R.n = 0;

            for (int i = 1; i <= n; i++)
            {
                int cont = 0;


                for (int j = 1; j <= n; j++)
                {
                    if (v[i] == v[j])
                    {
                        cont++;
                    }
                }


                if (cont > 1)
                {

                    if (R.Existe_ele(v[i]) == false)
                    {
                        R.insertar(v[i]);
                    }
                }
            }
        }

        public bool Existe_ele(int ele)
        {
            int i = 1;
            bool ban = false;

            while ((i <= n) && (ban == false))
            {
                if (v[i] == ele)
                {
                    ban = true;
                }
                else
                {
                    i = i + 1;
                }

            }

            return ban;
        }

        public void insertar(int elemento)
        {
            n = n + 1; v[n] = elemento;

        }

        //P2

        public void ejercicio2(int a, int b, ref Vector R, ref Vector F)
        {
            R.n = 0;
            F.n = 0;

            for (int i = 1; i <= n; i++)
            {
                if (v[i] >= a && v[i] <= b && v[i] % 2 == 1)
                {
                    int c = 0;

                    // contar frecuencia
                    for (int j = 1; j <= n; j++)
                    {
                        if (v[i] == v[j])
                        {
                            c = c + 1;
                        }
                    }

                    // evitar repetir en R
                    if (R.Existe_ele(v[i]) == false)
                    {
                        R.insertar(v[i]);
                        F.insertar(c);
                    }
                }
            }
        }

    }
}
