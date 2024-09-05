namespace WordCraft.Constants.Enums;

public enum CallStatuses
{
    Created = 1,
    Active = 2,
    FinishedByReceiver = 3,
    FinishedByRequester = 4,
    Canceled = 5
}

public enum CallUpdateStatuses
{
    Accepted = 1,
    Canceled = 2,
    Finished = 3
}