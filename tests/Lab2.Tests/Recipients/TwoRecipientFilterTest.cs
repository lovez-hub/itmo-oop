using Itmo.ObjectOrientedProgramming.Lab2.Filters;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Adapters;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Decorates;
using Itmo.ObjectOrientedProgramming.Lab2.Topics;
using Itmo.ObjectOrientedProgramming.Lab2.Users;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Recipients;

public class TwoRecipientFilterTest
{
    [Fact]
    public void ShouldFilterTwoRecipients()
    {
        var user = new User("Test");

        var recipient1 = new UserRecipientAdapter(user);

        var recipient2 = new UserRecipientAdapter(user);
        var highPriorityFilter = new Filter(7);
        var filteredRecipient2 = new FilteringRecipientDecorator(recipient2, highPriorityFilter);

        var topic = new Topic("Topic");
        topic.AddRecipient(recipient1);
        topic.AddRecipient(filteredRecipient2);

        var message = new Message("Test", "Body", 5);

        topic.SendMessage(message);

        Assert.Equal(1, user.GetUnreadMessagesCount());
    }
}