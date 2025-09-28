using System.Text;
using Newtonsoft.Json;

namespace Ambev.DeveloperEvaluation.Functional.Common;

/// <summary>
/// Helper methods for functional tests.
/// </summary>
public static class TestHelpers
{
    /// <summary>
    /// Creates a JSON StringContent for HTTP requests.
    /// </summary>
    /// <param name="obj">The object to serialize to JSON.</param>
    /// <returns>A StringContent with JSON content type.</returns>
    public static StringContent CreateJsonContent(object obj)
    {
        var json = JsonConvert.SerializeObject(obj);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    /// <summary>
    /// Deserializes JSON response content to a specified type.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="response">The HTTP response message.</param>
    /// <returns>The deserialized object.</returns>
    public static async Task<T> DeserializeResponse<T>(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(content) ?? throw new InvalidOperationException("Failed to deserialize response");
    }

    /// <summary>
    /// Deserializes JSON response content from ApiResponseWithData wrapper.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="response">The HTTP response message.</param>
    /// <returns>The deserialized data object.</returns>
    public static async Task<T> DeserializeApiResponse<T>(HttpResponseMessage response) where T : class
    {
        var content = await response.Content.ReadAsStringAsync();

        // Parse as JObject to handle dynamic structure
        var jsonObject = Newtonsoft.Json.Linq.JObject.Parse(content);
        var dataToken = jsonObject["data"];

        if (dataToken == null)
            throw new InvalidOperationException("No 'data' property found in API response");

        // Check if data contains another nested data (double wrapping)
        if (dataToken is Newtonsoft.Json.Linq.JObject dataObj && dataObj["data"] != null)
        {
            // Double wrapped - extract inner data
            dataToken = dataObj["data"];
        }

        var result = dataToken?.ToObject<T>();
        if (result == null)
            throw new InvalidOperationException("Failed to deserialize API response data");

        return result;
    }    /// <summary>
         /// API response wrapper class for deserialization.
         /// </summary>
    public class ApiResponseWithData<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }

    /// <summary>
    /// Creates a random string for testing purposes.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random string of the specified length.</returns>
    public static string GenerateRandomString(int length = 10)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    /// <summary>
    /// Creates a random email address for testing.
    /// </summary>
    /// <returns>A random email address.</returns>
    public static string GenerateRandomEmail()
    {
        return $"{GenerateRandomString(8)}@example.com";
    }
}