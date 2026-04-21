package com.rsl.enero2026.datos.local


    import androidx.room.Dao
    import androidx.room.Insert
    import androidx.room.Query
    import androidx.room.Update
    import com.rsl.enero2026.datos.local.entities.Usuario
    import kotlinx.coroutines.flow.Flow

@Dao
    interface UsuarioDao {
        // Para registrar un nuevo usuario
        @Insert
        suspend fun registrarUsuario(user: Usuario) //Este metodo se ejecuta en un hilo que se dira en el codigo, NO en el principal, se llamara desde una corrutina obligatoriamente(suspend)
        // Para buscar un usuario por sus credenciales (Login)
        @Query("SELECT * FROM tblUsuarios WHERE login = :userLogin" +
                " AND password = :userPass LIMIT 1")
        suspend fun login(userLogin: String, userPass: String): Usuario? //El valor que devuelve puede ser nulo(?)

        // Para verificar si un nombre de usuario ya existe
        @Query("SELECT EXISTS(SELECT * FROM tblUsuarios " +
                "WHERE login = :userLogin)")
        suspend fun existeUsuario(userLogin: String): Boolean








    }