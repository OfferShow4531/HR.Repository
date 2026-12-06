using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace HR.LeaveManagement.BlazorUI.Services.Base
{
    public partial class Client : IClient
    {
        public HttpClient HttpClient
        {
            get
            {
                return _httpClient;
            }
        }
    }

    public partial class Client
    {
        static partial void UpdateJsonSerializerSettings(JsonSerializerOptions settings)
        {
            settings.Converters.Add(new SafeDateTimeOffsetConverter());
            settings.Converters.Add(new SafeNullableDateTimeOffsetConverter());
        }
    }

    public class SafeDateTimeOffsetConverter : JsonConverter<DateTimeOffset>
    {
        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var s = reader.GetString();
                if (string.IsNullOrWhiteSpace(s))
                    return default;

                // Строки без смещения трактуем как UTC — иначе 0001-01-01 + (+05:00) выходит за MinValue
                if (DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal, out var dto))
                    return dto;
            }
            else if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            return reader.GetDateTimeOffset(); // запасной путь
        }

        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
            => writer.WriteStringValue(value);
    }

    public class SafeNullableDateTimeOffsetConverter : JsonConverter<DateTimeOffset?>
    {
        public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            var s = reader.GetString();
            if (string.IsNullOrWhiteSpace(s))
                return null;

            return DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture,
                       DateTimeStyles.AssumeUniversal, out var dto)
                ? dto
                : (DateTimeOffset?)null;
        }

        public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteStringValue(value.Value);
            else writer.WriteNullValue();
        }
    }
}
