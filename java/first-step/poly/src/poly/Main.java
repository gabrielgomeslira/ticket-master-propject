package poly;

public class Main {

	public static void main(String[] args) {
		
		Carro carro = new Carro();
		Bicicleta bicicleta = new Bicicleta();
		Barco barco = new Barco();
		
		Veiculo[] veiculos = {carro, bicicleta, barco};
		
		for(Veiculo veiculo: veiculos) { 
			veiculo.go();
		}
		
		

	}

}
