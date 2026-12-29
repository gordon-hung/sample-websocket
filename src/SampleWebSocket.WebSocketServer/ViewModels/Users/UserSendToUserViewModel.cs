using System.ComponentModel.DataAnnotations;
using SampleWebSocket.Core.Users.Models;

namespace SampleWebSocket.WebSocketServer.ViewModels.Users;

public record UserSendToUserViewModel
{
	[Required]
	public UserMessageRisk Risk { get; init; } = UserMessageRisk.Low;
	[Required]
	public string Message { get; init; } = default!;
}
