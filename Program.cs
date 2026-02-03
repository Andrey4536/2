using System;

namespace DailyRoutine
{
    class Program
    {
        static void Main(string[] args)
        {
            // Просыпаюсь
            WakeUp();

            // Утренние процедуры
            BrushTeeth();
            Shower();
            GetDressed();

            // Завтрак
            EatBreakfast();

            // Учёба
            GoToWorkOrSchool();

            // Обед
            HaveLunch();

            // Продолжаю  учиться
            ContinueWorkOrStudy();

            // Вечер
            ReturnHome();
            Relax();
            Dinner();

            // Перед сном
            PrepareForSleep();
            Sleep();
        }

        static void WakeUp()
        {
            Console.WriteLine("Я проснулся и встаю с постели.");
        }

        static void BrushTeeth()
        {
            Console.WriteLine("Чищу зубы.");
        }

        static void Shower()
        {
            Console.WriteLine("Принимаю душ.");
        }

        static void GetDressed()
        {
            Console.WriteLine("Одеваюсь");
        }

        static void EatBreakfast()
        {
            Console.WriteLine("Завтракаю");
        }

        static void GoToWorkOrSchool()
        {
            Console.WriteLine("Отправляюсь на учёбу.");
        }

        static void HaveLunch()
        {
            Console.WriteLine("Обедаю.");
        }

        static void ContinueWorkOrStudy()
        {
            Console.WriteLine("Учусь дальше.");
        }

        static void ReturnHome()
        {
            Console.WriteLine("Возвращаюсь домой.");
        }

        static void Relax()
        {
            Console.WriteLine("Отдыхаю, смотрю телевизор ");
        }

        static void Dinner()
        {
            Console.WriteLine("Ужинаю.");
        }

        static void PrepareForSleep()
        {
            Console.WriteLine("Готовлюсь ко сну: умываюсь, переодеваюсь в пижаму.");
        }

        static void Sleep()
        {
            Console.WriteLine("Ложусь спать и засыпаю.");
        }
    }
}