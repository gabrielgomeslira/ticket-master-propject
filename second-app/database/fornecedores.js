const { Sequelize, DataTypes } = require('sequelize');
const connection = require('./database.js');

const Fornecedores = connection.define('fornecedores', {
  id: {
    type: DataTypes.INTEGER,
    autoIncrement: true,
    primaryKey: true,
    allowNull: false,
  },
  empresa: {
    type: DataTypes.STRING(255),
    allowNull: true,
  },
  cnpj: {
    type: DataTypes.STRING(255),
    allowNull: true,
  },
  endereco: {
    type: DataTypes.STRING(255),
    allowNull: true,
  }
}, {
  tableName: 'fornecedores',
  timestamps: false,
});


Fornecedores.sync({ alter: true })
  .then(() => console.log('Modelo sincronizado com sucesso.'))
  .catch(error => console.error('Erro ao sincronizar o modelo:', error));

module.exports = Fornecedores;
