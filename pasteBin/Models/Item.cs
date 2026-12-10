namespace pasteBin.Models
{
    public class Item
    {
        public Item()
        {
            Id = Guid.NewGuid().ToString();
            Date = DateTime.Now;
        }
        public string Id { get; set; }

        public DateTime Date { get; set; }
        public string? Text { get; set; }
        public string? Ip { get; set; }
        public string? Image { get; set; }
        public string? Description { get; set; }

        /// <summary>After this moment the paste is hidden and then deleted. Null (older pastes) means it never expires.</summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary><see cref="Models.Theme.Light"/> or <see cref="Models.Theme.Dark"/>. Null (older pastes) means light.</summary>
        public string? Theme { get; set; }

    }
}
