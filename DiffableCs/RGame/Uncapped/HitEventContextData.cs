namespace Uncapped;

public class HitEventContextData : IHitContextData, IContextData, IUnitTargetInputData
{
	public Unit Victim; //Field offset: 0x10
	public bool HitByProjectile; //Field offset: 0x18

	private override bool Uncapped.IHitContextData.HitByProjectile
	{
		private get { } //Length: 5
	}

	private override Unit Uncapped.IUnitTargetInputData.Target
	{
		private get { } //Length: 5
	}

	public HitEventContextData() { }

	private override void Uncapped.IContextData.Release() { }

	private override bool Uncapped.IHitContextData.get_HitByProjectile() { }

	private override Unit Uncapped.IUnitTargetInputData.get_Target() { }

}

