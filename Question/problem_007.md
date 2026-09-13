# A - Nine or Nein 
## AtCoder Beginner Contest 471
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
You are given positive integers **A** and **B**.

If at least one of the following values is equal to **9**, output `Nine`; otherwise, output `Nein`.
- A + B
- A - B
- A × B
- A ÷ B

### Constraints
- 1 ≤ A ≤ 100
- 1 ≤ B ≤ 100
- All input values are integers.

### Input
The input is given from Standard Input in the following format:

```csharp
A B
```

### Output
Output the answer.

### Sample Input 1
```csharp
16 7
```

### Sample Output 1
```csharp
Nine
```
Since 16 - 7 = 9, output `Nine`.

### Sample Input 2
```csharp
66 7
```

### Sample Output 2
```csharp
Nein
```
None of the following values is equal to **9**, so output `Nein`.
- 66 + 7 = 73
- 66 - 7 = 59
- 66 × 7 = 462
- 66 ÷ 7 = $\frac{66}{7}$

### Sample Input 3
```csharp
9 1
```

### Sample Output 3
```csharp
Nine
```

### Sample Input 4
```csharp
9 9
```

### Sample Output 4
```csharp
Nein
```