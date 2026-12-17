Humus myHumus = new PrivateHumus();

myHumus = new Granules(myHumus);

Console.WriteLine(myHumus.GetDescriotion());

Console.WriteLine(myHumus.CalculateCost());

public abstract class Humus
{
   public string Description { get; set; }
   public abstract string GetDescriotion();
   public abstract double CalculateCost();
}

public class PrivateHumus : Humus
{
  public PrivateHumus()
  {
     Description = "Private Humus";
  }
  public override string GetDescriotion()
  {
      return Description;
  }

  public override double CalculateCost()
  {
     return 18.00;
 }
}

public class DualHumus : Humus
{
   public DualHumus()
   {
     Description = "Dual Humus";
   }
   public override string GetDescriotion()
   {
    return Description;
   }
   public override double CalculateCost()
   {
      return 30.00;
   }
}

public class FamilyHumus : Humus
{
   public FamilyHumus()
   {
      Description = "Family Humus";
   }
   public override string GetDescriotion()
   {
       return Description;
   }

   public override double CalculateCost()
   {
       return 45.00;
   }
}

public abstract class HumusDecorator : Humus
{
     protected  Humus Humus;

     protected HumusDecorator(Humus humus)
     {
         Humus = humus;
     }

     public override string GetDescriotion()
     {
         return Humus.GetDescriotion();
     }

     public override double CalculateCost()
     {
         return Humus.CalculateCost();
     }
}

public class Granules : HumusDecorator
{
    public Granules(Humus humus) : base(humus)
    {
        Description = "Granules";
    }

    public override string GetDescriotion()
    {
       return string.Format("{0}, {1}", Humus.GetDescriotion(), Description);
    }

    public override double CalculateCost()
    {
        return Humus.CalculateCost() + 3.00;
    }
}

public class Tehina : HumusDecorator
{

    public Tehina(Humus humus)
        : base(humus)
    {
        Description = "Tehina";
    }

    public override string GetDescriotion()
    {
        return string.Format("{0}, {1}", Humus.GetDescriotion(), Description);
    }

    public override double CalculateCost()
    {
        return Humus.CalculateCost() + 2.00;
    }
}

public class Msabbaha : HumusDecorator
{
    public Msabbaha(Humus humus)
        : base(humus)
    {
        Description = "Msabbaha";
    }

    public override string GetDescriotion()
    {
        return string.Format("{0}, {1}", Humus.GetDescriotion(), Description);
    }

    public override double CalculateCost()
    {
        return Humus.CalculateCost() + 4.00;
    }

}
