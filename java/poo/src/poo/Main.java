package poo;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        boolean isRunning = true;

        while (isRunning) {
            System.out.println("Selecione uma opção: ");
            System.out.println("1 - Logar");
            System.out.println("2 - Outra opção");
            System.out.println("3 - Outra opção");
            System.out.println("4 - Sair");
            
            int choose = scanner.nextInt();
            scanner.nextLine();
            
            switch (choose) {
                case 1:
                    logar(scanner);
                    break;
                case 2:
                	registrar(scanner);
                    break;
                case 3:
                    System.out.println("Saindo...");
                    isRunning = false;
                    break;
                default:
                    System.out.println("Opção inválida, tente novamente.");
            }
        }
        
        scanner.close();
    }

    static void logar(Scanner scanner) {
        System.out.println("Digite seu login:");
        String login = scanner.nextLine();
        System.out.println("Seja Bem-Vindo " + login);
    }
    static void registrar(Scanner scanner) {
    	System.out.println("********");
    	System.out.println("REGISTRAR");
    	System.out.println("********");
    	System.out.println("Login: ");
    	String login = scanner.nextLine();
    	System.out.println("Senha: ");
    	String senha = scanner.nextLine();    	
    	
    }
}
