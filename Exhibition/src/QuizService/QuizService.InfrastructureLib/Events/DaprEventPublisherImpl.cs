using System;
using System.Collections.Generic;
using System.Text;
using Dapr.Client;
using global::QuizService.ApplicationLib.Events;
using QuizService.ApplicationLib.Events;


    namespace QuizService.InfrastructureLib.Events;

    /// <summary>
    /// Sender events via Dapr pub/sub-komponenten "pubsub" (sat op i AppHost)
    /// </summary>
    public class DaprEventPublisherImpl(DaprClient dapr) : IEventPublisher
    {
        public async Task PublishAsync<T>(string topic, T @event) =>
            await dapr.PublishEventAsync("pubsub", topic, @event);
    }

