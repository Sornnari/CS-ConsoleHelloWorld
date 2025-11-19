using System.Reflection;

namespace ConsoleHelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                string name = "";
                int height = 0;
                string gender = "";
                int Weight = 0;
                bool isValidInput = false; // ตัวแปรตรวจสอบความถูกต้องของข้อมูล

                Console.WriteLine("Hello, World!");
                Console.WriteLine();
                //รับชื่อ
                do
                {
                    Console.Write("Please, input your full name (Eng) : ");
                    name = Console.ReadLine();
                    while (name.Length <2)
                    {
                        name = Console.ReadLine();
                    }

                    // 1. ตรวจสอบว่าว่างหรือไม่
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine(" Name cannot be empty. Please try again.");
                    }
                    // 2. ตรวจสอบว่ามีตัวเลขปนอยู่หรือไม่ (ต้องใช้ using System.Linq;)
                    else if (name.Any(char.IsDigit))
                    {
                        Console.WriteLine(" Name cannot contain numbers. Please try again.");
                    }

                    // เงื่อนไขวนซ้ำ: วนถ้าว่างเปล่า หรือ วนถ้ามีตัวเลข
                } while (string.IsNullOrWhiteSpace(name) || name.Any(char.IsDigit));

                Console.WriteLine("Hello, Welcome " + name);

                //รับส่วนสูง
                do
                {
                    Console.Write("Please fill in your height (cm) : ");
                    string heightInput = Console.ReadLine();

                    // ใช้ int.TryParse เพื่อพยายามแปลงค่าสตริงเป็นตัวเลข
                    // ถ้าแปลงสำเร็จ isValidInput จะเป็น true
                    isValidInput = int.TryParse(heightInput, out height);

                    if (!isValidInput)
                    {
                        Console.WriteLine(" Invalid input. Please enter height as a whole number (e.g., 175).");
                    }
                    else if (height <= 0) // ตรวจสอบเพิ่มเติมว่าส่วนสูงต้องมากกว่า 0
                    {
                        Console.WriteLine(" Height must be a positive number. Please try again.");
                        isValidInput = false; // กำหนดให้เป็น false เพื่อวนซ้ำ
                    }

                } while (!isValidInput); // วนซ้ำถ้ายังไม่ใช่ตัวเลขจำนวนเต็มที่ถูกต้อง

                //รับเพศ
                do
                {
                    Console.Write("Please fill in your gender (M/F for Male/Female) : ");
                    gender = Console.ReadLine().ToUpper(); // รับค่าและแปลงเป็นตัวพิมพ์ใหญ่ทันที

                    // ตรวจสอบว่าค่าที่ป้อนคือ "M" หรือ "F"
                    if (gender == "M" || gender == "F")
                    {
                        isValidInput = true;
                    }
                    else
                    {
                        Console.WriteLine(" Invalid gender input. Please enter only 'M' or 'F'.");
                        isValidInput = false;
                    }

                } while (!isValidInput); // วนซ้ำถ้าไม่ใช่ 'M' หรือ 'F'

                if (gender == "M")
                {
                    // ผู้ชายน้ำหนัก = ส่วนสูง - 100
                    Weight = height - 100;
                    Console.WriteLine("Gender selected: Male");
                }
                else // ต้องเป็น 'F' เพราะถูกตรวจสอบแล้วในลูป do-while
                {
                    // ผู้หญิงน้ำหนัก = ส่วนสูง - 110
                    Weight = height - 110;
                    Console.WriteLine("Gender selected: Female");
                }



                Console.WriteLine($"Calculation Complete:");
                Console.WriteLine($"Your ideal weight is {Weight} kg.");

                Console.WriteLine();
                Console.WriteLine("Press any key to end program");
                Console.ReadKey();

                //  ส่วนตัดสินใจ จะวนลูปต่อ หรือ จบโปรแกรม 
                Console.WriteLine("Press 'Q' to Quit, or any other key to Restart.");

                var keyInfo = Console.ReadKey(true); // รับค่าปุ่มกด(ไม่โชว์บนจอ)

                if (keyInfo.Key == ConsoleKey.Q)
                {
                    break; // ออกจาก Loop ใหญ่  จบโปรแกรม
                }

            }
        }
    }
}
