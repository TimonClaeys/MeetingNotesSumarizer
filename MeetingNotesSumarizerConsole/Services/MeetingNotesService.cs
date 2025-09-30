using System;
using MeetingNotesSumarizerConsole.Models;

namespace MeetingNotesSumarizerConsole.Services;

public class MeetingNotesService
{
  private readonly SemanticKernelService _semanticKernelService;
  private readonly string _promptFolder = "Prompts";

  public MeetingNotesService(SemanticKernelService semanticKernelService)
  {
    _semanticKernelService = semanticKernelService;
  }

  public async Task<MeetingSummary> ProcessMeetingNotesAsync(string meetingNotes)
  {
    var summarizer = await _semanticKernelService.LoadPrompt(Path.Combine(_promptFolder, "SummarizeMeeting.txt"), "SummarizeMeeting");
    var actionItemExtractor = await _semanticKernelService.LoadPrompt(Path.Combine(_promptFolder, "ExtractActionItems.txt"), "ExtractActionItems");
    var decisionExtractor = await _semanticKernelService.LoadPrompt(Path.Combine(_promptFolder, "ExtractDecisions.txt"), "ExtractDecisions");

    var summaryResult = await _semanticKernelService.RunAsync(summarizer, meetingNotes);
    var actionItemsResult = await _semanticKernelService.RunAsync(actionItemExtractor, meetingNotes);
    var decisionsResult = await _semanticKernelService.RunAsync(decisionExtractor, meetingNotes);

    return new MeetingSummary
    {
      Summary = summaryResult.GetValue<string>() ?? string.Empty,
      ActionItems = (actionItemsResult.GetValue<string>() ?? string.Empty).Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).ToList(),
      Decisions = (decisionsResult.GetValue<string>() ?? string.Empty).Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).ToList()
    };
  }
}