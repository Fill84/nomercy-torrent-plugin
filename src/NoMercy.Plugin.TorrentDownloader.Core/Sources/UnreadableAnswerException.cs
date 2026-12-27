namespace NoMercy.Plugin.TorrentDownloader.Core.Sources;

/// <summary>
/// A source answered, and what it answered is not what it was asked for.
/// </summary>
/// <remarks>
/// Thrown by a reader rather than answered as no rows: nought rows is what a site with nothing looks like, and a
/// source that has stopped answering the question would then be dead with nothing anywhere to say so. The
/// message is the sentence the Sources page shows, so it is written for the owner.
/// </remarks>
public sealed class UnreadableAnswerException(string message) : Exception(message);
