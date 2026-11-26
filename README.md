# 🏛️ TMS Core — Domain Engine & Academic Invariant Modeling

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C# 13](https://img.shields.io/badge/C%23-13.0-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![OOP & Domain Modeling](https://img.shields.io/badge/Design-Domain%20Invariants-blue?style=for-the-badge)](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/architectural-principles)

**TMS Core** is the domain logic and academic modeling engine for the **Training Management System (TMS)**. It showcases modern **C# 13** and **.NET 10** design patterns, strict encapsulated domain validation invariants, polymorphic assessment evaluation, and immutable data structures.

---

## 🌟 Key Architectural & Language Features

- 💎 **Modern C# 13 Syntax & Encapsulation**
  - **Semi-auto properties (`field` keyword)**: Enforces business rules (e.g., student age constraints `16 <= age <= 100`, valid GPA bounds `0.0 <= GPA <= 4.0`, non-whitespace name checks) without verbose backing fields.
  - **Init-only setters & Required members**: Guarantees object consistency upon initialization.

- 📜 **Immutability with Records**
  - Uses `record EnrollmentRecord` for value-based equality, non-destructive mutation via `with` expressions, and auditable course enrollments.

- 🎓 **Polymorphic Assessment Grading Engine (`IGradable`)**
  - Flexible grading contracts implemented across multiple evaluation types:
    - **`Quiz`**: Percentage-based scoring with boundary protection against zero-question edge cases.
    - **`LabAssignment`**: Weighted grading algorithm factoring 70% functionality and 30% code quality metrics.
  - Pipeline processor (`PrintGradeReport`) demonstrating clean polymorphic iteration over collections of assessments.

- 🛡️ **Defensive Domain Invariants**
  - Built-in exception handling guarding against invalid state transitions and malformed business data.

---

## 🚀 Running the Console App

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Execution
```bash
git clone https://github.com/Nahom2231/tmscore.git
cd tmscore
dotnet run
```

---

## 👨‍💻 Author

**Nahom** — Full-Stack Software Developer  
- GitHub: [@Nahom2231](https://github.com/Nahom2231)  
- Email: [nahom0462@gmail.com](mailto:nahom0462@gmail.com)
