# Hogwarts Oracle (ASP.NET Core MVC + Supabase)

## 1) Project structure

- `HogwartsAdminWeb/` main ASP.NET Core MVC app
- `Controllers/` MVC controllers (Account, House, Chatbot)
- `Models/` entities + enums
- `Data/` EF Core DbContext
- `Services/` sorting hat, house chat, RAG integration service
- `Views/` Razor views with Harry Potter-inspired theme
- `wwwroot/css/site.css` custom theme styles

## 2) Supabase database design (simple)

Run this SQL in Supabase SQL editor:

```sql
-- ASP.NET Identity tables are created by EF migration.
-- Domain tables for this app:
create table if not exists "HouseMessages" (
  "Id" serial primary key,
  "UserId" text not null,
  "House" varchar(20) not null,
  "Message" text not null,
  "SentAtUtc" timestamp with time zone not null default now()
);

create table if not exists "ChatbotMessages" (
  "Id" serial primary key,
  "UserId" text null,
  "Prompt" text not null,
  "Response" text not null,
  "AskedAtUtc" timestamp with time zone not null default now()
);
```

> Recommended: use EF Core migrations to generate all Identity + domain tables together.

## 3) Setup locally

1. Install .NET 8 SDK.
2. Update `HogwartsAdminWeb/appsettings.json` connection string using your Supabase Postgres credentials.
3. Run migrations:
   - `dotnet tool install --global dotnet-ef`
   - `dotnet ef migrations add InitialCreate --project HogwartsAdminWeb`
   - `dotnet ef database update --project HogwartsAdminWeb`
4. Run app:
   - `dotnet run --project HogwartsAdminWeb`

## 4) RAG integration

Replace `Services/RagChatService.cs` placeholder with your existing RAG pipeline call. Keep the `IRagChatService` contract.

## 5) GitHub setup

```bash
git init
git add .
git commit -m "Initial Hogwarts Oracle MVC app"
git branch -M main
git remote add origin <your-repo-url>
git push -u origin main
```

## 6) Features delivered

- User registration/login with ASP.NET Identity
- House selection OR sorting-hat randomizer
- House-only common room chat
- Public RAG chatbot (works logged-in or anonymous)
- Harry Potter themed UI
