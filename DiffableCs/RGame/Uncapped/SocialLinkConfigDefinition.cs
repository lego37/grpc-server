namespace Uncapped;

[CreateAssetMenu(fileName = "SocialLinkRewardConfigDefinition", menuName = "Scriptable Objects/Social Link Reward Configuration")]
public class SocialLinkConfigDefinition : ScriptableObject
{
	public SocialLinkRewardItemDefinition[] Items; //Field offset: 0x18

	public SocialLinkConfigDefinition() { }

	public SocialLinkConfig ToProto() { }

}

