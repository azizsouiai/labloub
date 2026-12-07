using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labloub.Controllers
{
    [Authorize]
    public class AIController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Simplified AI recognition for beginners
        // In a real scenario, you would use ML.NET or a cloud API
        [HttpPost]
        public IActionResult RecognizeWaste([FromBody] WasteRecognitionRequest request)
        {
            // Simplified rule-based classification for educational purposes
            // This is a beginner-friendly approach - in production, use ML.NET or cloud AI
            
            var itemName = request.ItemName?.ToLower() ?? "";
            var category = ClassifyWaste(itemName);
            
            return Json(new { 
                category = category,
                bin = GetBinForCategory(category),
                confidence = 0.85,
                message = GetMessageForCategory(category)
            });
        }

        private string ClassifyWaste(string itemName)
        {
            // Plastic items
            if (itemName.Contains("بلاستيك") || itemName.Contains("زجاجة") || 
                itemName.Contains("كيس") || itemName.Contains("علبة") ||
                itemName.Contains("plastic") || itemName.Contains("bottle"))
                return "plastic";

            // Paper items
            if (itemName.Contains("ورق") || itemName.Contains("كرتون") ||
                itemName.Contains("جرائد") || itemName.Contains("paper") ||
                itemName.Contains("cardboard"))
                return "paper";

            // Glass items
            if (itemName.Contains("زجاج") || itemName.Contains("قارورة") ||
                itemName.Contains("glass") || itemName.Contains("jar"))
                return "glass";

            // Organic items
            if (itemName.Contains("عضوي") || itemName.Contains("طعام") ||
                itemName.Contains("فواكه") || itemName.Contains("خضار") ||
                itemName.Contains("organic") || itemName.Contains("food"))
                return "organic";

            return "unknown";
        }

        private string GetBinForCategory(string category)
        {
            return category switch
            {
                "plastic" => "بلاستيك",
                "paper" => "ورق",
                "glass" => "زجاج",
                "organic" => "عضوي",
                _ => "غير معروف"
            };
        }

        private string GetMessageForCategory(string category)
        {
            return category switch
            {
                "plastic" => "هذا العنصر يذهب إلى سلة البلاستيك! ♻️",
                "paper" => "هذا العنصر يذهب إلى سلة الورق! 📄",
                "glass" => "هذا العنصر يذهب إلى سلة الزجاج! 🫙",
                "organic" => "هذا العنصر يذهب إلى سلة المواد العضوية! 🍎",
                _ => "لا يمكنني التعرف على هذا العنصر. حاول مرة أخرى! 🤔"
            };
        }

        [HttpPost]
        public IActionResult Chat([FromBody] ChatRequest request)
        {
            var userMessage = request.Message?.ToLower() ?? "";
            var response = GenerateChatResponse(userMessage);
            
            return Json(new { 
                message = response,
                timestamp = DateTime.Now
            });
        }

        private string GenerateChatResponse(string userMessage)
        {
            // Greetings
            if (userMessage.Contains("مرحبا") || userMessage.Contains("السلام") || 
                userMessage.Contains("hello") || userMessage.Contains("hi"))
            {
                return "مرحباً! أنا لبلوب بوت 🌱. كيف يمكنني مساعدتك اليوم؟ يمكنك أن تسألني عن أي عنصر تريد معرفة أين يجب وضعه!";
            }

            // Help requests
            if (userMessage.Contains("مساعدة") || userMessage.Contains("help") || 
                userMessage.Contains("ماذا") || userMessage.Contains("كيف"))
            {
                return "يمكنني مساعدتك في:\n" +
                       "• معرفة أين تضع أي عنصر من النفايات ♻️\n" +
                       "• رفع صورة لعنصر لتحليله 📸\n" +
                       "• اختيار عنصر من القائمة 🗂️\n" +
                       "• الإجابة على أسئلتك حول الرسكلة 💬\n" +
                       "جرب أن تسألني: 'أين أضع زجاجة بلاستيك؟'";
            }

            // Questions about specific items
            if (userMessage.Contains("أين") || userMessage.Contains("where"))
            {
                var itemName = ExtractItemName(userMessage);
                if (!string.IsNullOrEmpty(itemName))
                {
                    var category = ClassifyWaste(itemName);
                    if (category != "unknown")
                    {
                        return GetMessageForCategory(category) + 
                               $"\n\n💡 نصيحة: تأكد من تنظيف العنصر قبل وضعه في السلة!";
                    }
                }
                return "يمكنك أن تخبرني بالعنصر الذي تريد معرفة مكانه، أو اختر من القائمة أدناه!";
            }

            // Try to classify if it seems like an item name
            var categoryFromMessage = ClassifyWaste(userMessage);
            if (categoryFromMessage != "unknown")
            {
                return GetMessageForCategory(categoryFromMessage) + 
                       $"\n\n💡 نصيحة: تأكد من تنظيف العنصر قبل وضعه في السلة!";
            }

            // Default responses
            var defaultResponses = new[]
            {
                "أنا هنا لمساعدتك في الرسكلة! يمكنك أن تسألني عن أي عنصر أو ترفع صورة 📸",
                "جرب أن تسألني: 'أين أضع [اسم العنصر]؟' أو اختر من القائمة أدناه!",
                "يمكنني مساعدتك في معرفة أين تضع أي عنصر. ما الذي تريد معرفته؟ 🤔"
            };
            
            return defaultResponses[new Random().Next(defaultResponses.Length)];
        }

        private string ExtractItemName(string message)
        {
            // Try to extract item name from questions like "أين أضع زجاجة بلاستيك؟"
            var keywords = new[] { "أين", "أضع", "where", "put" };
            foreach (var keyword in keywords)
            {
                if (message.Contains(keyword))
                {
                    var parts = message.Split(new[] { keyword }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 1)
                    {
                        return parts[1].Trim();
                    }
                }
            }
            return message;
        }
    }

    public class WasteRecognitionRequest
    {
        public string? ItemName { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class ChatRequest
    {
        public string? Message { get; set; }
    }
}

