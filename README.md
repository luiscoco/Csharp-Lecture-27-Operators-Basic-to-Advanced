# Lecture 27 Practice Prompts: C# Operators

This workspace contains 15 small `.NET 10` console apps. Each project focuses on one operator topic and keeps the code beginner-friendly, with labeled output and short comments inside the source files.

## Requirements

- .NET SDK 10
- A terminal in this folder

## Project List

1. `01-ArithmeticOperatorsBasics`
2. `02-AssignmentAndCompoundOperators`
3. `03-ComparisonOperators`
4. `04-LogicalOperators`
5. `05-IncrementAndDecrement`
6. `06-PrefixVsPostfix`
7. `07-TernaryOperator`
8. `08-NullCoalescingOperators`
9. `09-BitwiseOperators`
10. `10-OperatorPrecedence`
11. `11-CombinedOperatorsGradeCalculator`
12. `12-MultiOperatorExpressionPractice`
13. `13-CommonMistakesExercise`
14. `14-RefactoringForClarity`
15. `15-FinalMiniProject`

## How To Run

Run any project from the root folder:

```powershell
dotnet run --project .\01-ArithmeticOperatorsBasics
```

Replace the folder name with any of the other project folders.

## Project Explanations

### 1. Arithmetic Operators Basics

Folder: `01-ArithmeticOperatorsBasics`

This project introduces the five most common arithmetic operators using two integers, `a` and `b`.

```csharp
int addition = a + b;
int subtraction = a - b;
int multiplication = a * b;
int division = a / b;
int modulus = a % b;
```

Explanation:
- `+` adds values together.
- `-` subtracts the right value from the left value.
- `*` multiplies values.
- `/` divides values.
- `%` returns the remainder after division.

### 2. Assignment And Compound Operators

Folder: `02-AssignmentAndCompoundOperators`

This project shows how assignment operators update the same variable step by step.

```csharp
value = 10;
value += 5;
value -= 3;
value *= 2;
```

Explanation:
- `=` assigns a value.
- `+=` adds and stores the result back in the same variable.
- `-=` subtracts and stores the result.
- `*=` multiplies and stores the result.

### 3. Comparison Operators

Folder: `03-ComparisonOperators`

This project compares an `age` value and prints `true` or `false`.

```csharp
Console.WriteLine($"age == 18: {age == 18}");
Console.WriteLine($"age != 21: {age != 21}");
Console.WriteLine($"age > 16: {age > 16}");
Console.WriteLine($"age <= 17: {age <= 17}");
```

Explanation:
- `==` checks whether two values are equal.
- `!=` checks whether values are different.
- `>`, `<`, `>=`, and `<=` compare sizes.
- These operators are commonly used in `if` statements and other decisions.

### 4. Logical Operators

Folder: `04-LogicalOperators`

This project combines two boolean values to show how logical operators work.

```csharp
bool canAccessPremiumWithAnd = hasEmailVerified && hasPaidSubscription;
bool canAccessSupportWithOr = hasEmailVerified || hasPaidSubscription;
bool isSubscriptionMissing = !hasPaidSubscription;
```

Explanation:
- `&&` returns `true` only when both conditions are true.
- `||` returns `true` when at least one condition is true.
- `!` reverses a boolean value.

### 5. Increment And Decrement

Folder: `05-IncrementAndDecrement`

This project shows how a number changes when you increase or decrease it by one.

```csharp
counter++;
counter--;
counter--;
```

Explanation:
- `++` adds `1` to the variable.
- `--` subtracts `1` from the variable.
- Printing after each change helps beginners see the new value clearly.

### 6. Prefix Vs Postfix

Folder: `06-PrefixVsPostfix`

This project explains the difference between `i++` and `++i`.

```csharp
int postfixResult = i++;

i = 5;
int prefixResult = ++i;
```

Explanation:
- `i++` uses the current value first, then increases it.
- `++i` increases the value first, then uses the new value.
- The program prints both the expression result and the final value of `i`.

### 7. Ternary Operator

Folder: `07-TernaryOperator`

This project uses the ternary operator as a short replacement for a simple `if-else`.

```csharp
string result = age >= 18 ? "Adult" : "Minor";
```

Explanation:
- The condition is checked first.
- If it is `true`, the first value is used.
- If it is `false`, the second value is used.

### 8. Null-Coalescing Operators

Folder: `08-NullCoalescingOperators`

This project demonstrates how to safely work with nullable values.

```csharp
string displayColor = favoriteColor ?? "Unknown";
favoriteColor ??= "Blue";
```

Explanation:
- `??` gives a default value when the left side is `null`.
- `??=` assigns a value only if the variable is currently `null`.
- This is useful when handling optional text, settings, or user input.

### 9. Bitwise Operators

Folder: `09-BitwiseOperators`

This project introduces bitwise operators using two integers.

```csharp
int andResult = left & right;
int orResult = left | right;
int xorResult = left ^ right;
```

Explanation:
- `&` keeps a bit as `1` only when both bits are `1`.
- `|` keeps a bit as `1` when either bit is `1`.
- `^` keeps a bit as `1` when the bits are different.
- Comments in the code include a short binary example with `12` and `10`.

### 10. Operator Precedence

Folder: `10-OperatorPrecedence`

This project compares an expression with and without parentheses.

```csharp
int withoutParentheses = 2 + 3 * 4;
int withParentheses = (2 + 3) * 4;
```

Explanation:
- Without parentheses, multiplication happens before addition.
- Parentheses force a different order.
- This helps explain why similar expressions can produce different results.

### 11. Combined Operators Grade Calculator

Folder: `11-CombinedOperatorsGradeCalculator`

This project uses nested ternary operators to turn a numeric score into a letter grade.

```csharp
string grade = score >= 90 ? "A"
    : score >= 80 ? "B"
    : score >= 70 ? "C"
    : "F";
```

Explanation:
- The conditions are checked from left to right.
- The first matching condition decides the result.
- This is a compact way to express multi-branch grading logic.

### 12. Multi-Operator Expression Practice

Folder: `12-MultiOperatorExpressionPractice`

This project combines arithmetic, comparison, and logical operators in one example.

```csharp
int total = itemPrice * quantity - discount;
bool qualifiesForSpecialOffer = total >= 40 && quantity > 1 && isMember;
```

Explanation:
- Arithmetic operators calculate a total.
- Comparison operators test whether the total and quantity meet requirements.
- Logical `&&` combines all conditions into one final answer.

### 13. Common Mistakes Exercise

Folder: `13-CommonMistakesExercise`

This project highlights beginner mistakes and keeps incorrect code commented out.

```csharp
// if (score = 75)
// bool validWorkingAge = age >= 18 || age <= 65;
bool validWorkingAge = age >= 18 && age <= 65;
```

Explanation:
- Mistake 1: using `=` instead of `==` in a comparison.
- Mistake 2: misunderstanding precedence without parentheses.
- Mistake 3: using `||` instead of `&&` for a range check.

### 14. Refactoring For Clarity

Folder: `14-RefactoringForClarity`

This project starts with a long condition and then rewrites it into named steps.

```csharp
bool reachedScoreGoal = testScore + bonusPoints >= 80;
bool hasStrongAttendance = attendanceRate >= 90;
bool projectRequirementMet = submittedProject && !hasOutstandingBalance;
bool refactoredResult = (reachedScoreGoal && hasStrongAttendance) || projectRequirementMet;
```

Explanation:
- The original long expression works, but it is harder to read.
- The refactored version gives names to each rule.
- Parentheses make the intended logic easier to see.

### 15. Final Real-World Mini Project

Folder: `15-FinalMiniProject`

This project simulates a small certification system using multiple operator types together.

```csharp
int totalScore = correctAnswers * pointsPerAnswer + bonusPoints;
bool passedExam = totalScore >= passingScore;
bool certificateGranted = passedExam && attendedReviewSession && paidCourseFee;
string resultMessage = certificateGranted ? "Certificate granted" : "Certificate not granted";
```

Explanation:
- Arithmetic operators calculate the total score.
- A comparison operator checks whether the score is high enough.
- Logical operators combine multiple requirements.
- The ternary operator produces the final message shown to the user.

## Suggested Learning Order

If you are new to operators, follow this order:

1. Arithmetic
2. Assignment
3. Comparison
4. Logical
5. Increment and decrement
6. Prefix vs postfix
7. Ternary
8. Null-coalescing
9. Bitwise
10. Precedence
11. Combined and real-world examples

## Notes

- Every project targets `net10.0`.
- Each example is intentionally small so the operator behavior is easy to focus on.
- The source files contain extra comments beyond the snippets shown in this README.
