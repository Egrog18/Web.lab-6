using WebApi.Models;

namespace WebApi.Services;

public interface ICarEventPublisher
{
    void PublishEvent(CarEventType eventType, Car car);
}
