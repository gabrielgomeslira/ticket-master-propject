package agenda;

import java.util.Scanner;

public class Main {

	public static void main(String[] args) {
		boolean execucao = true;
		while(execucao == true) {
			System.out.println("=== AGENDA TELEFONICA ===");
			System.out.println("#1 Listar contados");
			System.out.println("#2 Adcionar contados ");
			System.out.println("#3 Editar contados");
			System.out.println("#4 Sair");
			Scanner scanner = new Scanner(System.in);
			System.out.print("Digite a opção desejada: ");
			int escolha  = scanner.nextInt();
			
			switch(escolha) {
				case 1:
					System.out.println("Escolha #1");
					break;
				case 2:
					System.out.println("Escolha #2");
					break;
				case 3:
					System.out.println("Escolha #3");
					break;
				case 4:
					System.out.println("Escolha #4");
					execucao = false;
					scanner.close();
		}
			
	}

}
}