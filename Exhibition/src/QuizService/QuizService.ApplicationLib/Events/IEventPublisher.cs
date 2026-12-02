using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Events;

// Sender events til andre services. Implementeres i Infrastructure (Dapr)
public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, T @event);
}
