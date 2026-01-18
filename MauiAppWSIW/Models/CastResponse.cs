using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MauiAppWSIW.Models
{
    class CastResponse
    {
        [JsonPropertyName("cast")]
        public List<CastMember> Cast { get; set; } = new();
    }
}
