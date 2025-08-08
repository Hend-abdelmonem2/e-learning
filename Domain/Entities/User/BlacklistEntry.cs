namespace Domain.Entities.User
{
	public class BlacklistEntry
	{
		public Guid Id { get; set; } 
		public string Ip { get; set; }
		public string Reason { get; set; }
		public DateTime? ExpireAt { get; set; }
	}
}
