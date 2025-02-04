package auth;

public class User {
	String login;
	String passwd;
	
	User(String login, String passwd){
		this.login = login;
		this.passwd = passwd;
	}
	
	void showAuth(){
		System.out.println(this.login + " " + this.passwd);
	}

}
