using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Gallery.Models
{
    public class PictureInfo
    {
        [JsonPropertyName("index")]
        public int Index { get; set; }
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; }

        public int likesCount {get; private set;} = 0 ;
        public void Like()
        {
            likesCount++;
        }
        public void Dislike()
        {
            likesCount--;
            if (likesCount < 0)
                likesCount = 0;
        }

    }
}
