using AiEngineeringCourse.Infrastructure.AI;
using Microsoft.Extensions.AI;

// Module 1: messages and structured outputs.
// Smoke test only — replace with your own exercises as you work through the course.

var client = ChatClientFactory.Create();

List<ChatMessage> history =
[
    new(ChatRole.System, "You are a concise assistant."),
    new(ChatRole.User, "In one sentence, what is a system prompt for?"),
];

var response = await client.GetResponseAsync(history);
Console.WriteLine(response.Text);

// TODO (course): multi-turn — append response.Messages to history and ask a follow-up.
// TODO (course): structured output — client.GetResponseAsync<T>(...) into a record.
