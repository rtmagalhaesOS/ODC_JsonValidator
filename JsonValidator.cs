using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace JsonValidator
{
    public class JsonValidator : IJsonValidator
    {
        public void JsonValidate(byte[] jsonFile, byte[] jsonSchema, string licenseKey, out string errors)
        {
            if (jsonFile == null || jsonFile.Length == 0)
            {
                errors = "- JSON file content cannot be null or empty.";
                return;
            }

            if (jsonSchema == null || jsonSchema.Length == 0)
            {
                errors = "- JSON schema content cannot be null or empty.";
                return;
            }

            if (!string.IsNullOrEmpty(licenseKey))
            {
                License.RegisterLicense(licenseKey);
            }

            string jsonSchemaString = Encoding.UTF8.GetString(jsonSchema);
            string jsonDocumentString = Encoding.UTF8.GetString(jsonFile);

            errors = ValidateJson(jsonSchemaString, jsonDocumentString);
        }

        private static string ValidateJson(string jsonSchemaString, string jsonDocumentString)
        {
            try
            {
                JSchema schema = JSchema.Parse(jsonSchemaString);
                jsonDocumentString = jsonDocumentString.Trim();

                IList<ValidationError> validationErrors;
                bool isValid;

                if (jsonDocumentString.StartsWith("["))
                {
                    JArray jsonArray = JArray.Parse(jsonDocumentString);
                    isValid = jsonArray.IsValid(schema, out validationErrors);
                }
                else if (jsonDocumentString.StartsWith("{"))
                {
                    JObject jsonObject = JObject.Parse(jsonDocumentString);
                    isValid = jsonObject.IsValid(schema, out validationErrors);
                }
                else
                {
                    return "- JSON input is neither object nor array.";
                }

                if (isValid)
                    return "";

                var sb = new StringBuilder();
                foreach (var error in validationErrors)
                {
                    FormatError(error, sb);
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return $"- Exception: {ex.Message}";
            }
        }

        private static void FormatError(ValidationError error, StringBuilder sb)
        {
            if (error.LineNumber > 0 && error.LinePosition > 0)
            {
                sb.Append($"- {error.Message} Path: {error.Path} Line: {error.LineNumber}, Position: {error.LinePosition}\n");
            }
            else
            {
                sb.Append($"- {error.Message} Path: {error.Path}\n");
            }

            foreach (var childError in error.ChildErrors)
            {
                FormatError(childError, sb);
            }
        }
    }
}
