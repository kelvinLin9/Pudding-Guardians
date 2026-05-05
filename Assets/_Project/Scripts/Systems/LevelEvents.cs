namespace ProjectSurvivor.Systems
{
    public readonly struct ExpCollectedEvent
    {
        public ExpCollectedEvent(int amount)
        {
            Amount = amount;
        }

        public int Amount { get; }
    }

    public readonly struct ExpChangedEvent
    {
        public ExpChangedEvent(int currentExp, int requiredExp, int level)
        {
            CurrentExp = currentExp;
            RequiredExp = requiredExp;
            Level = level;
        }

        public int CurrentExp { get; }
        public int RequiredExp { get; }
        public int Level { get; }
    }

    public readonly struct LevelUpEvent
    {
        public LevelUpEvent(int oldLevel, int newLevel)
        {
            OldLevel = oldLevel;
            NewLevel = newLevel;
        }

        public int OldLevel { get; }
        public int NewLevel { get; }
    }

    public readonly struct CardChoicesGeneratedEvent
    {
        public CardChoicesGeneratedEvent(int count)
        {
            Count = count;
        }

        public int Count { get; }
    }

    public readonly struct CardPickedEvent
    {
        public CardPickedEvent(string cardId)
        {
            CardId = cardId;
        }

        public string CardId { get; }
    }
}
