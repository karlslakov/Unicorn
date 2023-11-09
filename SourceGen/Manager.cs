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
using System;
using System.Text.Json;

namespace {codenamespace}");
            builder.AppendLine("{");

            FileParser parser = new FileParser(this);
            foreach (string file in Directory.EnumerateFiles(path, "*.uniml", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(file);
                parser.ParseAll(text, file);
            }

            Generator generator = new Generator(this, builder);
            generator.GenerateAll();

            builder.AppendLine("}");

            string generatedCodeDir = Path.Combine(path, "Generated/");
            if (!Directory.Exists(generatedCodeDir))
            {
                Directory.CreateDirectory(generatedCodeDir);
            }
            File.WriteAllText(Path.Combine(generatedCodeDir, "Unicorn.Generated.g.cs"), builder.ToString());
            return 0;
        }

    }
}
