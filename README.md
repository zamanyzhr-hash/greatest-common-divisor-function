Recursive GCD Calculator – C# Console App

📌 Overview

This is a simple C# console application that calculates the Greatest Common Divisor (GCD) of two integers using a recursive function.
The program implements the well-known Euclidean Algorithm.


---

🧮 How It Works

The user enters two integers.

The program calls the recursive method:

GCD(a, b) = GCD(b, a % b)

When b becomes 0, the recursion stops and a is returned as the result.

The final GCD value is displayed to the user.



---

🧩 Features

Simple and clean recursive implementation

Fast GCD calculation

Easy-to-read code

Works for all positive integers



---

▶️ Example Input/Output

Enter first number: 48
Enter second number: 18
Greatest Common Divisor = 6


---

🛠 Technologies Used

C#

.NET Console Application



---

📄 Code Snippet

static int GCD(int a, int b)
{
    if (b == 0)
        return a;
    return GCD(b, a % b);
}
