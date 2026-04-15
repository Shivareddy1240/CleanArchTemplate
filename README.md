\# 🚀 Clean Architecture .NET 8 API (CQRS + Redis)



A \*\*production-ready Web API template\*\* built using Clean Architecture principles.



> 💡 Designed to be practical — not over-engineered, not a toy project.



\---



\# 🧠 Architecture



```

API → Application → Domain → Infrastructure

```



\---



\# 📁 Project Structure



```

CleanArchTemplate/

│

├── src/

│   ├── CleanArch.API/

│   ├── CleanArch.Application/

│   ├── CleanArch.Domain/

│   ├── CleanArch.Infrastructure/

│

├── docker-compose.yml

├── README.md

```



\---



\# ⚙️ Tech Stack



\* .NET 8 Web API

\* Clean Architecture

\* CQRS (MediatR)

\* Redis (Distributed Caching)

\* FluentValidation

\* JWT Authentication

\* Serilog Logging

\* Swagger



\---



\# 🚀 Getting Started



\## 1️⃣ Clone



```

git clone https://github.com/your-username/clean-architecture-dotnet-api.git

cd clean-architecture-dotnet-api

```



\---



\## 2️⃣ Run the API



```

dotnet run --project src/CleanArch.API

```



\---



\## 3️⃣ Open Swagger



```

https://localhost:xxxx/swagger

```



\---



\# ⚠️ Database Setup (IMPORTANT)



This project supports \*\*two modes\*\*:



\## ✅ Option 1: In-Memory DB (Default)



✔ No setup required

✔ Works instantly

✔ Data resets on restart



\---



\## 🐳 Option 2: SQL Server via Docker



Run:



```

docker-compose up -d

```



Then update connection string in `appsettings.json`:



```json

"ConnectionStrings": {

&#x20; "Default": "Server=localhost,1433;Database=CleanArchDb;User Id=sa;Password=Your\_password123;TrustServerCertificate=True;"

}

```



\---



\# 🔐 Authentication



Uses \*\*JWT Bearer Token\*\*



Swagger supports authentication:



\* Click \*\*Authorize\*\*

\* Enter: `Bearer your\_token`



\---



\# 📌 API Endpoints



\### Create Product



```

POST /api/products

```



\### Get Product



```

GET /api/products/{id}

```



\### Update Product



```

PUT /api/products

```



\### Delete Product



```

DELETE /api/products/{id}

```



\---



\# ⚡ Caching Strategy



✔ Redis caching via \*\*MediatR Pipeline\*\*

✔ No cache logic inside handlers

✔ Clean and reusable



\---



\# ✅ Validation



✔ FluentValidation

✔ Centralized using pipeline behavior



\---



\# ❌ Exception Handling



✔ Global middleware

✔ Clean error responses



\---



\# 📊 Logging



✔ Serilog (Console + File)



\---



\# 🐳 Docker Support



```

docker-compose up -d

```



Services:



\* Redis

\* SQL Server



\---



\# ⚖️ Design Philosophy



\### ✅ Included



\* Clean Architecture

\* CQRS

\* Redis caching

\* JWT Auth

\* Validation pipeline



\### ❌ Not Included



\* Kafka / RabbitMQ

\* Outbox pattern

\* Multi-tenancy



> 👉 Add advanced patterns only when needed.



\---



\# 🎯 Why This Repo?



Most projects are:

❌ Too simple

❌ Too complex



👉 This one is:

\*\*Practical, clean, and production-ready\*\*



\---



\# 🤝 Contributing



Feel free to fork and improve.



\---



\# 📜 License



MIT



\---



\# 👨‍💻 Author

Shiva Reddy



Built for developers who want:



\* Clean code

\* Real architecture

\* No unnecessary complexity



