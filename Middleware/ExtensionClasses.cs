namespace practice.Middleware
{
    public static class ExtensionClasses
    {
        // Extension method used in CustomMiddleware
        public static void mycustomextensio(this string s)
        {
            // Simple implementation: write the string to console for demonstration
            Console.WriteLine(s);
        }
    }
}
