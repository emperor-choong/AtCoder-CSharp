# A - Grapes
## AtCoder Beginner Contest 478
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
There are **N** people numbered from **1** to **N**.

There are **M** grapes. They will be distributed to the **N** people as follows.
- Give one grape each to persons **1**, **2**, ... , **N** in this order. If the grapes run out midway, the distribution ends at that point.
- If there are still grapes remaining after giving to person **N**, go back to person **1** and distribute in order again. Repeat this until the grapes run out.

Find how many grapes each person receives.

### Constraints
- 1 ≤ N ≤ 100
- 1 ≤ M ≤ 10000
- All input values are integers.

### Input
The input is given from Standard Input in the following format:

```csharp
N M
```

### Output
Output N lines. The **i**-th line should contain the number of grapes person **i** receives.

### Sample Input 1
```csharp
3 5
```

### Sample Output 1
```csharp
2
2
1
```
The five grapes are given one at a time to persons **1**, **2**, **3**, **1**, **2** in this order.

### Sample Input 2
```csharp
4 1
```

### Sample Output 2
```csharp
1
0
0
0
```
There may be people who receive no grape.

### Sample Input 3
```csharp
12 3456
```

### Sample Output 3
```csharp
288
288
288
288
288
288
288
288
288
288
288
288
```
Everyone may receive the same number of grapes.