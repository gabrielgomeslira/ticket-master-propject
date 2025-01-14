import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        String name;
        int age;
        boolean isStudent;


        System.out.println("Enter your name: ");
        name = scanner.nextLine();

        System.out.println("Enter your age: ");
        age = scanner.nextInt();

        System.out.println("Are you a student? true/false: ");
        isStudent = scanner.nextBoolean();

        if (name.isEmpty()){
            System.out.println("You didnt enter your name");
        }
        else {
            System.out.println("Hello " + name + "!");
        }


        if(age >= 65) {
            System.out.println("You are senior!");
        }
        else if (age >= 18){
            System.out.println("You are adult!");
        }
        else if (age < 0){
            System.out.println("You havent been born yet!");
        }

        else if (age == 0){
            System.out.println("You are baby!");
        }
        else {
            System.out.println("You are a child");
        }
        //GROUP 3

        if(isStudent) {
            System.out.println("You are student!");
        }
        else {
            System.out.println("You are not student!");
        }
    }
}