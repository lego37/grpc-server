namespace BugsnagUnity;

public interface IBreadcrumbs
{

	public void Leave(string message, Dictionary<String, Object> metadata, BreadcrumbType type) { }

	public void Leave(Breadcrumb breadcrumb) { }

	public List<Breadcrumb> Retrieve() { }

}

