import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        String username;
        String password;

        Scanner scanner = new Scanner(System.in);

        while (true) {
            System.out.println("Qual seu usuário?");
            username = scanner.nextLine();

            System.out.println("Qual a sua senha?");
            password = scanner.nextLine();

            if (username.equals("sunda") && password.equals("1234")) {
                System.out.printf("Bem-vindo %s, sua senha está correta!%n", username);
                break;
            } else {
                System.out.println("Usuário ou senha incorretos. Tente novamente.");
            }
        }

        scanner.close();
    }
}
