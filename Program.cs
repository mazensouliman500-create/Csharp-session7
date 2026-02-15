using System;
#region problem01
//class Car
//{
//    public int Id { get; set; }
//    public string brand { get; set; }
//    public double price { get; set; }

//    public Car()
//    {
//        Id = 0;
//        brand = "unknown";
//        price = 0;
//    }
//    public Car(int id)
//    {
//        Id= id;
//    }
//    public Car(int id , string b)
//    {
//        Id = id;
//        brand = b;
//    }
//    public Car(int id , string b , double p)
//    {
//        Id =id;
//        brand = b;
//        price = p;
//    }

//    static void Main()
//    { 
//        Car c1 = new Car(); //defualt
//        Car c2 = new Car(1); //one parameter
//        Car c3 = new Car(2, "BMW"); //two parameters  
//        Car c4 = new Car(3, "marcedes", 1000000); //all parameters 

//        Console.WriteLine($"{c1.Id} , {c1.brand} , {c1.price}");
//        Console.WriteLine($"{c2.Id} , {c2.brand} , {c2.price}");
//        Console.WriteLine($"{c3.Id} , {c3.brand} , {c3.price}");
//        Console.WriteLine($"{c4.Id} , {c4.brand} , {c4.price}");
//    }
//}
////Question01
//// علشان اول ما بتعمل واحد C# بتفترض انك مسؤول ف بتشيله 
#endregion
#region problem02
//class calculator
//    {
//        public int sum(int x, int y)
//        {
//            return x + y;
//        }
//        public int sum(int x, int y, int z)
//        {
//            return x + y + z;
//        }
//        public double sum(double x, double y)
//        {
//        return x + y;
//        }
//        static void Main()
//        {
//        calculator C = new calculator();

//        Console.WriteLine(C.sum(2, 3));
//        Console.WriteLine(C.sum(4, 5, 6));
//        Console.WriteLine(C.sum(5.7, 6.6));
//     }
//}
////Question02
//// علشان بيبقى نفس الاسم باختلاف بارميتارات بس ف ده بيخلي الكود سهل واوضح 
#endregion
#region problem03
//namespace TASK7
//{
//    class parent
//    {
//        public int X { get; set; }
//        public int Y { get; set; }

//        public parent(int x, int y)
//        {
//            X = x;
//            Y = y;
//        }
//    }
//    class child : parent
//    {
//        public int Z { get; set; }

//        public child(int x, int y, int z) : base(x, y)
//        {
//            Z = z;
//        }
//    }
//    class program
//    {
//        static void Main()
//        { 
//            child C = new child(2, 3, 4);
//            Console.WriteLine(C.X);
//            Console.WriteLine(C.Y);
//            Console.WriteLine(C.Z);

//        }
//    }
//}
//Question03
// يضمن تهيئه الاب ويمنع تكرار الكود 
#endregion
#region problem04
//class parent
//{ 
//    public int X { get; set; }
//    public int Y { get; set; }
//    public parent(int x, int y)
//    { 
//        X = x; 
//        Y = y;
//    }
//    public virtual int product()
//    { 
//        return X * Y;
//    }
//}
//class child : parent
//{
//    public child(int x, int y) : base(x, y){}
//    public override int product()
//    {
//        return base.product() + 10;
//    }
//}
//class program
//{
//    static void Main()
//    {
//        parent p = new parent(2, 3);
//        parent c = new child(2, 3);
//        Console.WriteLine(p.product());
//        Console.WriteLine(c.product());
//    }
//}
////Question04
//// new >> بيحفي الداتا
//// override >> بيغير سلوكها 
#endregion
#region problem05
//class parent
//{ 
//    public int X { get; set; }
//    public int Y { get; set; }
//    public parent(int x, int y)
//    { 
//        X = x; 
//        Y = y;
//    }
//    public override string ToString()
//    {
//        return $"{X}, {Y}";
//    }
//}
//class child : parent
//{
//    public int Z { get; set; }
//    public child(int x, int y, int z) : base(x,y)
//    {
//        Z = z;
//    }
//    public override string ToString()
//    {
//        return $"{X}, {Y}, {Z}";
//    }
//}
//class program
//{
//    static void Main()
//    { 
//        parent p = new parent(2,3);
//        parent c = new child (3,4,5);
//        Console.WriteLine(p) ; 
//        Console.WriteLine(c) ;
//    }
//}
////Question05
//// بيخلي الطباعه مفهومه و مهم في polymorphism 
#endregion
#region problem06
//interface Ishape
//{
//    double area { get; }
//    void draw();
//}
//class rectangle : Ishape
//{
//    public double width { get; set; }
//    public double height { get; set; }

//    public double area
//    {
//        get { return width * height; }
//    }
//    public void draw()
//    {
//        Console.WriteLine("drawing rectangle");
//    }
//}
//class program
//{
//    static void Main()
//    {
//        rectangle r = new rectangle();
//        r.width = 5;
//        r.height = 10;
//        r.draw();
//        Console.WriteLine("Area : " + r.area);

//    }
//} 
//Question06
// علشان ال interface عباره عن عقد و ال class هو الي بينفذ
#endregion
#region problem07
//interface Ishape
//{
//    void printdetails();
//}
//class circle : Ishape
//{ 
//    public void printdetails()
//    {
//        Console.WriteLine("printing");
//    }
//}
//class program
//{
//    static void Main()
//    { 
//        circle c = new circle();
//        c.printdetails();
//    }
//}
////Question07
//// ينفع تضيف ميثود جديده من غير ما تفتح بطن الكود و بتقلل التكرار 
#endregion
#region problem08
//interface Imovable
//{
//    void move();
//}
//class car : Imovable
//{
//    public void move()
//    {
//        Console.WriteLine("Car is moving");
//    }
//}
//class program
//{
//    static void Main()
//    { 
//        Imovable i = new car(); //interface reference (ركز) 
//        i.move();
//    }
//}
////Question08
//// التعدديه : يعني دلوقتي يقدر يمسك كذا حاجه car , robot اي حاجه بقى  
#endregion
#region problem09
//interface IReadable
//{
//    void read();
//}
//interface IWritable
//{
//    void write();
//}
//class File : IReadable , IWritable
//{
//    public void read()
//    {
//        Console.WriteLine("reading");
//    }
//    public void write()
//    { 
//        Console.WriteLine("writing");
//    }
//}
//class program
//{
//    static void Main()
//    {
//        File f = new File();
//        f.read();
//        f.write();
//    }
//}
////Question09
//// في نفس الكلاسinterface تقدر تورث اكتر من 
#endregion
#region problem10
//abstract class Shape
//{
//    public virtual void draw()
//    {
//        Console.WriteLine("Drawing shape");
//    }
//public abstract double calculatearea();
//}
//class Rectangle : Shape
//{
//   public double width { get; set; }
//   public double height { get; set; }

//    public override void draw()
//    {
//        Console.WriteLine("drawing rectangle");
//    }
//    public override double calculatearea()
//    { 
//        return width * height;
//    }
//}
//class program
//{
//    static void Main()
//    { 
//        Rectangle r = new Rectangle();
//        r.height = 10;
//        r.width = 10;
//        r.draw();
//        Console.WriteLine("area :" + r.calculatearea());
//    }
//}
////Question10
////virtual : ليها تنفيذ جاهز في الاب
////abstract : مفيهاش تنفيذ في الاب و لازم تعمل override والا هيبقى error 
#endregion

