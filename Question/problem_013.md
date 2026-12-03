# A - Traffic Light
## UNICORN Programming Contest 2026 (AtCoder Beginner Contest 477)
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
The color of a certain traffic light changes periodically in the order **B** (blue), **Y** (yellow), **R** (red), **B** (blue), **Y** (yellow), **R** (red), ...

You are given a character `c` representing the current color of the traffic light. Output the next color of the traffic light.

### Constraints
- `c` is one of **B**, **Y**, and **R**.

### Input
The input is given from Standard Input in the following format:

```csharp
c
```

### Output
Output the character representing the next color of the traffic light.

### Sample Input 1
```csharp
B
```

### Sample Output 1
```csharp
Y
```
The color after **B** (blue) is **Y** (yellow). Thus, output **Y**.

### Sample Input 2
```csharp
R
```

### Sample Output 2
```csharp
B
```
The color after red is blue.

### Sample Input 3
```csharp
Y
```

### Sample Output 3
```csharp
R
```