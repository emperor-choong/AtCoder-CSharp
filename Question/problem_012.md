# B - Change
## AtCoder Beginner Contest 475
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
In the Kingdom of AtCoder, three kinds of coins - **1**-yen coins, **10**-yen coins, and **100**-yen coins - and **1000**-yen bills are in circulation.

Takahashi made **N** purchases, starting from a state where he had $10^{100}$ **1000**-yen bills and **0** coins.

In the **i**-th purchase, he bought an item worth $A_i$ yen.  
For the payment, he paid using only the minimum number of **1000**-yen bills such that the total amount paid was at least $A_i$ yen, and received the change so that the total number of coins received as change was minimized.

Find the number of each type of coin that Takahashi has at the point when all **N** purchases are finished.

### Constraints
- 1 ≤ N ≤ 1000
- 1 ≤ $A_i$ ≤ $10^{5}$
- All input values are integers.

### Input
The input is given from Standard Input in the following format:

N  
$A_1$ ... $A_N$

### Output
Output the number of **1**-yen coins, **10**-yen coins, and **100**-yen coins that Takahashi has at the point when the **N** purchases are finished, in this order, separated by spaces.

### Sample Input 1
```csharp
3
1296 110 1
```

### Sample Output 1
```csharp
13 18 24
```
In the first purchase, for the payment of **1296** yen, Takahashi pays with two **1000**-yen bills, and receives seven **100**-yen coins and four **1**-yen coins as change.

In the second purchase, for the payment of **110** yen, he pays with one **1000**-yen bill, and receives eight **100**-yen coins and nine **10**-yen coins as change.

In the third purchase, for the payment of **1** yen, he pays with one **1000**-yen bill, and receives nine **100**-yen coins, nine **10**-yen coins, and nine **1**-yen coins as change.

At the point when the three purchases are finished, he has **13** **1**-yen coins, **18** **10**-yen coins, and **24** **100**-yen coins.

### Sample Input 2
```csharp
12
3141 592 65358 9 79 323 84 6264 3 38327 950 28
```

### Sample Output 2
```csharp
52 59 82
```