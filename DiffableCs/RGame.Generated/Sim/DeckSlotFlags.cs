namespace Sim;

[Flags]
public enum DeckSlotFlags
{
	DeckSlotNone = 0,
	DeckSlotCore = 1,
	DeckSlotAdvancedCore = 2,
	DeckSlotFoundry = 4,
	DeckSlotAdvancedFoundry = 8,
	DeckSlotStarforge = 16,
	DeckSlotAdvancedStarforge = 32,
	DeckSlotWild = 64,
	DeckSlotWildAnyFoundry = 128,
	DeckSlotWildAnyStarforge = 256,
}

