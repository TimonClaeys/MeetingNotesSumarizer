using System;

namespace MeetingNotesSumarizerConsole.Models;

public class MeetingSummary
{
  public string Summary { get; set; } = string.Empty;
  public List<string> ActionItems { get; set; } = new List<string>();
  public List<string> Decisions { get; set; } = new List<string>();
}
