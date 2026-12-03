# A - Same Side
## AtCoder Beginner Contest 485
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
There is a road that runs straight east and west, and positions on the road are represented by coordinates whose positive direction is east.

Takahashi's house is at coordinate **0**, the supermarket is at coordinate **A**, and the station is at coordinate **B**. Here, the coordinates of Takahashi's house, the supermarket, and the station are pairwise distinct.

Print `Yes` if the supermarket and the station are in the same direction from Takahashi's house, and `No` otherwise.

### Constraints
- -100 ≤ A, B ≤ 100
- A ≠ 0
- B ≠ 0
- A ≠ B
- All input values are integers.

### Input
The input is given from Standard Input in the following format:

```csharp
A B
```

### Output
Print `Yes` or `No` according to the instructions in the problem statement.

### Sample Input 1
```csharp
40 -20
```

### Sample Output 1
```csharp
No
```
The supermarket and the station are in opposite directions from Takahashi's house.

### Sample Input 2
```csharp
-3 -5
```

### Sample Output 2
```csharp
Yes
```

### Sample Input 3
```csharp
9 19
```

### Sample Output 3
```csharp
Yes
```
