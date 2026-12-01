using NPCRAGSystem.Tests;

Console.WriteLine("Reply length");
ReplyLengthTests.All();

Console.WriteLine("\nLLM JSON parsing");
JsonTests.All();

Console.WriteLine("\nKnowledge gate");
GateTests.All();

Console.WriteLine("\nSubject levels and half-knowledge");
LevelTests.All();

Console.WriteLine("\nPeople in your life");
PeopleTests.All();

Console.WriteLine("\nWhereabouts, public faces, offstage people");
WhereaboutsTests.All();

Console.WriteLine("\nPrompt contents");
PromptTests.All();

Console.WriteLine("\nLore scope");
LoreScopeTests.All();

Console.WriteLine("\nCalendar");
CalendarTests.All();

Console.WriteLine("\nTrust and gaslighting");
TrustTests.All();

Console.WriteLine("\nMoods settling and gossip travelling");
MoodGossipTests.All();

Console.WriteLine("\nSettings");
ConfigTests.All();

Console.WriteLine("\nEngine protocol (local socket)");
NetworkTests.All();

Console.WriteLine("\nKnowledge validator");
ValidatorTests.All();

return T.Summary();
