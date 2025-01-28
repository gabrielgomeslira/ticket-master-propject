package poo;

import java.util.Scanner;
import java.util.List;

public class Registrar {
	private static List<String> lista = Listar.getLista();
	static public void registrar() {
		System.out.println("#############################");
		System.out.println("######### REGISTRAR #########");
		System.out.println("#############################");
		System.out.println("");
		Scanner scanner = new Scanner(System.in);
		System.out.println("Digite o nome do usuário: ");
		String login = scanner.nextLine();
		lista.add(login);
		System.out.println("Usuário "+login+" registrado com sucesso");
	}
}
