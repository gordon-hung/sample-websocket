using SampleWebSocket.Core.Users;
using MediatR;

namespace SampleWebSocket.Application.Users.SendMessageToAll;

internal class UserSendMessageToAllRequestHandler(
	IUserWebSocketService userWebSocket) : IRequestHandler<UserSendMessageToAllRequest>
{
	public Task Handle(UserSendMessageToAllRequest notification, CancellationToken cancellationToken)
		=> userWebSocket.SendMessageToAllAsync(notification.Risk, notification.Message, cancellationToken);
}
