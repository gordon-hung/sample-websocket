using SampleWebSocket.Core.Users;
using MediatR;

namespace SampleWebSocket.Application.Users.ForceDisconnectAllUsers;

internal class UserForceDisconnectAllUsersRequestHandler(IUserWebSocketService userWebSocket) : IRequestHandler<UserForceDisconnectAllUsersRequest>
{
	public Task Handle(UserForceDisconnectAllUsersRequest request, CancellationToken cancellationToken)
		=> userWebSocket.ForceDisconnectAllUsersAsync(cancellationToken);
}
