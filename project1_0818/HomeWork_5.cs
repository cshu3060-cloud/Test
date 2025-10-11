using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project1_0818
{
    internal class HomeWork_5
    {
        public int studentNums = 5;// 5

        public int studentScore_1;
        public int studentScore_2;
        public int studentScore_3;
        public int studentScore_4;
        public int studentScore_5;

        public int[] studentScores;
        public float[] stu;
        public string[] st1;
        public HomeWork_5[] value;
        public string[] Name;

        public void Namm1() 
        {
         Name = new string[5];
         Name[0]="a";
         Name[1]="b";    
         Name[2]="c";
         Name[3]="d";
         Name[4]="e";
    
            Console.WriteLine (Name[0]);
            Console.WriteLine (Name[1]);
            Console.WriteLine (Name[2]);
            Console.WriteLine (Name[3]);
            Console.WriteLine (Name[4]);
        }
        public HomeWork_5()
        {
            studentScores = new int[10]; // 
            for (int i = 0; i < 10; i++)
            {

                studentScores[i] = 90;
                i = i + 1;

            }
        }
    }

}