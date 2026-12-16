public interface ICurrencyRepository
{
    void Save(Currency balance);
    double Load(CurrencyType type);
}
