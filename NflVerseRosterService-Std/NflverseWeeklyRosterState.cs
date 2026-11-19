using System.Collections.Generic;
using System.Linq;

namespace NflVerseRosterService_Std
{
	public class NflVerseWeeklyRosterState
	{
		public List<PlayerWeeklyRosterState> WeeklyRosterRecords { get; set; }
			= new List<PlayerWeeklyRosterState>();

		public int MaxWeek() => WeeklyRosterRecords.Max(p => p.Week);
		public int MinWeek() => WeeklyRosterRecords.Min(p => p.Week);
	}
}
