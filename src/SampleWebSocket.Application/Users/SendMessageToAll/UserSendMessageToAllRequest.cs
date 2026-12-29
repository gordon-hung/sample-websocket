using SampleWebSocket.Core.Users.Models;
using MediatR;

namespace SampleWebSocket.Application.Users.SendMessageToAll;
public record UserSendMessageToAllRequest(
	UserMessageRisk Risk,
	string Message) : IRequest;
