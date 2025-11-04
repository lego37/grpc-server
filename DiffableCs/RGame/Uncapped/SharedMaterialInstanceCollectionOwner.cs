namespace Uncapped;

public class SharedMaterialInstanceCollectionOwner : IEnumerable<SharedMaterialInstance>, IEnumerable
{
	internal struct Enumerator : IEnumerator<SharedMaterialInstance>, IEnumerator, IDisposable
	{
		private Dictionary<Material, MaterialInUse> _materialsInUse; //Field offset: 0x0
		private Enumerator<Material, MaterialInUse> _enumerator; //Field offset: 0x8
		private SharedMaterialInstance _current; //Field offset: 0x40

		public override SharedMaterialInstance Current
		{
			 get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 74
		}

		internal Enumerator(Dictionary<Material, MaterialInUse> sharedMaterialInstances) { }

		public override void Dispose() { }

		public override SharedMaterialInstance get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	private Dictionary<Material, MaterialInUse> _materialsInUse; //Field offset: 0x10
	private IMaterialInstancePool _materialInstancePool; //Field offset: 0x18

	public SharedMaterialInstanceCollectionOwner(IMaterialInstancePool materialInstancePool) { }

	public Enumerator GetEnumerator() { }

	public int MaterialInstancesInUseCount(Material sharedMaterial) { }

	public void ReleaseMaterialInstance(Material sharedMaterial) { }

	private override IEnumerator<SharedMaterialInstance> System.Collections.Generic.IEnumerable<Uncapped.SharedMaterialInstance>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public PoolObject<Material> TakeMaterialInstance(Material sharedMaterial) { }

}

