# B - Isolated Seats 
## AtCoder Beginner Contest 469
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
You are given a string **S** of length **N** consisting of `o` and `x`.  
**N** chairs are arranged in a row from left to right. If the **i**-th character of **S** is `o`, a person is sitting in the **i**-th chair from the left; if it is `x`, no person is sitting there.  
Find the number of chairs that satisfy all of the following conditions.
- No person is sitting in it.
- There is no chair to its left, or no person is sitting in the chair to its left.
- There is no chair to its right, or no person is sitting in the chair to its right.

### Constraints
- 1 ≤ N ≤ 100
- **N** is an integer. 
- **S** is a string of length **N** consisting of `o` and `x`.

### Input
The input is given from Standard Input in the following format:

```csharp
N
S
```

### Output
Output the answer in one line.

### Sample Input 1
```csharp
8
xxoxxxox
```

### Sample Output 1
```csharp
2
```
Only the first and fifth chairs from the left satisfy the conditions.

### Sample Input 2
```csharp
5
ooooo
```

### Sample Output 2
```csharp
0
```

### Sample Input 3
```csharp
1
x
```

### Sample Output 3
```csharp
1
```