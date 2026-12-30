using System.ComponentModel.DataAnnotations;

namespace MoviesAPI.Models
{
	public class Movie
	{
		public Guid? Id { get; set; }

		public string? Title { get; set; }

		public string? MovieLanguage { get; set; }

		public string? ReleaseYear { get; set; }

		public string? OTT { get; set; }

		/// <summary>SQL Serverが更新のたびに変える値。更新するときは、取得した値をそのまま送り返す。</summary>
		[Timestamp]
		public byte[]? RowVersion { get; set; }
	}
}