using System;
namespace MyCrud
{
    class Program
    {
        static void Main(string[] args)
        {
          string userName, Gender;
          int age, passWord, confirmPass, adminPass;

          Console.WriteLine("Student Form Registeration");

           Console.Write("UserName: ");
           userName = Console.ReadLine();
           Console.Write("Gender: ");
           Gender = Console.ReadLine();
           Console.Write("Age: ");
           age = Convert.ToInt32(Console.ReadLine());
           Console.Write("PassWord: ");
           passWord = Convert.ToInt32(Console.ReadLine());
           Console.Write("Comfirm PassWord: ");
           confirmPass = Convert.ToInt32(Console.ReadLine());
           Console.Write("PassWord Admin: ");
           adminPass = Convert.ToInt32(Console.ReadLine());

           if(confirmPass != passWord){
              Console.Write("Invalid PassWord");
           } else if(passWord == 12345 && adminPass == 2026){
              Console.WriteLine("NAME: VUTH VY");
              Console.WriteLine("GENDER: MALE");
              Console.WriteLine("AGE: 23");
              Console.WriteLine("PASSWORD: 12345");
              Console.WriteLine("CONFIRM PASSWORD: 12345");
              Console.WriteLine("PASSWORD ADMIN: 2026");
           }else{
            Console.WriteLine("Invalid Password or Admin Password");
           }

        }
    }
}