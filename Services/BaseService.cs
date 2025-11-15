using BiletRezervasyonSistemi.Models;

namespace BiletRezervasyonSistemi.Services;

public abstract class BaseService<T> : IService<T> where T : BaseModel
{
    protected readonly HttpClient _httpClient;

    protected BaseService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public abstract Task<IEnumerable<T>> GetAllAsync();
    public abstract Task<T?> GetByIdAsync(int id);
    public abstract Task<T> CreateAsync(T entity);
    public abstract Task<T> UpdateAsync(T entity);
    public abstract Task<bool> DeleteAsync(int id);
}

