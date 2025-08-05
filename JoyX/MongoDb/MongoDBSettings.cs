namespace JoyX.MongoDb;

public class MongoDBSettings
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string UsersCollectionName { get; set; } = null!;
    public string FriendShipsCollectionName { get; set; } = null!;
    public string GroupsCollectionName { get; set; } = null!;
    public string RoomsCollectionName { get; set; } = null!;
    public string MessagesCollectionName { get; set; } = null!;
    public string PostsCollectionName { get; set; } = null!;
    public string LikesCollectionName { get; set; } = null!;
    public string CommentsCollectionName { get; set; } = null!;
    public string ReelsCollectionName { get; set; } = null!;

}