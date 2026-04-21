package com.rsl.proyectoacbd.services;

import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.reflect.TypeToken;
import java.io.IOException;
import java.lang.reflect.Type;
import java.util.List;
import java.util.concurrent.TimeUnit;
import okhttp3.*;

/**
 * Cliente HTTP para comunicación con la API REST del backend.
 * 
 * @author RAQUEL
 */
public class ClienteAPI {

    private static final String URL_BASE = "http://localhost:8080/api";// URL del backend
    // Cliente HTTP reutilizable un solo cliente HTTP que se reutiliza para todas
    // las peticiones que se hagan a la API
    private static final OkHttpClient cliente = new OkHttpClient.Builder().connectTimeout(30, TimeUnit.SECONDS)
            .readTimeout(30, TimeUnit.SECONDS).writeTimeout(30, TimeUnit.SECONDS).build();
    private static final Gson gson = new GsonBuilder().setDateFormat("yyyy-MM-dd'T'HH:mm:ss").create();
    // En el caso de usar fechas le paso el formato que usa MySQL
    // MediaType para Json, la información que enviamos en formato utf-8
    private static final MediaType JSON = MediaType.get("application/json; charset=utf-8");

    // MÉTODOS HTTP
    // GETALL
    public static <T> List<T> getList(String endpoint, Class<T> clazz) throws IOException {
        String url = URL_BASE + endpoint;
        Request request = new Request.Builder().url(url).get().build();
        try (Response response = cliente.newCall(request).execute()) {
            if (!response.isSuccessful()) {
                throw new IOException("Error en la conexión HTTP: " + response.code() + " - " + response.message());
            }
            String jsonResponse = response.body().string();
            Type tipoLista = TypeToken.getParameterized(List.class, clazz).getType();
            return gson.fromJson(jsonResponse, tipoLista);
        }
    }

    // POST/INSERT

    public static <T> T post(String endpoint, Object objeto, Class<T> clazz) throws IOException {
        String url = URL_BASE + endpoint;
        String json = gson.toJson(objeto);
        RequestBody requestBody = RequestBody.create(json, JSON);
        Request request = new Request.Builder().url(url).post(requestBody).build();
        try (Response response = cliente.newCall(request).execute()) {
            if (!response.isSuccessful()) {
                throw new IOException("Error en la conexión HTTP: " + response.code() + " - " + response.message());
            }
            String jsonResponse = response.body().string();
            return gson.fromJson(jsonResponse, clazz);
        }
    }

    // PUT/UPDATE
    public static <T> T put(String endpoint, Object objeto, Class<T> clazz) throws IOException {
        String url = URL_BASE + endpoint;
        String json = gson.toJson(objeto);
        RequestBody requestBody = RequestBody.create(json, JSON);
        Request request = new Request.Builder().url(url).put(requestBody).build();
        try (Response response = cliente.newCall(request).execute()) {
            if (!response.isSuccessful()) {
                throw new IOException("Error en la conexión HTTP: " + response.code() + " - " + response.message());
            }
            String jsonResponse = response.body().string();
            return gson.fromJson(jsonResponse, clazz);
        }
    }

    // DELETE
    public static void delete(String endpoint) throws IOException {
        String url = URL_BASE + endpoint;
        Request request = new Request.Builder().url(url).delete().build();
        try (Response response = cliente.newCall(request).execute()) {
            if (!response.isSuccessful()) {
                throw new IOException("Error en la conexión HTTP: " + response.code() + " - " + response.message());
            }
        }
    }
}
