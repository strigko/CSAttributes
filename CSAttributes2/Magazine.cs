using System;
using System.Collections.Generic;
using System.Text;

namespace CSAttributes2
{
    public struct Magazine
    {
        public string title { get; set; }
        public string publisher { get; set; }
        public DateTime releaseDate { get; set; }
        public int pages { get; set; }

        public Magazine(string title, string publisher, DateTime releaseDate, int pages)
        {
            this.title = title;
            this.publisher = publisher;
            this.releaseDate = releaseDate;
            this.pages = pages;
        }

        public override string ToString()
            => $"Title: {title}\nPublisher: {publisher}\nRelease date: {releaseDate:yyyy-MM-dd}\nPages: {pages}";
    }
}
