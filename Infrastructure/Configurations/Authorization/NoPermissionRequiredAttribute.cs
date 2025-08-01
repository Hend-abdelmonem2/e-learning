namespace Infrastructure.Configurations.Authorization
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class NoPermissionRequiredAttribute:Attribute
	{

	}
}
