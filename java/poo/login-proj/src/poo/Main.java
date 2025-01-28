package poo;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        boolean isRunning = true;
        while (isRunning) {
            System.out.println("Selecione uma opção: ");
            System.out.println("1 - Logar");
            System.out.println("2 - Registrar");
            System.out.println("3 - Listar Usuários");
            System.out.println("4 - Sair");

            
            int choose = scanner.nextInt();
            scanner.nextLine();
            
            switch (choose) {
                case 1:
                	Logar.logar();
                    break;
                case 2:
                	Registrar.registrar();
                    break;
                case 3:
                	Listar.listar();
                    break;
                case 4:
                    System.out.println("Saindo...");
                    isRunning = false;
                    break;
                default:
                    System.out.println("Opção inválida, tente novamente.");
            }
        }
        
        scanner.close();
    }
}
