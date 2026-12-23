using System;

namespace Cinema.Model
{
    public sealed record MovieDeletionPlan(int MovieId, string Title, string ShowtimeIds,
        int Cancelled, int Ended, int Active, int Tickets)
    {
        public bool CanDelete => Active == 0 && Tickets == 0;
    }

    public class Movie
    {
        public string id { get; set; }
        public string title { get; set; }
        public string genre { get; set; }
        public string nation { get; set; }
        public int duration { get; set; }
        public string age { get; set; }
        public string trailer { get; set; }
        public DateTime? releasedate { get; set; }
        public string? pathposterfile { get; set; }
        public string? description { get; set; }
        public string ? status { get; set; }

        public Movie() { }

        public Movie(string id, string title, string genre, string nation, int duration,
                     string age, string trailer, string pathposterfile, DateTime? releaseDate = null, string? description = null, string? status = "Đang chiếu")
        {
            this.id = id;
            this.title = title;
            this.genre = genre;
            this.nation = nation;
            this.duration = duration;
            this.age = age;
            this.trailer = trailer;
            this.pathposterfile = pathposterfile;
            this.releasedate = releaseDate;
            this.description = description;
            this.status = status;
        }
    }
}
