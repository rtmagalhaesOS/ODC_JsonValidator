using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using System.Text;
using System;

namespace JsonValidator
{
    public class JsonValidator : IJsonValidator
    {
        public void JsonValidate(byte[] jsonFile, byte[] jsonSchema, string licenseKey, out string errors)
        {
            if (!string.IsNullOrEmpty(licenseKey))
            {
                // replace with your license key
                License.RegisterLicense(licenseKey);
            }

            // Read the JSON Schema and JSON Document 
            string jsonSchemaString = Encoding.UTF8.GetString(jsonSchema);
            string jsonDocumentString = Encoding.UTF8.GetString(jsonFile);

            errors = ValidateJson(jsonSchemaString, jsonDocumentString);
        }
        static string ValidateJson(string jsonSchemaString, string jsonDocumentString)
        {
            string output = "";
            try
            {
                JSchema schema = JSchema.Parse(jsonSchemaString);
                jsonDocumentString = jsonDocumentString.Trim();

                if (jsonDocumentString.StartsWith("["))
                {
                    // Validate the whole array against the schema
                    JArray jsonArray = JArray.Parse(jsonDocumentString);
                    if (!jsonArray.IsValid(schema, out IList<ValidationError> errors))
                    {
                        foreach (var error in errors)
                        {
                            output += FormatError(error);
                        }
                    }
                }
                else if (jsonDocumentString.StartsWith("{"))
                {
                    JObject jsonObject = JObject.Parse(jsonDocumentString);
                    if (!jsonObject.IsValid(schema, out IList<ValidationError> errors))
                    {
                        foreach (var error in errors)
                        {
                            output += FormatError(error);
                        }
                    }
                }
                else
                {
                    output += "- JSON input is neither object nor array.";
                }

                return output;
            }
            catch (Exception ex)
            {
                return $"- Exception: {ex.Message}";
            }
        }
        static string FormatError(ValidationError error)
        {
            if (error.LineNumber > 0 && error.LinePosition > 0)
            {
                return $"- {error.Message} Path: {error.Path} Line: {error.LineNumber}, Position: {error.LinePosition}\n";
            }
            else
            {
                return $"- {error.Message} Path: {error.Path}\n";
            }
        }
    }
}