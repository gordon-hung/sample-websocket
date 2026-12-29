using SampleWebSocket.Core.Users;
using MediatR;

namespace SampleWebSocket.Application.Users.ForceDisconnectUser;

internal class UserForceDisconnectUserRequestHandler(
	IUserWebSocketService userWebSocket) : IRequestHandler<UserForceDisconnectUserRequest>
{
	public Task Handle(UserForceDisconnectUserRequest request, CancellationToken cancellationToken)
		=> userWebSocket.ForceDisconnectUserAsync(request.UserId, cancellationToken);
}
