namespace WordCraft.Constants.Enums;

public enum CallStatuses
{
    Created = 1,
    Active = 2,
    FinishedByReceiver = 3,
    FinishedByRequester = 4,
    Finished = 5,
    Canceled = 6
}

public enum CallUpdateStatuses
{
    Accepted = 1,
    Canceled = 2,
    Finished = 3
}