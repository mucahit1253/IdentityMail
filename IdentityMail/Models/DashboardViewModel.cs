namespace IdentityMail.Models
{
    public class DashboardViewModel
    {
        public int UnreadCount { get; set; }
        public int StarredCount { get; set; }
        public int DraftCount { get; set; }
        public int TotalInboxCount { get; set; }
        public int SentCount { get; set; }
        public int TrashCount { get; set; }
        public List<string> ChartLabels { get; set; }
        public List<int> ChartCounts { get; set; }
        public List<InboxMessageViewModel> RecentMessages { get; set; }
    }
}
