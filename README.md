# 🌱 لبلوب - مغامرة الرسكلة الذكية للأطفال التونسيين

مشروع تعليمي تفاعلي لتعليم الأطفال التونسيين (10+) كيفية الرسكلة بشكل صحيح باستخدام الألعاب والذكاء الاصطناعي.

## 🎯 المميزات

1. **لعبة الرسكلة التفاعلية** 🎮
   - لعبة سحب وإفلات للنفايات في السلال الصحيحة
   - نظام نقاط ونجوم
   - شارات لطيفة للإنجازات

2. **زبل بوت - مساعد ذكي** 🤖
   - مساعد ذكي للتعرف على النفايات
   - يخبرك أين تضع كل عنصر حسب معايير الرسكلة التونسية

3. **قسم التعلم** 📚
   - دروس عن الرسكلة في تونس
   - معلومات عن ألوان السلال
   - نصائح لتقليل النفايات
   - اختبارات تفاعلية

4. **نظام اللعب** 🏆
   - مستويات وشارات
   - تحديات يومية
   - لوحة متصدرين

## 🛠️ التقنيات المستخدمة

- ASP.NET Core MVC 9.0
- Entity Framework Core
- SQL Server (في Docker)
- ASP.NET Identity
- Bootstrap 5
- JavaScript (Vanilla)

## 📋 المتطلبات

- .NET 9 SDK
- Docker Desktop (لـ SQL Server)
- Visual Studio 2022 أو VS Code

## 🚀 خطوات التشغيل

### 1. تشغيل SQL Server في Docker

```bash
docker-compose up -d
```

هذا سيشغل SQL Server على المنفذ 1433.

### 2. تحديث قاعدة البيانات

```bash
dotnet ef database update
```

### 3. تشغيل التطبيق

```bash
dotnet run
```

أو من Visual Studio:
- اضغط F5

### 4. الوصول للتطبيق

افتح المتصفح على: `https://localhost:5001` أو `http://localhost:5000`

## 📁 هيكل المشروع

```
Labloub/
├── Controllers/          # Controllers
│   ├── AccountController.cs
│   ├── GameController.cs
│   ├── AIController.cs
│   ├── LearnController.cs
│   └── LeaderboardController.cs
├── Models/              # Data Models
│   ├── User.cs
│   ├── GameSession.cs
│   ├── Badge.cs
│   └── Challenge.cs
├── Views/               # Razor Views (كلها بالعربية)
│   ├── Home/
│   ├── Account/
│   ├── Game/
│   ├── Learn/
│   └── Leaderboard/
├── Data/                # DbContext
│   └── ApplicationDbContext.cs
└── wwwroot/             # Static Files
    ├── css/
    └── js/
```

## 🎮 كيفية الاستخدام

1. **إنشاء حساب**: اضغط على "إنشاء حساب جديد" واختر اسم مستخدم وأفاتار
2. **اللعب**: اذهب إلى "اللعب" واسحب النفايات إلى السلال الصحيحة
3. **زبل بوت**: ارفع صورة أو اختر عنصر لمعرفة أين يذهب
4. **التعلم**: استكشف قسم التعلم لمعرفة المزيد عن الرسكلة
5. **المتصدرون**: شاهد أفضل اللاعبين

## 🔧 إعدادات قاعدة البيانات

قاعدة البيانات موجودة في `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=LabloubDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True"
  }
}
```

## 📝 ملاحظات للمطورين

- المشروع مبني للمبتدئين - الكود بسيط وسهل الفهم
- كل الواجهات بالعربية (RTL)
- التصميم مناسب للأطفال (ألوان زاهية، رموز تعبيرية)
- AI Recognition مبسط (rule-based) - يمكن تطويره لاحقاً باستخدام ML.NET

## 🌍 الرسكلة في تونس

- **أزرق**: بلاستيك
- **برتقالي**: ورق
- **بنفسجي**: زجاج
- **أخضر**: مواد عضوية

## 📄 الترخيص

مشروع جامعي - للاستخدام التعليمي فقط

---

صُنع بـ ❤️ للأطفال التونسيين 🌱

## 🔑 Local password (required before the first run)

The database password is not stored in this repository. Choose a strong one, then:

1. Create a `.env` file next to `docker-compose.yml`:
   `SA_PASSWORD=YOUR_PASSWORD`
2. Create `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=LabloubDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True"
  }
}
```
