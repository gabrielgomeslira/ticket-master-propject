const bodyParser = require("body-parser");
const express = require("express");
const app = express();
const connection = require("./database/database.js");
const Equipamentos = require("./database/equipamentos.js");
const Fornecedores = require("./database/fornecedores.js");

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


app.get("/fornecedores", (req, res) => {
    Fornecedores.findAll({raw: true}).then(fornecedores => {
        console.log(fornecedores);
            res.render("fornecedores",{
                fornecedores: fornecedores
            });
    })
    
})


app.post("/add", async (req, res) => {
    try {
        const { nome, descricao, preco } = req.body; 

        await Equipamentos.create({ 
            nome,
            descricao,
            preco
        });

        res.redirect("/");  
    } catch (error) {
        console.error(error);
        res.status(500).json({ message: 'An error occurred' });  
    }
});

// API Teste
app.get('/get/:id', async (req, res) => {
  try {
    const userId = req.params.id;
    const user = await Equipamentos.findByPk(userId);

    if (user) {
      res.json(user);
    } else {
      res.status(404).json({ message: 'Equipamento não encontrado' });
    }
  } catch (error) {
    res.status(500).json({ message: 'Erro interno', error });
  }
});


app.post("/edit", async (req, res) => {
    try {        
        const id = req.body.id;
        const nome = req.body.nome;
        const descricao = req.body.descricao;
        const preco = req.body.preco;

        if (!id) {
            return res.status(400).json({ message: 'ID é necessário' });
        }

        const [updated] = await Equipamentos.update(
            {
                nome: nome,
                descricao: descricao,
                preco: preco
            },
            {
                where: { id: id } 
            }
        );

        if (updated === 0) {
            return res.status(404).json({ message: 'Equipamento não encontrado' });
        }
        res.redirect("/");
    } catch (error) {
        console.error(error);
        res.status(500).json({ message: 'Ocorreu um erro' });
    }
});



app.post("/delete", async (req, res) => {
    try {
        const id = req.body.id;
        console.log('ID recebido para exclusão:', id); 
        await Equipamentos.destroy({
            where: {
                id: id
            }
        });
        res.redirect("/");
    } catch (error) {
        console.error('Erro ao deletar o item:', error);
        res.status(500).send("Erro ao deletar o equipamento.");
    }
});




app.listen(8080, () => {console.log("App Rodando! http://localhost:8080/")});