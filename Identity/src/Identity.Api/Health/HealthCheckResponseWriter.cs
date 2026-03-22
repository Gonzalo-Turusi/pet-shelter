using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text;
using System.Text.Json;

namespace Identity.Api.Health;

public static class HealthCheckResponseWriter
{
    public static Task WriteResponse(HttpContext httpContext, HealthReport result)
    {
        httpContext.Response.ContentType = "application/json; charset=utf-8";

        var options = new JsonWriterOptions { Indented = true };
        
        using var memoryStream = new MemoryStream();
        using (var jsonWriter = new Utf8JsonWriter(memoryStream, options))
        {
            jsonWriter.WriteStartObject();
            jsonWriter.WriteString("status", result.Status.ToString());
            
            jsonWriter.WriteStartObject("results");
            foreach (var entry in result.Entries)
            {
                jsonWriter.WriteStartObject(entry.Key);
                jsonWriter.WriteString("status", entry.Value.Status.ToString());
                jsonWriter.WriteString("description", entry.Value.Description);
                
                if (entry.Value.Exception != null)
                {
                    jsonWriter.WriteString("exception", entry.Value.Exception.Message);
                }
                
                jsonWriter.WriteEndObject();
            }
            jsonWriter.WriteEndObject();
            
            jsonWriter.WriteEndObject();
        }

        return httpContext.Response.WriteAsync(Encoding.UTF8.GetString(memoryStream.ToArray()));
    }
}
