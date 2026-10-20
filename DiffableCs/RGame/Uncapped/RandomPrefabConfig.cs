namespace Uncapped;

public class RandomPrefabConfig : RandomConfig<PrefabWithWeight>
{
	public PrefabWithWeight[] Prefabs; //Field offset: 0x18

	public virtual PrefabWithWeight[] ElementList
	{
		 get { } //Length: 5
	}

	public RandomPrefabConfig() { }

	public virtual PrefabWithWeight[] get_ElementList() { }

}

