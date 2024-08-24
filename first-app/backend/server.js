const bodyParser = require("body-parser");
const express = require("express");
const mysql = require("mysql2");
const path = require('path');
const app = express();
require('dotenv').config();



app.use(bodyParser.urlencoded({extended: false}));
app.use(bodyParser.json());


app.use(express.json());
const port = process.env.PORT;
app.listen (port, () => {
    console.log(`Sucesso: localhost:${port}`)
});


app.get("/", async (req, res) => {
    res.json({status: "API esta pronta :p"});
})

app.get("/equipamentos/nome/:nome", async (req, res) => {
    const query = "SELECT * FROM equipamentos WHERE nome = ?";
    pool.query(query, [req.params.nome], (error, results) => {
        if (!results[0]) {
            res.json({ status: "Not Found"});
        } else {
            res.json(results[0]);
        }
    });
});

app.get("/forms", async (req, res) => {
    res.sendFile(path.join(__dirname, '../frontend/forms.html'));
})


app.post("/inserir", async (req, res)=> {
    const data = {
        nome: req.body.nome,
        descricao: req.body.descricao,
        preco: req.body.preco
    }
    const query = "INSERT INTO equipamentos(nome,descricao,preco) VALUES (?, ?, ?)";
    pool.query(query, Object.values(data), (error) => {
        if (error) {
            res.json({status: "error", reason: error.code});
        } else {
            res.json({status: "Success", data: data});
        }
    })
})



app.post("/apagar/:id", async (req, res) => {
    const query = "SELECT * FROM equipamentos WHERE id = ?";
    pool.query(query, [req.params.id], (error, results) => {
        if (!results[0]) {
            res.json({ status: "Item não encontrado."});
        } else {
            const query = "DELETE FROM equipamentos WHERE id = ?";
            pool.query(query, [req.params.id], (error, resulsts) => {
                res.json({status: "Item deletado"});
            } )
        }
    });
});



const pool = mysql.createPool({
    host: process.env.DB_HOST,
    user: process.env.DB_USER,
    password: process.env.DB_PASS,
    database: process.env.DB_NAME,
})






const hello = process.env.TESTE

console.log(hello)