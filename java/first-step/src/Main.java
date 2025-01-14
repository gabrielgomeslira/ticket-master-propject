import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        String username;
        int password;
        
        Scanner scanner = new Scanner(System.in);

        System.out.println("Qual seu usuário?");
        username = scanner.nextLine();

        System.out.println("Boa tarde, " + username + "!");
        System.out.println("Qual a sua senha?");
        password = scanner.nextInt();

        while (username.equals("sunda") && password == 1234) {
            System.out.printf("Bem vindo %s, sua senha é %s%n", username, password);
    	} 
        {
            System.out.println("Usuário ou senha incorretos.");
        }
        scanner.close();
    }
}
