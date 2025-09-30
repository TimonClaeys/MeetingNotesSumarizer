using MeetingNotesSumarizerConsole.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var configuration = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

var services = new ServiceCollection()
  .AddSingleton<IConfiguration>(configuration)
  .AddSingleton<SemanticKernelService>()
  .AddSingleton<MeetingNotesService>()
  .BuildServiceProvider();

var meetingNotesService = services.GetRequiredService<MeetingNotesService>();

string meetingNotes = File.ReadAllText("meeting_note.txt");

var result = await meetingNotesService.ProcessMeetingNotesAsync(meetingNotes);

Console.WriteLine("=== MEETING SUMMARY ===");
Console.WriteLine(result.Summary);

Console.WriteLine("\n=== ACTION ITEMS ===");
foreach (var item in result.ActionItems)
  Console.WriteLine($"- {item}");

Console.WriteLine("\n=== DECISIONS ===");
foreach (var decision in result.Decisions)
  Console.WriteLine($"- {decision}");