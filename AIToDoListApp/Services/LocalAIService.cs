using AIToDoListApp.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace AIToDoList.Services
{
    public class LocalAIService
    {
        public async Task<string> GetPriorityAsync(TodoTask task)
        {
            using (var client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(new
                {
                    title = task.Title,
                    description = task.Description,
                    due = task.DueDate.ToString("yyyy-MM-dd")
                });

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("http://localhost:5000/priority", content);

                var result = await response.Content.ReadAsStringAsync();

                return result.Replace("\"", "").Trim();
            }
        }
    }
}