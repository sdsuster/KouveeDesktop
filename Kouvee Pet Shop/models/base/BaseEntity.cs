using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Kouvee_Pet_Shop.models
{
    public class BaseEntity
    {
        public long id { get; set; }

        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> created { get; set; }

        public String createdBy { get; set; }

        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> updated { get; set; }

        public String updatedBy { get; set; }
    }

    public class MicrosecondEpochConverter : UnixDateTimeConverter
    {
        private static readonly DateTime _epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteRawValue("null");
            }
            writer.WriteRawValue(((DateTime)value - _epoch).TotalMilliseconds + "");
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.Value == null) { return null; }
            return _epoch.AddMilliseconds((long)reader.Value);
        }
    }
}
