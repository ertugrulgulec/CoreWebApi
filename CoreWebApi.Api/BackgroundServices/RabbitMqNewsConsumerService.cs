using System.Text;
using System.Text.Json;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CoreWebApi.Api.BackgroundServices
{
    public class RabbitMqNewsConsumerService : BackgroundService
    {
        private readonly ILogger<RabbitMqNewsConsumerService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private IConnection? _connection;
        private IModel? _channel;
        private string _queueName = "news_queue";

        public RabbitMqNewsConsumerService(
            ILogger<RabbitMqNewsConsumerService> logger,
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _configuration = configuration;
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                var hostName = _configuration["RabbitMQ:HostName"] ?? "rabbitmq-queue";
                var portStr = _configuration["RabbitMQ:Port"];
                int port = int.TryParse(portStr, out var p) ? p : 5672;
                var userName = _configuration["RabbitMQ:UserName"] ?? "guest";
                var password = _configuration["RabbitMQ:Password"] ?? "guest";
                _queueName = _configuration["RabbitMQ:QueueName"] ?? "news_queue";

                _logger.LogInformation("[RabbitMQ Consumer] Connecting to {Host}:{Port} queue '{Queue}'...", hostName, port, _queueName);

                var factory = new ConnectionFactory
                {
                    HostName = hostName,
                    Port = port,
                    UserName = userName,
                    Password = password,
                    DispatchConsumersAsync = true
                };

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                // Queue declaration (durable=true)
                _channel.QueueDeclare(
                    queue: _queueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null
                );

                _channel.BasicQos(prefetchSize: 0, prefetchCount: 10, global: false);

                _logger.LogInformation("[RabbitMQ Consumer] Connected and ready to process messages from '{Queue}'.", _queueName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[RabbitMQ Consumer] Initialization error. Consumer will attempt reconnection on execute loop.");
            }

            return base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();

            if (_channel == null)
            {
                _logger.LogWarning("[RabbitMQ Consumer] Channel is null. Retrying connection...");
                return;
            }

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                _logger.LogInformation("[RabbitMQ Consumer] Received message of {ByteCount} bytes.", body.Length);

                bool success = await ProcessNewsMessageAsync(message);

                if (success)
                {
                    // Manual BasicAck
                    _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                    _logger.LogInformation("[RabbitMQ Consumer] Message successfully processed and ACKed (DeliveryTag: {Tag}).", ea.DeliveryTag);
                }
                else
                {
                    // Manual BasicNack (requeue = false to prevent infinite loop poison message)
                    _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                    _logger.LogWarning("[RabbitMQ Consumer] Message processing failed. NACKed without requeue (DeliveryTag: {Tag}).", ea.DeliveryTag);
                }
            };

            _channel.BasicConsume(queue: _queueName, autoAck: false, consumer: consumer);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task<bool> ProcessNewsMessageAsync(string jsonMessage)
        {
            try
            {
                using var doc = JsonDocument.Parse(jsonMessage);
                var root = doc.RootElement;

                string title = root.TryGetProperty("title", out var titleProp) ? titleProp.GetString() ?? "" : "";
                string content = root.TryGetProperty("content", out var contentProp) ? contentProp.GetString() ?? "" : "";
                string spot = root.TryGetProperty("spot", out var spotProp) ? spotProp.GetString() ?? "" : "";
                string newsUrl = root.TryGetProperty("news_url", out var urlProp) ? urlProp.GetString() ?? "" : "";
                string newsDateStr = root.TryGetProperty("news_date", out var dateProp) ? dateProp.GetString() ?? "" : "";
                int domainId = root.TryGetProperty("domain_id", out var domProp) && domProp.TryGetInt32(out var dId) ? dId : 1;
                int urlId = root.TryGetProperty("url_id", out var uProp) && uProp.TryGetInt32(out var uId) ? uId : 1;

                if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(newsUrl))
                {
                    _logger.LogWarning("[RabbitMQ Consumer] Received invalid news message without title or URL.");
                    return false;
                }

                DateTime newsDate = DateTime.UtcNow;
                if (!string.IsNullOrWhiteSpace(newsDateStr) && DateTime.TryParse(newsDateStr, out var parsedDt))
                {
                    newsDate = parsedDt.ToUniversalTime();
                }

                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Prevent duplicates by checking existing newsUrl
                bool exists = dbContext.News.Any(n => n.NewsUrl == newsUrl);
                if (!exists)
                {
                    var newsItem = new News
                    {
                        DomainId = domainId,
                        UrlId = urlId,
                        Title = title,
                        Spot = spot,
                        Content = content,
                        NewsUrl = newsUrl,
                        NewsDate = newsDate,
                        CreatedAt = DateTime.UtcNow
                    };

                    dbContext.News.Add(newsItem);
                    await dbContext.SaveChangesAsync();
                    _logger.LogInformation("[RabbitMQ Consumer] Saved news article: '{Title}' (ID: {Id})", newsItem.Title, newsItem.Id);
                }
                else
                {
                    _logger.LogInformation("[RabbitMQ Consumer] News article already exists in DB: '{NewsUrl}'", newsUrl);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[RabbitMQ Consumer] Exception occurred while parsing and saving news message.");
                return false;
            }
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }
    }
}
