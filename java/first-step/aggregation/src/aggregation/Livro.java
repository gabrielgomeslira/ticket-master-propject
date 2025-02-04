package aggregation;

public class Livro {
	
	String titulo;
	int paginas;
	
	   Livro(String titulo, int paginas){
		   this.titulo = titulo;
		   this.paginas = paginas;		   
	   }
	   
	   String showInfo() {
		   return this.titulo + "(" + this.paginas + ")";
	   }
	

}
