public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private PlayerData _data = new PlayerData();
    public void Save(Currency balance)
    {
        _data.currencies[balance.Type] = balance.Amount;
    }

    public double Load(CurrencyType type)
    {
        throw new System.NotImplementedException();
    }

    public void Save(UpgradeType type, int level)
    {
        throw new System.NotImplementedException();
    }

    public int Load(UpgradeType type)
    {
        throw new System.NotImplementedException();
    }
}