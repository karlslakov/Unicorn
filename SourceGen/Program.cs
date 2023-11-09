namespace SourceGen
{
    internal class Program
    {
        static int Main(string[] args)
        {
            return new Manager().Parse(args[1], args[0]);
        }
    }
}