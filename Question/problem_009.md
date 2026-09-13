# A - Second Half Sum 
## AtCoder Beginner Contest 473
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
You are given an integer sequence of length **N**: **A** = ($A_1$, $A_2$, ... , $A_N$). Here, **N** is even.  
Find the sum of the latter half of **A**, that is, the sum of $A_{(N/2)+1}$, $A_{(N/2)+2}$, ... , $A_N$.  

### Constraints
- All input values are integers.
- **N** is an even number satisfying 2 ≤ N ≤ 100.
- 1 ≤ $A_i$ ≤ 100


### Input
The input is given from Standard Input in the following format:

N  
$A_1$ $A_2$ ... $A_N$

### Output
Output the answer.

### Sample Input 1
```csharp
8
1 3 7 8 4 2 5 6
```

### Sample Output 1
```csharp
17
```
The length of the sequence **A** is **N = 8**, and you should find the sum of $A_5$, $A_6$, $A_7$, $A_8$.  
Since $A_5$ + $A_6$ + $A_7$ + $A_8$ = 4 + 2 + 5 + 6 = 17, output **17**.

### Sample Input 2
```csharp
2
1 100
```

### Sample Output 2
```csharp
100
```

### Sample Input 3
```csharp
10
31 41 59 26 53 58 97 93 23 84
```

### Sample Output 3
```csharp
355
```