package poo;

import java.util.ArrayList;
import java.util.List;

public class Listar {
    private static List<String> lista = new ArrayList<>();

    public static List<String> getLista() {
        return lista;
    }

    public static void listar() {
        if (lista.isEmpty()) {
            System.out.println("Nenhum usuário registrado.");
        } else {
            System.out.println("Usuários registrados:");
            for (String usuario : lista) {
                System.out.println(usuario);
            }
        }
    }
}