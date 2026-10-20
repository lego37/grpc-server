namespace Doozy.Runtime.UIDesigner.Components;

[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class UIRescaler : UIBehaviour
{
	private RectTransform m_RectTransform; //Field offset: 0x20
	[SerializeField]
	private Vector2 ReferenceSize; //Field offset: 0x28
	[SerializeField]
	private Vector2 TargetSize; //Field offset: 0x30
	[SerializeField]
	private bool ContinuousUpdate; //Field offset: 0x38

	public bool continuousUpdate
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 340
	}

	public Vector2 referenceSize
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public Vector2 targetSize
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public UIRescaler() { }

	public bool get_continuousUpdate() { }

	public RectTransform get_rectTransform() { }

	public Vector2 get_referenceSize() { }

	public Vector2 get_targetSize() { }

	private void LateUpdate() { }

	protected virtual void OnEnable() { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public void set_continuousUpdate(bool value) { }

	public void set_referenceSize(Vector2 value) { }

	public void set_targetSize(Vector2 value) { }

	public void UpdateScale() { }

}

