package poo;
import java.util.Scanner;
import java.util.List;

public class Logar {
	private static List<String> lista = Listar.getLista();
	static public void logar() {
		System.out.println("#############################");
		System.out.println("######### LOGAR #########");
		System.out.println("#############################");
		System.out.println("");
		Scanner scanner = new Scanner(System.in);
		System.out.println("Digite o nome do usuário: ");
		String login = scanner.nextLine();
		System.out.println("Digite a senha do usuário: ");
		for (String i : lista) {
			if (i.equals(login)) {
				System.out.println("Seja bem vindo " + login);
				break;		
				} else {
					System.out.println("Usuário não encontrado, tente novamente.");
				}

			} 
	}
}
