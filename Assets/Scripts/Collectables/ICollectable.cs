namespace ZagroTest.Collectable
{
    public interface ICollectable
    {
        CollectableType Type { get; }
        string ItemName { get; }
        int Score { get; }

        void Collect();
    }
}