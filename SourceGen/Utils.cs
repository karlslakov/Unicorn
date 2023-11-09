namespace SourceGen
{
    public static class Utils
    {
        public static string GetComponentJsonKey(string s)
        {
            string snake = ToSnakeCase(s);
            if (snake.EndsWith("_component"))
            {
                return snake.Substring(0, snake.Length - 10);
            }
            return snake;
        }
        public static string ToSnakeCase(string s)
        {
            return string.Concat(s.Select((x, i) => i > 0 && char.IsUpper(x) ? "_" + x.ToString() : x.ToString())).ToLower();
        }
        public static string ToPrivateFieldName(string s)
        {
            return string.IsNullOrEmpty(s) ? s : string.Concat('_', char.ToLower(s[0]), s.Substring(1));
        }
    }
}
