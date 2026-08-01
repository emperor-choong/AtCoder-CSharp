# A - Maximal Value
## AtCoder Beginner Contest 468
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
You are given an integer sequence of length **N**: **A** = ($A_1$, $A_2$, ..., $A_N$).  
Find the number of integers **i** between **1** and **N-2** (inclusive) satisfying $A_i$ < $A_{i+1}$ > $A_{i+2}$.  

### Constraints
- 3 ≤ N ≤ 100
- 1 ≤ $A_i$ ≤ 100
- All input values are integers.

### Input
The input is given from Standard Input in the following format:

N  
$A_1$ $A_2$ ... $A_N$

### Output
Output the answer.

### Sample Input 1
```csharp
6
3 1 4 1 5 2
```

### Sample Output 1
```csharp
2
```
Two values **i = 2, 4** satisfy the condition. Thus, output **2**.

### Sample Input 2
```csharp
5
1 1 1 2 1
```

### Sample Output 2
```csharp
1
```

### Sample Input 3
```csharp
10
7 3 9 8 10 3 1 5 5 4
```

### Sample Output 3
```csharp
2
```