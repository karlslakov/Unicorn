using System.Text;

namespace SourceGen
{
    public class Manager
    {
        public Dictionary<string, TypeDefinition> Definitions;
        private string _namespace;

        public Manager()
        {
            Definitions = new Dictionary<string, TypeDefinition>();
        }


        public int Parse(string codenamespace, string path)
        {
            StringBuilder builder = new StringBuilder();
            _namespace = codenamespace;
            builder.AppendLine($@"using Unicorn;
using System.Text.Json;

namespace {codenamespace}");
            builder.AppendLine("{");

            FileParser parser = new FileParser(builder, this);
            foreach (string file in Directory.EnumerateFiles(path, "*.uniml", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(file);
                parser.ParseAll(text, file);
            }

            CreateUnicornInitializer(builder);

            builder.AppendLine("}");

            string generatedCodeDir = Path.Combine(path, "Generated/");
            if (!Directory.Exists(generatedCodeDir))
            {
                Directory.CreateDirectory(generatedCodeDir);
            }
            File.WriteAllText(Path.Combine(generatedCodeDir, "Unicorn.Generated.g.cs"), builder.ToString());
            return 0;
        }

        private void CreateUnicornInitializer(StringBuilder output)
        {
            output.AppendLine(@"    public static class UnicornInitializer");
            output.AppendLine(@"    {");
            output.AppendLine($@"        public static void Init()");
            output.AppendLine(@"        {");
            output.AppendLine(@"            int index = ComponentId.NumComponents;");
            foreach (TypeDefinition typeDefinition in Definitions.Values)
            {
                if (typeDefinition.Type == DefinitionType.Component)
                {
                    output.AppendLine($@"            ComponentId<{typeDefinition.Name}>.Initialize(index++);");
                }
            }
            output.AppendLine($@"            RegisterFactories();
        }}

        private static void RegisterFactories()
        {{");
            foreach (TypeDefinition typeDefinition in Definitions.Values)
            {
                if (typeDefinition.Type == DefinitionType.Component)
                {
                    if (typeDefinition.Options.HasBlueprint)
                    {
                        output.AppendLine($@"            BlueprintSchemaFactories.AddFactory(""{Utils.GetComponentJsonKey(typeDefinition.Name)}"", () => new {typeDefinition.Name}Blueprint());");
                    }
                }
                else if (typeDefinition.Type == DefinitionType.Asset)
                {
                    output.AppendLine($@"            AssetFactories.AddFactory(""{Utils.ToSnakeCase(typeDefinition.Name)}"", () => new {typeDefinition.Name}());");
                }
            }
            output.AppendLine(@"        }");
            output.AppendLine(@"    }");
        }
    }
}
