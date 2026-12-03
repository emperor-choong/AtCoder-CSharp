# B - Player Substitution
## AtCoder Beginner Contest 486
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
A sports match is being played.

At the start of the match, **N** players are on the field, and their uniform numbers are $A_1$, ..., $A_N$.

Between the start and the end of the match, **M** substitutions were made. In the **i**-th substitution, the player with uniform number $X_i$ on the field was replaced by the player with uniform number $Y_i$ on the bench.

Find the uniform numbers of the players on the field at the end of the match.

### Constraints
- 1 ≤ N ≤ 100
- 1 ≤ $A_i$ ≤ 100
- The $A_i$ are pairwise distinct.
- 1 ≤ M ≤ 100
- 1 ≤ $X_i$, $Y_i$ ≤ 100
- At the time of the i-th substitution, the player with uniform number $X_i$ is on the field, and the player with uniform number $Y_i$ is not on the field.
- All input values are integers.

### Input
The input is given from Standard Input in the following format:

N M  
$A_1$ ... $A_N$  
$X_1$ $Y_1$  
.  
.  
.  
$X_M$ $Y_M$

### Output
Print the uniform numbers of the players on the field at the end of the match in ascending order, separated by spaces.

### Sample Input 1
```csharp
3 3
3 1 4
3 2
2 5
1 8
```

### Sample Output 1
```csharp
4 5 8
```
- At the start of the match, the uniform numbers of the players on the field are **1**, **3**, **4**.
- After the **1**-st substitution, the uniform numbers of the players on the field are **1**, **2**, **4**.
- After the **2**-nd substitution, the uniform numbers of the players on the field are **1**, **4**, **5**.
- After the **3**-rd substitution, the uniform numbers of the players on the field are **4**, **5**, **8**.

### Sample Input 2
```csharp
1 4
1
1 2
2 1
1 2
2 1
```

### Sample Output 2
```csharp
1
```
A player with the same uniform number may enter the field again.



