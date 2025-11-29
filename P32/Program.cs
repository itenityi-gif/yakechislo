using System;
using System.Collections.Generic;
using System.IO; 

namespace P32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool playAgain = true;

            while (playAgain)
            {
                int low = 0;
                int high = 100;

                List<int> attempts = new List<int>(); 
                int tryNumber = 0; 

                while (true)
                {
                    int mid = (low + high) / 2;
                    attempts.Add(mid); 
                    tryNumber++;

                    int answer = NativeMethods.MessageBox(
                        IntPtr.Zero,
                        "Ваше число " + mid + "?",
                        "Вгадування",
                        (uint)MB_BTN.YESNO | (uint)MB_ICON.QUESTION);

                    if (answer == (int)RES.YES)
                    {

                        NativeMethods.MessageBox(
                            IntPtr.Zero,
                            "Я вгадав число: " + mid + "\nСпроба: " + tryNumber,
                            "Результат",
                            (uint)MB_BTN.OK | (uint)MB_ICON.ASTERISK);


                        int save = NativeMethods.MessageBox(
                            IntPtr.Zero,
                            "Бажаєте зберегти історію гри у файл?",
                            "Зберегти історію?",
                            (uint)MB_BTN.YESNO | (uint)MB_ICON.QUESTION);

                        if (save == (int)RES.YES)
                        {
                            SaveHistory(mid, tryNumber, attempts);
                        }

                        break;
                    }

                    int answer2 = NativeMethods.MessageBox(
                        IntPtr.Zero,
                        "Ваше число більше ніж " + mid + "?",
                        "Питання",
                        (uint)MB_BTN.YESNO | (uint)MB_ICON.QUESTION);

                    if (answer2 == (int)RES.YES)
                        low = mid + 1;
                    else
                        high = mid - 1;
                }

                int again = NativeMethods.MessageBox(
                    IntPtr.Zero,
                    "Хочете зіграти ще раз?",
                    "Гра завершена",
                    (uint)MB_BTN.YESNO | (uint)MB_ICON.QUESTION);

                if (again == (int)RES.NO)
                    playAgain = false;
            }
        }

        static void SaveHistory(int guessedNumber, int tryNumber, List<int> attempts)
        {
            using (StreamWriter sw = new StreamWriter("history.txt", true))
            {
                sw.WriteLine("=== Нова гра ===");
                sw.WriteLine("Дата: " + DateTime.Now);
                sw.WriteLine("Загадане число: " + guessedNumber);
                sw.WriteLine("Вгадано на спробі: " + tryNumber);
                sw.WriteLine("Історія спроб:");

                foreach (int a in attempts)
                {
                    sw.WriteLine(" - " + a);
                }

                sw.WriteLine(); 
            }

            NativeMethods.MessageBox(
                IntPtr.Zero,
                "Історію збережено в history.txt",
                "Готово",
                (uint)MB_BTN.OK | (uint)MB_ICON.ASTERISK);
        }
    }

    public enum MB_BTN : uint
    {
        OK = 0x00000000,
        OKCANCEL = 0x00000001,
        YESNOCANCEL = 0x00000003,
        YESNO = 0x00000004,
        RETRYCANCEL = 0x00000005
    }

    public enum MB_ICON : uint
    {
        HAND = 0x00000010,
        QUESTION = 0x00000020,
        EXCLAMATION = 0x00000040,
        ASTERISK = 0x00000080
    }

    public enum RES
    {
        OK = 1,
        CANCEL = 2,
        ABORT = 3,
        RETRY = 4,
        IGNORE = 5,
        YES = 6,
        NO = 7
    }
}
