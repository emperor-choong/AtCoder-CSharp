# A - Obesity 
## AtCoder Beginner Contest 467
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
The value calculated by the following formula is called **BMI[kg/$m^{2}$]**. (÷ denotes division.)
- **Weight[kg] ÷ Height[m] ÷ Height[m]**

In Japan, a person whose **BMI** is **25kg/$m^{2}$** or more is considered obese.  
Determine whether a person with height **H[cm]** and weight **W[kg]** is considered obese in Japan.

### Constraints
- 1 ≤ H ≤ 300
- 1 ≤ W ≤ 300
- All input values are integers.

### Input
The input is given from Standard Input in the following format:

```csharp
H W
```

### Output
Output `Yes` on one line if a person with height **H[cm]** and weight **W[kg]** is considered obese in Japan, and `No` otherwise.

### Sample Input 1
```csharp
180 60
```

### Sample Output 1
```csharp
No
```
Since the height is **180cm = 1.8m, the BMI is 60kg ÷ 1.8m ÷ 1.8m = 18.5... kg/$m^{2}$**, so this person is not considered obese.

### Sample Input 2
```csharp
182 188
```

### Sample Output 2
```csharp
Yes
```

### Sample Input 3
```csharp
180 81
```

### Sample Output 3
```csharp
Yes
```