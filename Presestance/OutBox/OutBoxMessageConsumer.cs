namespace Domain.OutBox
{
	public sealed class OutBoxMessageConsumer
	{
		public Guid Id { get;  set; }
		public string Name { get;  set; }=string.Empty;
	}
}
