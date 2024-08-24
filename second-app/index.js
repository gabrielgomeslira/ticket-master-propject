const bodyParser = require("body-parser");
const express = require("express");
const app = express();
const connection = require("./database/database.js");
const Equipamentos = require("./database/equipamentos.js");

connection
    .authenticate()
    .then(()=> {
        console.log("DB Sucesso")
    })
    .catch((msgErro) => {
        console.log(msgErro);
    })

// EJS
app.set('view engine', 'ejs');
app.use(express.static('public'));

// BodyParser
app.use(express.urlencoded({ extended: false }));
app.use(bodyParser.json());

//Rotas
app.get("/", (req, res) => {
    Equipamentos.findAll({raw: true}).then(equipamentos => {
        console.log(equipamentos);
            res.render("index",{
                equipamentos: equipamentos
            });
    })
    
})

app.get("/form",(req, res) => {
    res.render("form");
})

app.post("/saved",(req, res) => {
    var nome = req.body.nome;
    var descricao = req.body.descricao;
    var preco = req.body.preco;
    Equipamentos.create({
        nome: nome,
        descricao: descricao,
        preco: preco
    }).then (() => {
        res.redirect("/")
    })
})


app.listen(8080, () => {console.log("App Rodando! http://localhost:8080/")});