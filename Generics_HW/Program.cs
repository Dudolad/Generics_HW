namespace Generics_HW
{
    public class Program
    {
        static void Main(string[] args)
        {
            Tree<int> tree = new Tree<int>();

            tree.AddRecursive(5);
            tree.AddRecursive(3);
            tree.AddRecursive(7);
            tree.AddIterative(2);
            tree.AddIterative(4);

            tree.InOrder(); 

            Console.WriteLine(tree.ContainsRecursive(4)); 
            Console.WriteLine(tree.ContainsIterative(10)); 
            Console.ReadKey();
        }
    }
}
