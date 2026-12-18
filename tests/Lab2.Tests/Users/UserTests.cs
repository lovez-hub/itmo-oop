using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Results;
using Itmo.ObjectOrientedProgramming.Lab2.Users;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Users;

public class UserTests
{
    [Fact]
    public void UnreadStatusMessage()
    {
        var user = new User("Test");
        var message = new Message("Test", "Body", 7);
        user.RecieveMessage(message);

        AddMessageStatus result = user.ReturnStatus(message);

        Assert.Equal(
            new AddMessageStatus.Unreaded(message.Title),
            result);
    }

    [Fact]
    public void MarsAsRead()
    {
        var user = new User("Test");
        var message = new Message("Test", "Body", 7);
        user.RecieveMessage(message);

        AddMessageStatus result = user.MarkMessage(message);
        Assert.Equal(
            new AddMessageStatus.Readed(message.Title),
            result);
    }

    [Fact]
    public void AlreadyReadedCheck()
    {
        var user = new User("Test");
        var message = new Message("Test", "Body", 7);
        user.RecieveMessage(message);
        user.MarkMessage(message);

        AddMessageStatus result = user.MarkMessage(message);
        Assert.Equal(
            new AddMessageStatus.AlreadyReaded(message.Title),
            result);
    }

    [Fact]
    public void DuplicateDeliveryKeepsReadStatus()
    {
        var user = new User("Test");
        var message = new Message("Title", "Body", 1);
        user.RecieveMessage(message);
        user.MarkMessage(message);
        user.RecieveMessage(message);
        Assert.IsType<AddMessageStatus.Readed>(user.ReturnStatus(message));
        Assert.Equal(0, user.GetUnreadMessagesCount());
    }
}
