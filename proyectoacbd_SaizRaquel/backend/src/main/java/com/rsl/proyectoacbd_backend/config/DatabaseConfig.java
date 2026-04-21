package com.rsl.proyectoacbd_backend.config;

import com.zaxxer.hikari.HikariDataSource;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.jdbc.datasource.DriverManagerDataSource;

import javax.sql.DataSource;
import java.sql.Connection;
import java.sql.SQLException;
import java.sql.Statement;

/**
 * Configuración de la base de datos con HikariCP.
 * Crea automáticamente la base de datos si no existe.
 * 
 * @author RAQUEL
 */
@Configuration
public class DatabaseConfig {

    @Value("${database.host:localhost}")
    private String host;

    @Value("${database.port:3306}")
    private String port;

    @Value("${database.name:gams}")
    private String databaseName;

    @Value("${database.username:userjava}")
    private String username;

    @Value("${database.password:SQLPassword}")
    private String password;

    @Bean
    public DataSource dataSource() {
        createDatabaseIfNotExists();

        HikariDataSource dataSource = new HikariDataSource();
        dataSource.setJdbcUrl(String.format("jdbc:mysql://%s:%s/%s", host, port, databaseName));
        dataSource.setUsername(username);
        dataSource.setPassword(password);
        dataSource.setDriverClassName("com.mysql.cj.jdbc.Driver");
        return dataSource;
    }

    private void createDatabaseIfNotExists() {
        DriverManagerDataSource tempDataSource = new DriverManagerDataSource();
        tempDataSource.setUrl(String.format("jdbc:mysql://%s:%s/", host, port));
        tempDataSource.setUsername(username);
        tempDataSource.setPassword(password);

        try (Connection conn = tempDataSource.getConnection();
                Statement stmt = conn.createStatement()) {
            stmt.executeUpdate("CREATE DATABASE IF NOT EXISTS " + databaseName);
        } catch (SQLException e) {
            throw new IllegalStateException("Error al crear la base de datos: " + e.getMessage(), e);
        }
    }
}
