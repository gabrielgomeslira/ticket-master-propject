import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        System.out.println("qual so que você usa ?");
        String response = scanner.next();

        if (response.equals("q") || response.equals("Q")) {
            System.out.println("Você saiu.");
        }
        else {
            System.out.println("Não saiu!");
        }
    }
}