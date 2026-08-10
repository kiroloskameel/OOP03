namespace OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 Q1
            //Method Overloading (): هو كتابة دالتين أو أكثر في نفس الكلاس بنفس الاسم ولكن بـ بارامترات
            //مختلفة (من حيث العدد أو النوع). يحدث أثناء الـ Compile-time.
            //Method Overriding (): هو إعادة كتابة دالة موجودة في الكلاس الأب (Base Class) داخل
            //الكلاس الابن (Derived Class) بنفس الاسم ونفس البارامترات تماماً لتغيير وظيفتها، بشرط أن تكون دالة الأب virtual ودالة الابن override.

            //Static Binding (): يتم فيه تحديد الدالة المراد استدعاؤها أثناء الترجمة (Compile-time) مثل دالة Overloading.
            //Dynamic Binding (): يتم فيه تحديد الدالة المراد استدعاؤها أثناء التشغيل (Runtime) بناءً
            //على نوع الكائن الفعلي المخزن في الذاكرة وليس النوع المعلن عنه، ويحدث هذا مع الدوال التي تم عمل override لها.

            #endregion

            #region Part 02 Q2
            //a) تمنع الكلاس من أن يتم وراثته، وهي مفيدة لحماية الكلاس من التعديل أو لأسباب تتعلق بالأداء.  

            //b) Sealed Class: كلاس كامل مغلق لا يمكن الوراثة منه مطلقاً.
            //Sealed Method: دالة في كلاس ابن تم عمل override لها، ووضع كلمة sealed عليها لمنع أي كلاس حفيد (يرث من هذا الابن) من أن يعيد كتابتها أو يعمل لها override مرة أخرى.

            //c) لا، لا يمكن. لأن كلمة sealed وُجدت خصيصاً لكسر سلسلة الـ Overriding ومنع أي كلاسات مشتقة مستقبلاً من تعديل سلوك هذه الدالة.
            #endregion

            #region Part 2 
            Driver driver = new Driver(101, "Ahmed Mohamed", "0123456789");
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = driver;

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Tahrir St", "Cairo"));
            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Nile St", "Giza"), 30);
            InternationalShipment inter = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Berlin St", "Berlin"), "Germany", 100);

            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(inter);

            center.PrintAllShipments();

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...\n");
            DeliveryHelper.PrintShipmentDetails(std);
            DeliveryHelper.PrintShipmentDetails(exp);
            DeliveryHelper.PrintShipmentDetails(inter);

            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...\n");
            Console.WriteLine($"Original Weight : {std.Weight} KG");

            std.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {std.Weight} KG");

            std.UpdateWeight(5, 0.5m); 
            Console.WriteLine($"Updated Weight After Packing : {std.Weight} KG");

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Printing Using Shipment[]...\n");
            Shipment[] mixedCargo = new Shipment[] { std, exp, inter };
            foreach (Shipment s in mixedCargo)
            {
                s.PrintShipment();
                Console.WriteLine();
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Demonstrating Sealed Behaviors:");

            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH004", "Docs", 1, 50, new DeliveryAddress("London St", "London"), "UK", 20);
            priority.GenerateCustomsReport(); 

            CompletedShipment completed = new CompletedShipment("SH005", "Books", 2, 30, new DeliveryAddress("Riyadh St", "Riyadh"));
            Console.WriteLine($"Completed Shipment {completed.TrackingCode} created successfully (Class is Sealed and cannot be inherited).");
            Console.WriteLine("==========================================");

            Console.ReadLine();
            #endregion
        }
    }
}
