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
        }
    }
}
