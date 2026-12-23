using System;
using System.Linq;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task6.V9.Lib
{
    public class DataService
    {
        public string MoveLetterToStart(string value)
        {
            string[] words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < words.Length; i++)
            {
                string w = words.GetValue(i).ToString();
                if (w.Length > 1)
                {
                    words.SetValue(w.Substring(w.Length - 1) + w.Substring(0, w.Length - 1), i);
                }
            }
            return string.Join(" ", words);
        }
    }
}
