# A - Nigiri
## AtCoder Beginner Contest 482
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
You are given a string **S** consisting of `o` and `.`. If the number of `o`s in **S** is odd, print `odd`; if it is even, print `even`.

### Constraints
- **S** is a string of length between **1** and **10**, inclusive, consisting of `o` and `.`.  

### Input
The input is given from Standard Input in the following format:

```csharp
S
```

### Output
Print the answer.

### Sample Input 1
```csharp
oo.o.o
```

### Sample Output 1
```csharp
even
```
**S** contains **4** `o`s. Since **4** is even, print `even`.

### Sample Input 2
```csharp
..o.....
```

### Sample Output 2
```csharp
odd
```
**S** contains **1** `o`. Since **1** is odd, print `odd`.

### Sample Input 3
```csharp
.
```

### Sample Output 3
```csharp
even
```
**S** contains **0** `o`s. Since **0** is even, print `even`.
