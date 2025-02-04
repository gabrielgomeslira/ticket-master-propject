package aggregation;

public class Main {

	public static void main(String[] args) {
		
		Livro livro1 = new Livro("O Peque no Principe", 215);
		Livro livro2 = new Livro("Revolução dos Bichos", 415);
		Livro livro3 = new Livro("Tranformando Suor em Ouro", 482);
		
		Livro[] livros = {livro1,livro2,livro3};
		
		Biblioteca biblioteca = new Biblioteca("PMCG", 2005, livros);
		
		biblioteca.showInfo();
		
	}
}
