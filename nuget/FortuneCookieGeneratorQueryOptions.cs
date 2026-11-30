using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.FortuneCookieGenerator
{
    /// <summary>
    /// Query options for the Fortune Cookie Generator API
    /// </summary>
    public class FortuneCookieGeneratorQueryOptions
    {
        /// <summary>
        /// Optional fortune type: wisdom, prediction, advice, humor or motivational (case-insensitive); omitted or unrecognised picks a type at random
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
