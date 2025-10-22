namespace MathLab {

    public static class MathLib {

        public static int Fact(int x) {
            int fact = 1;
            for(int i = x; i > 1; i--) {
                fact *= i;
            }
            return fact;
        }

        public static int Pow(int x, int y) {
            int pow = x;
            for(int i = 1; i < y; i++)
                pow *= x;
            return pow;
        }

        public static int Mod(int x, int y) {
            return x - (x / y) * y;
        }

        public static bool DivEven(int x, int y) {
            return Mod(x, y) == 0;
        }
    }
}
