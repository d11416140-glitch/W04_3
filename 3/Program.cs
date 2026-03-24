namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test std = new Test(78, 72);
            Test std2 = new Test(78, 72);
            
            
            std.setmid(88);
            std2.setmid(82);
            
            Console.WriteLine("1:"+std.getavg().ToString());

            int mid = std.getmid();
            int final = std.getfinal();

            Console.WriteLine(((mid+final)/2.0).ToString());

        }
    }
}
