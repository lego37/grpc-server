namespace Unity.VisualScripting;

[Obsolete("Use the new \"Add (Math/Generic)\" node instead.")]
[RenamedFrom("Unity.VisualScripting.GenericAdd")]
[RenamedFrom("Bolt.GenericAdd")]
[UnitCategory("Math/Generic")]
[UnitTitle("Add")]
public sealed class DeprecatedGenericAdd : Add<Object>
{

	public DeprecatedGenericAdd() { }

	public virtual object Operation(object a, object b) { }

}

