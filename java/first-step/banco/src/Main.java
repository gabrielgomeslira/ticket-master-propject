import java.time.temporal.TemporalAmount;
import java.util.Scanner;

public class Main {
	static Scanner scanner = new Scanner(System.in);
    public static void main(String[] args) { 
    
    double saldo = 0;
    boolean isRunning = true;
    int choice;
    
    while(isRunning) {

        System.out.println("BANCO DO BOÇAL");
        System.out.println("***************");
        System.out.println("1. Mostrar Saldo");
        System.out.println("2. Depositar");
        System.out.println("3. Sacar");
        System.out.println("4. Exit");
        System.out.println("Escolha (1-4)");
        choice = scanner.nextInt();
        switch(choice){
        	case 1 -> mostrarSaldo(saldo);
        	case 2 -> saldo += depositar();
        	case 3 -> saldo -= sacar(saldo);
        	case 4 -> isRunning = false;
        	default -> System.out.println("ESCOLHA INVALIDA.");
        }   	
    }    
    scanner.close();
    	
    }
    static void mostrarSaldo(double saldo) {
        System.out.println("***************");
    	System.out.printf("$%.2f\n", saldo);
    }
    static double depositar() {
    	
    	double valor;
    	
    	System.out.println("Qual o valor para depositar ?");
    	valor = scanner.nextDouble();
    	
    	if(valor < 0) {
    		System.out.println("O Valor não pode ser negativo!");
    		return 0;
    	}
    	else {
    		return valor;
    	}
    }
    
    static double sacar(double saldo) {
    	
    	double valor;
    	
    	System.out.println("Qual o valor para sacar ?");
    	valor = scanner.nextDouble();
    	
    	if(valor > saldo) {
    		System.out.println("Saldo insuficiente");
    		return 0;
    	}
    	else if(valor < 0) {
    		System.out.println("O valor não pode ser negativo.");
    		return 0;
    	}
     	else {
    		return valor;
    	}
    }
}
