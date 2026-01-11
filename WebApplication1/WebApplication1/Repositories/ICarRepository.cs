using WebApi.Models;

namespace WebApi.Repositories;

public interface ICarRepository
{
    List<Car> GetCars();

    Car? GetCarById(int id);

    int CreateCar(Car car);

    bool UpdateCar(Car car);

    bool DeleteCar(int id);
}
