using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Users;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients.Adapters;

public class UserRecipientAdapter : IRecipient
{
    private readonly IUser _user;

    public UserRecipientAdapter(IUser user)
    {
        _user = user;
    }

    public void ReceiveMessage(IMessage message)
    {
        _user.RecieveMessage(message);
    }
}