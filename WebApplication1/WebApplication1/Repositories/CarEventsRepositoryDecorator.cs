using WebApi.Models;
using WebApi.Services;

namespace WebApi.Repositories;

public class CarEventsRepositoryDecorator : ICarRepository
{
    private readonly ICarRepository _innerRepository;
    private readonly ICarEventPublisher _publisher;

    public CarEventsRepositoryDecorator(ICarRepository innerRepository, ICarEventPublisher publisher)
    {
        _innerRepository = innerRepository;
        _publisher = publisher;
    }

    public List<Car> GetCars()
    {
        return _innerRepository.GetCars();
    }

    public Car? GetCarById(int id)
    {
        return _innerRepository.GetCarById(id);
    }

    public int CreateCar(Car car)
    {
        int id = _innerRepository.CreateCar(car);
        if (id > 0)
        {
            _publisher.PublishEvent(CarEventType.Create, car);
        }

        return id;
    }

    public bool UpdateCar(Car car)
    {
        var updated = _innerRepository.UpdateCar(car);
        if (updated)
        {
            _publisher.PublishEvent(CarEventType.Update, car);
        }

        return updated;
    }

    public bool DeleteCar(int id)
    {
        var existing = _innerRepository.GetCarById(id);
        if (existing == null)
        {
            return false;
        }

        var deleted = _innerRepository.DeleteCar(id);
        if (deleted)
        {
            _publisher.PublishEvent(CarEventType.Delete, existing);
        }

        return deleted;
    }
}
