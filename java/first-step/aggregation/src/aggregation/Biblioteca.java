package aggregation;

public class Biblioteca {
	String nome;
	int ano;
	Livro[] livros;
		Biblioteca(String nome, int ano, Livro[] livros){
			this.nome = nome;
			this.ano = ano;
			this.livros = livros;
		}
		
		void showInfo() {
			System.out.println("===" + this.nome+"("+this.ano+")" + "===");
			for(Livro livro : livros) {
				System.out.println(livro.showInfo());				
			}			
		}
}
