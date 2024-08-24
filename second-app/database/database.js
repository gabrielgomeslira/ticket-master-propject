const Sequelize = require("sequelize");

const connection = new Sequelize('ap', 'ggomes', '6/T6s2sg', {
    host: '164.152.43.235',
    dialect: 'mysql'
})


module.exports = connection;