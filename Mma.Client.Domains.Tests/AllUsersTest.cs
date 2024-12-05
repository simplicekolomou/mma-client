using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using NSubstitute;

namespace Mma.Client.Domains.Tests;

[TestFixture]
[TestOf(typeof(AllUsers))]
public class AllUsersTest
{

    [Test]
    public void Should_return_correct_users_number() {
        User user1 = new User("A123456", "Laurent Dupond", "exemple@gmail.com");
        User user2 = new User("A123457", "Jhon Doe", "exemple@gmail.com");
        IUserAndRoomAdo<User> repository = Substitute.For<IUserAndRoomAdo<User>>();

        repository.GetAll().Returns(new List<User>{user1, user2});

        IAllUsers allUsers = new AllUsers(repository);

        Assert.That(allUsers.GetUsers().Count, Is.EqualTo(2));
        Assert.That(allUsers.GetUsers(), Is.EqualTo(new List<User> { user1, user2 }).AsCollection);
    }
}
