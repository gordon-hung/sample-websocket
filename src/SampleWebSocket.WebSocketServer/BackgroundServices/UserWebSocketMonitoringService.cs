using SampleWebSocket.Core.Users;

namespace SampleWebSocket.WebSocketServer.BackgroundServices;

public class UserWebSocketMonitoringService(IUserWebSocketService userWebSocket) : BackgroundService
{
	protected override Task ExecuteAsync(CancellationToken stoppingToken)
		=> userWebSocket.MonitorConnectionsAsync(stoppingToken);
}
