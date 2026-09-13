# B - Old Maid 
## AtCoder Beginner Contest 473
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
Takahashi currently has **N** cards. The **i-th** (1 ≤ i ≤ N) card has the integer $A_i$ written on it. 

He repeats the following operation as many times as possible.
- Choose two different cards with the same integer written on them, and eat those two cards. The eaten cards are permanently removed and cannot be chosen in subsequent operations.

Find the sum of the integers written on the cards that remain when the operation can no longer be performed.

### Constraints
- 1 ≤ N ≤ 100
- 1 ≤ $A_i$ ≤ 100 (1 ≤ i ≤ N)
- All input values are integers.

### Input
The input is given from Standard Input in the following format:

N  
$A_1$ $A_2$ ... $A_N$

### Output
Output the sum of the integers written on the remaining cards.

### Sample Input 1
```csharp
8
2 7 1 8 2 8 1 8
```

### Sample Output 1
```csharp
15
```
For example, Takahashi operates as follows.
1. The fourth card and sixth card both have **8** written on them, so he chooses them and eats them.
2. The first card and fifth card both have **2** written on them, so he chooses them and eats them.
3. The third card and seventh card both have **1** written on them, so he chooses them and eats them.

Thus, the sum of the integers written on the remaining cards is **7 + 8 = 15**.  
Note that there are three cards with **8** written on them, so once two of them are eaten, the remaining one cannot be eaten.

### Sample Input 2
```csharp
5
1 2 3 4 5
```

### Sample Output 2
```csharp
15
```
It is possible that Takahashi cannot perform the operation even once.

### Sample Input 3
```csharp
15
58 97 74 16 97 74 97 16 51 52 58 52 74 32 43
```

### Sample Output 3
```csharp
297
```