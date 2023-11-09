namespace Unicorn
{
    public delegate IBlueprintSchema BlueprintSchemaFactory();
    public static class BlueprintSchemaFactories
    {
        private static Dictionary<string, BlueprintSchemaFactory> _factories;

        static  BlueprintSchemaFactories()
        {
            _factories = new Dictionary<string, BlueprintSchemaFactory>();
        }

        public static IBlueprintSchema GetSchema(string name)
        {
            return _factories[name]();
        }

        public static void AddFactory(string name, BlueprintSchemaFactory factory)
        {
            _factories[name] = factory;
        }
    }
}
