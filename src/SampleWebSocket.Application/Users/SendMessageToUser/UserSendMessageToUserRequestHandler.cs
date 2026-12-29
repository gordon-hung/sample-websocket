using SampleWebSocket.Core.Users;
using MediatR;

namespace SampleWebSocket.Application.Users.SendMessageToUser;

internal class UserSendMessageToUserRequestHandler(
	IUserWebSocketService userWebSocket) : IRequestHandler<UserSendMessageToUserRequest>
{
	public Task Handle(UserSendMessageToUserRequest notification, CancellationToken cancellationToken)
		=> userWebSocket.SendMessageToUserAsync(notification.UserId, notification.Risk, notification.Message, cancellationToken);
}
