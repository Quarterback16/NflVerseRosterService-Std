using CsvHelper.Configuration.Attributes;
using System;

namespace NflVerseRosterService_Std
{
	public class PlayerWeeklyRosterState
	{
		[Name("season")]
		public int Season { get; set; }
		[Name("team")]
		public string Team { get; set; }
		[Name("position")]
		public string Position { get; set; }
		[Name("depth_chart_position")]
		public string DepthChartPosition { get; set; }
		[Name("jersey_number")]
		public int? JerseyNumber { get; set; }
		[Name("status")]
		public string Status { get; set; }
		[Name("full_name")]
		public string FullName { get; set; }
		[Name("first_name")]
		public string FirstName { get; set; }
		[Name("last_name")]
		public string LastName { get; set; }
		[Name("birth_date")]
		public DateTime? BirthDate { get; set; }
		[Name("height")]
		public int? Height { get; set; }
		[Name("weight")]
		public int? Weight { get; set; }
		[Name("college")]
		public string College { get; set; }
		[Name("headshot_url")]
		public string HeadshotUrl { get; set; }
		[Name("week")]
		public int Week { get; set; }
		[Name("rookie_year")]
		public int? RookieYear { get; set; }

		public override string ToString() => $"{FullName} {Status}";

	}
}
