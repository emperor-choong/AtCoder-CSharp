# B - Faucets and Drains
## AtCoder Beginner Contest 485
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
A water tank has **N** faucets 1, 2, ..., N and **M** drains 1, 2, ..., M. Exactly one of the **N** faucets and **M** drains is clogged.

You are given **N** strings $S_1$, $S_2$, ..., $S_N$, each of length **M** and consisting of `o` and `x`. The **j**-th character of $S_i$ is `o` if water comes out of drain **j** when water is poured from faucet **i** (that is, neither faucet **i** nor drain **j** is clogged), and `x` otherwise.

Identify which of the **N** faucets and **M** drains is clogged. It is guaranteed that the answer can be uniquely determined from the input.

### Constraints
- 2 ≤ N ≤ 100
- 2 ≤ M ≤ 100
- **N** and **M** are integers.
- $S_i$ is a string of length **M** consisting of `o` and `x`.
- The answer can be uniquely determined.

### Input
The input is given from Standard Input in the following format:

N M  
$S_1$  
$S_2$  
.  
.  
.  
$S_N$

### Output
Print the answer in one line. If faucet **i** is clogged, print `Faucet` and **i** separated by a space. If drain **j** is clogged, print `Drain` and **j** separated by a space.

### Sample Input 1
```csharp
3 4
oooo
xxxx
oooo
```

### Sample Output 1
```csharp
Faucet 2
```
Faucet 2 is clogged.

### Sample Input 2
```csharp
4 3
oxo
oxo
oxo
oxo
```

### Sample Output 2
```csharp
Drain 2
```

### Sample Input 3
```csharp
2 2
xo
xo
```

### Sample Output 3
```csharp
Drain 1
```
