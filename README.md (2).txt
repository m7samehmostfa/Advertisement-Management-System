# 🏦 Advertisement Management System

![C#](https://img.shields.io/badge/C%23-.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![OOP](https://img.shields.io/badge/OOP-Abstract%20Classes%20%26%20Polymorphism-239120?style=for-the-badge)
![Interface](https://img.shields.io/badge/Interface-Console-555555?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Course%20Project-orange?style=for-the-badge)

A console app I built for a C# OOP course, to practise abstraction, inheritance and polymorphism.

## 📝 What it does
- Create an advertisement as either an online or a print category
- View all advertisements, or one by its ID
- Analyze the performance of an advertisement
- Adjust the campaign strategy for an advertisement
- Everything runs from a menu in the terminal

## ⚙️ How it works
- `Advertisement_category` is an abstract base class holding the ID, name and description, with two abstract methods: `analyze()` and `adjustStrategy()`
- `Online_Advertisement` and `Print_Advertisement` inherit from it and each override both methods with their own behaviour
- `Advertisement_Manager` keeps a `List<Advertisement_category>` and uses a string indexer to find an advertisement by ID
- `Main` creates the manager and starts the menu loop

## 🛠 Languages & Tools
<img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/csharp/csharp-original.svg" alt="csharp" width="45" height="45"/>

## 💻 How to Run
Open the project folder in Visual Studio and press F5, or from the terminal inside the project folder:
```bash
dotnet run
```

## ⚠️ Note
Advertisements are kept in memory only, so everything resets when the program closes.
