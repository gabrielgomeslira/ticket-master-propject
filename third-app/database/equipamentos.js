const { Sequelize, DataTypes } = require('sequelize');
const connection = require('./database.js');
const Empresa = require('./fornecedores.js');

const Equipamentos = connection.define('equipamentos', {
  id: {
    type: DataTypes.INTEGER,
    autoIncrement: true,
    primaryKey: true,
    allowNull: false,
  },
  fornecedoresId: {
    type: DataTypes.INTEGER,
    references: {
      model: Empresa, 
      key: 'id',     
    },
    onUpdate: 'CASCADE',
    onDelete: 'SET NULL',
  },
  nome: {
    type: DataTypes.STRING(255),
    allowNull: true,
  },
  descricao: {
    type: DataTypes.TEXT,
    allowNull: true,
  },
  preco: {
    type: DataTypes.DECIMAL(10, 2),
    allowNull: true,
  }
}, {
  tableName: 'equipamentos',
  timestamps: false,
});


Equipamentos.sync({ alter: true })
  .then(() => console.log('Modelo sincronizado com sucesso.'))
  .catch(error => console.error('Erro ao sincronizar o modelo:', error));

module.exports = Equipamentos;
