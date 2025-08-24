namespace XBD.MyConsolePro
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //List<string> names = ["<name>", "Ana", "Felipe"];
            //foreach (var name in names)
            //{
            //    Console.WriteLine($"Hello {name.ToUpper()}!");
            //}
            //Console.WriteLine("Hello, World!");
            //Program pro = new Program();
            //Console.WriteLine(test());
            ManualResetEvent manualResetEvent = new ManualResetEvent(false);
            /*
                初始化
             */
            //manualResetEvent.Reset();
            //Console.WriteLine("测试");
            /* if (manualResetEvent.WaitOne(2 * 1000)) 
             {
                 Console.WriteLine("测试");
                 manualResetEvent.Set();
             }*/

        }


        public void yuan() 
        {
            test();
        }


        class MyClass
        {
            public void Excute()
            {
                Test();
            }
            private void Test()
            { }
        }

        /// <summary>
        /// 
        /// </summary>
        public int test()
        {
            int a = 3;
            #region
            if (a > 2)
            {
                Console.WriteLine("测试成功");
                return 3;
            }
            else

            {
                return 6;
            }
            #endregion
        }
    }
}