# A - Phonetic Alphabet
## AtCoder Beginner Contest 486
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
You are given a string **S** of length **N** consisting of `A`, `B`, and `C`.

Define the string $T_i$ as `Alpha` if the **i**-th character of **S** is `A`, `Bravo` if it is `B`, and `Charlie` if it is `C`.

Print $T_1$, ..., $T_N$ in order.

### Constraints
- **N** is an integer between **1** and **100**, inclusive.
- **S** is a string of length **N** consisting of `A`, `B`, and `C`.

### Input
The input is given from Standard Input in the following format:

```csharp
N
S
```

### Output
Print $T_1$, ..., $T_N$ in this order, separated by spaces.

### Sample Input 1
```csharp
3
ABC
```

### Sample Output 1
```csharp
Alpha Bravo Charlie
```
The **1**-st, **2**-nd, and **3**-rd characters of **S** are `A`, `B`, and `C`, respectively, so $T_1$, $T_2$, $T_3$ are `Alpha`, `Bravo`, and `Charlie`, respectively.  
Print these in this order.

### Sample Input 2
```csharp
6
CCABAC
```

### Sample Output 2
```csharp
Charlie Charlie Alpha Bravo Alpha Charlie
```



