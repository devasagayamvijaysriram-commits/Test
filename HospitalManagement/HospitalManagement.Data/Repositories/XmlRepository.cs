using System.Linq.Expressions;
using System.Xml.Linq;
using System.Xml.Serialization;
using HospitalManagement.Domain.Interfaces;

namespace HospitalManagement.Data.Repositories;

// Repository Pattern Implementation with XML
public class XmlRepository<T> : IRepository<T> where T : class
{
    private readonly string _filePath;
    private readonly XmlSerializer _serializer;
    private List<T> _entities;

    public XmlRepository(string filePath)
    {
        _filePath = filePath;
        _serializer = new XmlSerializer(typeof(List<T>));
        _entities = LoadEntities();
    }

    private List<T> LoadEntities()
    {
        if (!File.Exists(_filePath))
        {
            return new List<T>();
        }

        try
        {
            using var reader = new StreamReader(_filePath);
            var result = _serializer.Deserialize(reader) as List<T>;
            return result ?? new List<T>();
        }
        catch
        {
            return new List<T>();
        }
    }

    private void SaveEntities()
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var writer = new StreamWriter(_filePath);
        _serializer.Serialize(writer, _entities);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await Task.FromResult(_entities.AsEnumerable());
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        var entity = _entities.FirstOrDefault(e => GetId(e) == id);
        return await Task.FromResult(entity);
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        var compiled = predicate.Compile();
        var results = _entities.Where(compiled);
        return await Task.FromResult(results);
    }

    public async Task<T> AddAsync(T entity)
    {
        SetId(entity, GetNextId());
        _entities.Add(entity);
        SaveEntities();
        return await Task.FromResult(entity);
    }

    public async Task UpdateAsync(T entity)
    {
        var id = GetId(entity);
        var index = _entities.FindIndex(e => GetId(e) == id);
        if (index >= 0)
        {
            _entities[index] = entity;
            SaveEntities();
        }
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = _entities.FirstOrDefault(e => GetId(e) == id);
        if (entity != null)
        {
            _entities.Remove(entity);
            SaveEntities();
        }
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        var exists = _entities.Any(e => GetId(e) == id);
        return await Task.FromResult(exists);
    }

    private int GetId(T entity)
    {
        var property = typeof(T).GetProperty("UserId") 
            ?? typeof(T).GetProperty("PatientId")
            ?? typeof(T).GetProperty("DoctorId")
            ?? typeof(T).GetProperty("AppointmentId")
            ?? typeof(T).GetProperty("NoteId");
        
        return property != null ? (int)(property.GetValue(entity) ?? 0) : 0;
    }

    private void SetId(T entity, int id)
    {
        var property = typeof(T).GetProperty("UserId") 
            ?? typeof(T).GetProperty("PatientId")
            ?? typeof(T).GetProperty("DoctorId")
            ?? typeof(T).GetProperty("AppointmentId")
            ?? typeof(T).GetProperty("NoteId");
        
        property?.SetValue(entity, id);
    }

    private int GetNextId()
    {
        if (_entities.Count == 0) return 1;
        return _entities.Max(e => GetId(e)) + 1;
    }
}

