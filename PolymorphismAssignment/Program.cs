namespace PolymorphismAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an Employee object using the IQuittable interface type.
            IQuittable employee = new Employee();

            // Call the Quit method using polymorphism.
            employee.Quit();
        }
    }
}
