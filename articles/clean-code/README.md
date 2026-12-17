# CLEAN CODE  – כתיבת קוד שגם בני אדם יכולים לקרוא

[למאמר המקורי בבלוג](https://hernan-yehuda.net/clean-code/) · 2021-06-28

השוו שתי גרסאות של חישוב סכום המחירים. בשתיהן התוצאה צריכה להיות 147.19.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01

```csharp
private void CreateScript()
{
   string script = @"<script type="text/javascript"> 
                          var _name = "kuku"; 
                     </script>";
}
```

### 02

```csharp
private decimal DirtyCode()
{
   List<decimal> p = new List<decimal>() { 5.50m, 10.48m, 131.21m };
   decimal t = 0;
   foreach (var i in p)
   {
      t += i;
   }
   return t;
}
```

### 03

```csharp
private decimal CleanCode()
{
   List<decimal> prices = new List<decimal>() { 5.50m, 10.48m, 131.21m };
   decimal total = 0;
   foreach (var price in prices)
   {
      total += price;
   }
   return total;
}
```

### 04

```csharp
if (loggedIn)
```

### 05

```csharp
if (login)
```

### 06

```csharp
if (loggedIn==true)
```

### 07

```csharp
if (loggedIn)
```

### 08

```csharp
bool goingToLunch;
if (cashInWallet > 6.00)
   goingToLunch = true;
else
   goingToLunch = false;
```

### 09

```csharp
bool goingToLunch = cashInWallet > 6;
```

### 10

```csharp
int salary;
if (isSpeaker)
   salary = 1000;
else
   salary = 500;
```

### 11

```csharp
int salary = isSpeaker ? 1000 : 500;
```

### 12

```csharp
if (employeeType == "manager")
```

### 13

```csharp
if (employeeType == EmployeeType.Manager)
```

### 14

```csharp
if(age > 21)
```

### 15

```csharp
const int legalDrinkingAge = 21;
if(age > legalDrinkingAge)
```

### 16

```csharp
if (status == 2)
```

### 17

```csharp
if (status == Status.Active)
```

### 18

```csharp
if (Car.Year > 1980 &&
   (Car.Make == "Ford" || Car.Make == "Chevrolet") &&
    Car.Odometer < 10000 &&
   (Car.Vin.StartsWith("V2") || Car.Vin.StartsWith("IA3")))
```

### 19

```csharp
bool requestedCar = (Car.Year > 1980 &&
                    (Car.Make == "Ford" || Car.Make == "Chevrolet") &&
                     Car.Odometer < 10000 &&
                    (Car.Vin.StartsWith("V2") || Car.Vin.StartsWith("IA3")));
 
if (requestedCar)
```

### 20

```csharp
//Check for valid file extensions. Confirm admin or active
if ((fileExtension == "mp4" || fileExtension == "mpg" || fileExtension == "avi") &&
    (isAdmin || isActiveFile))
```

### 21

```csharp
if (ValidFileRequest(fileExtension, isActiveFile, isAdmin))
         
private bool ValidFileRequest(string fileExtension, bool isActiveFile, bool isAdmin)
{
   return (fileExtension == "mp4" || fileExtension == "mpg" || fileExtension == "avi")
   && (isAdmin || isActiveFile);
}
```

### 22

```csharp
private bool ValidFileRequest(string fileExtension, bool isActiveFile, bool isAdmin)
{
   var validFileExtensions = new List<string>() { "mp4", "mpg", "avi" };
   bool validFileType = validFileExtensions.Contains(fileExtension);
   bool userIsAllowedToViewFile = isActiveFile || isAdmin;
 
   return validFileType && userIsAllowedToViewFile;
}
```

### 23

```csharp
private void LoginUser(User user)
{
   switch (user.Status)
   {
      case Status.Active:
      //logic…
      break;
```

### 24

```csharp
      case Status.InActive:
      //logic…
      break;
      case Status.Locked:
      //logic…
      break;
   }
}
```

### 25

```csharp
private void LoginUser(User user)
{
   user.Login();
}
```

### 26

```csharp
abstract class User
{
    public string FirstName;
    public string LastName;
    public Status Status;
    public int AcountBalance;
 
    public abstract void Login();
}
 
class ActiveUser : User
{
    public override void Login()
    {
        //do
    }
}
 
class InactiveUser : User
{
    public override void Login()
    {
        //do
    }
}
 
 
class LockedUser : User
{
    public override void Login()
    {
        //do
    }
}
```

### 27

```csharp
List<User> matchingUsers = new List<User>();
foreach (var user in users)
{
   if (user.AcountBalance < minimumAcountBalance && user.Status == Status.Active)
   {
      matchingUsers.Add(user);
   }
}
```

### 28

```csharp
users.Where(user => user.AcountBalance < minimumAcountBalance &&  user.Status == Status.Active);
```

### 29

```csharp
if (age > 20)
   return 100;
if (age > 30)
    return 120;
if (age > 40)
    return 130;
if (age > 50)
    return 160;
```

### 30

```csharp
return Repository.GetInsuranceRate(age);
```

### 31

```csharp
private bool DirtyReturnEarly(string userName)
{
   bool isValid = false;
 
   const int minUsernameLength = 6;
   if (userName.Length >= minUsernameLength)
   {
      const int maxUsernameLength = 25;
      if (userName.Length >= maxUsernameLength)
      {
         bool isAlphaNumeric = userName.All(Char.IsLetterOrDigit);
         if (isAlphaNumeric)
         {
             if (!ContainsCurseWords(userName))
             {
                  isValid = IsUniqueUserName(userName);
             }
         }
      }
   }
   return isValid;
}
```

### 32

```csharp
private bool CleanReturnEarly(string userName)
{
   const int minUsernameLength = 6;
   if (userName.Length >= minUsernameLength) return false;
 
   const int maxUsernameLength = 25;
   if (userName.Length <= maxUsernameLength) return false;
 
   bool isAlphaNumeric = userName.All(Char.IsLetterOrDigit);
   if (isAlphaNumeric) return false;
 
   if (ContainsCurseWords(userName)) return false;
 
   return IsUniqueUserName(userName);
}
```

### 33

```csharp
private void FailFastDirty(string userName, string password)
{
   if (!string.IsNullOrWhiteSpace(userName))
   {
      if (!string.IsNullOrWhiteSpace(password))
      {
            //register user here.
      }
      else
      {
         throw new ArgumentException("Password is required.");
      }
   }
   else
   {
      throw new ArgumentException("Username is required.");
   }
}
```

### 34

```csharp
private void FailFastClean(string userName, string password)
{
   if (string.IsNullOrWhiteSpace(userName))
   throw new ArgumentException("Username is required.");
   if (string.IsNullOrWhiteSpace(password))
      throw new ArgumentException("Password is required.");
 
   //register user here.
}
```

### 35

```csharp
private void FailFast (User user)
{
   switch (user.Status)
   {
      case Status.Active:
         //logic for active users
         break;
      case Status.Inactive:
        //logic for inactive users
         break;
      case Status.Locked:
         //logic for locked users
         break;
      default:
         throw new ApplicationException("Unknown user status: " + user.Status);
   }
}
```

### 36

```csharp
private void MayflyParameters()
{
   bool a = false;
   int b = 0;
   string c = string.Empty;
   bool d = true;
 
   //code
   //…..
   //…..
   //…..
   //…..
   a = SomethingIsTrue();
   if (a)
   {
      if (c.Length > b)
      {
         //code
         //…..
         //…..
         //…..
         //…..
         d = c.Substring(0, 3) == b.ToString();
       }
   }
}
```

### 37

```csharp
private void SaveUser(string firstName, string lastName, string eyeColor, string email, string phone)
```

### 38

```csharp
private void SaveUser(User user)
```

### 39

```csharp
   int i = 1; //Set i = 1
   //if is swipe
   if(isSwipe)
```

### 40

```csharp
//Assure terminal is active
if(terminal.Status == 2)
```

### 41

```csharp
 if(terminal.Status==Status.Active)
```

### 42

```csharp
//Sorry, this crashes a lot so I’m just swallowing the exception.
```

### 43

```csharp
//Do Not change this Value!!!
```

### 44

```csharp
//****************************
```

### 45

```csharp
//*      Class Name: MyService.cs
```

### 46

```csharp
//*
```

### 47

```csharp
//****************************
```
