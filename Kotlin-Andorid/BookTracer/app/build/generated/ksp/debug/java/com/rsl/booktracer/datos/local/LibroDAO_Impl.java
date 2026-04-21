package com.rsl.booktracer.datos.local;

import android.database.Cursor;
import android.os.CancellationSignal;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.room.CoroutinesRoom;
import androidx.room.EntityInsertionAdapter;
import androidx.room.RoomDatabase;
import androidx.room.RoomSQLiteQuery;
import androidx.room.SharedSQLiteStatement;
import androidx.room.util.CursorUtil;
import androidx.room.util.DBUtil;
import androidx.sqlite.db.SupportSQLiteStatement;
import com.rsl.booktracer.datos.local.entities.Libro;
import java.lang.Boolean;
import java.lang.Class;
import java.lang.Exception;
import java.lang.Long;
import java.lang.Object;
import java.lang.Override;
import java.lang.String;
import java.lang.SuppressWarnings;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.concurrent.Callable;
import javax.annotation.processing.Generated;
import kotlin.Unit;
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.Flow;

@Generated("androidx.room.RoomProcessor")
@SuppressWarnings({"unchecked", "deprecation"})
public final class LibroDAO_Impl implements LibroDAO {
  private final RoomDatabase __db;

  private final EntityInsertionAdapter<Libro> __insertionAdapterOfLibro;

  private final SharedSQLiteStatement __preparedStmtOfEliminarLibro;

  public LibroDAO_Impl(@NonNull final RoomDatabase __db) {
    this.__db = __db;
    this.__insertionAdapterOfLibro = new EntityInsertionAdapter<Libro>(__db) {
      @Override
      @NonNull
      protected String createQuery() {
        return "INSERT OR IGNORE INTO `tblLibro` (`isbn`,`titulo`,`autor`) VALUES (?,?,?)";
      }

      @Override
      protected void bind(@NonNull final SupportSQLiteStatement statement,
          @NonNull final Libro entity) {
        statement.bindString(1, entity.getIsbn());
        statement.bindString(2, entity.getTitulo());
        statement.bindString(3, entity.getAutor());
      }
    };
    this.__preparedStmtOfEliminarLibro = new SharedSQLiteStatement(__db) {
      @Override
      @NonNull
      public String createQuery() {
        final String _query = "DELETE FROM tblLibro WHERE isbn= ?";
        return _query;
      }
    };
  }

  @Override
  public Object altaLibro(final Libro libro, final Continuation<? super Long> $completion) {
    return CoroutinesRoom.execute(__db, true, new Callable<Long>() {
      @Override
      @NonNull
      public Long call() throws Exception {
        __db.beginTransaction();
        try {
          final Long _result = __insertionAdapterOfLibro.insertAndReturnId(libro);
          __db.setTransactionSuccessful();
          return _result;
        } finally {
          __db.endTransaction();
        }
      }
    }, $completion);
  }

  @Override
  public Object eliminarLibro(final String isbnLibro,
      final Continuation<? super Unit> $completion) {
    return CoroutinesRoom.execute(__db, true, new Callable<Unit>() {
      @Override
      @NonNull
      public Unit call() throws Exception {
        final SupportSQLiteStatement _stmt = __preparedStmtOfEliminarLibro.acquire();
        int _argIndex = 1;
        _stmt.bindString(_argIndex, isbnLibro);
        try {
          __db.beginTransaction();
          try {
            _stmt.executeUpdateDelete();
            __db.setTransactionSuccessful();
            return Unit.INSTANCE;
          } finally {
            __db.endTransaction();
          }
        } finally {
          __preparedStmtOfEliminarLibro.release(_stmt);
        }
      }
    }, $completion);
  }

  @Override
  public Flow<List<Libro>> getLibros() {
    final String _sql = "SELECT * FROM tblLibro";
    final RoomSQLiteQuery _statement = RoomSQLiteQuery.acquire(_sql, 0);
    return CoroutinesRoom.createFlow(__db, false, new String[] {"tblLibro"}, new Callable<List<Libro>>() {
      @Override
      @NonNull
      public List<Libro> call() throws Exception {
        final Cursor _cursor = DBUtil.query(__db, _statement, false, null);
        try {
          final int _cursorIndexOfIsbn = CursorUtil.getColumnIndexOrThrow(_cursor, "isbn");
          final int _cursorIndexOfTitulo = CursorUtil.getColumnIndexOrThrow(_cursor, "titulo");
          final int _cursorIndexOfAutor = CursorUtil.getColumnIndexOrThrow(_cursor, "autor");
          final List<Libro> _result = new ArrayList<Libro>(_cursor.getCount());
          while (_cursor.moveToNext()) {
            final Libro _item;
            final String _tmpIsbn;
            _tmpIsbn = _cursor.getString(_cursorIndexOfIsbn);
            final String _tmpTitulo;
            _tmpTitulo = _cursor.getString(_cursorIndexOfTitulo);
            final String _tmpAutor;
            _tmpAutor = _cursor.getString(_cursorIndexOfAutor);
            _item = new Libro(_tmpIsbn,_tmpTitulo,_tmpAutor);
            _result.add(_item);
          }
          return _result;
        } finally {
          _cursor.close();
        }
      }

      @Override
      protected void finalize() {
        _statement.release();
      }
    });
  }

  @Override
  public Object getLibro(final String isbnLibro, final Continuation<? super Libro> $completion) {
    final String _sql = "SELECT * FROM tblLibro WHERE isbn=?";
    final RoomSQLiteQuery _statement = RoomSQLiteQuery.acquire(_sql, 1);
    int _argIndex = 1;
    _statement.bindString(_argIndex, isbnLibro);
    final CancellationSignal _cancellationSignal = DBUtil.createCancellationSignal();
    return CoroutinesRoom.execute(__db, false, _cancellationSignal, new Callable<Libro>() {
      @Override
      @Nullable
      public Libro call() throws Exception {
        final Cursor _cursor = DBUtil.query(__db, _statement, false, null);
        try {
          final int _cursorIndexOfIsbn = CursorUtil.getColumnIndexOrThrow(_cursor, "isbn");
          final int _cursorIndexOfTitulo = CursorUtil.getColumnIndexOrThrow(_cursor, "titulo");
          final int _cursorIndexOfAutor = CursorUtil.getColumnIndexOrThrow(_cursor, "autor");
          final Libro _result;
          if (_cursor.moveToFirst()) {
            final String _tmpIsbn;
            _tmpIsbn = _cursor.getString(_cursorIndexOfIsbn);
            final String _tmpTitulo;
            _tmpTitulo = _cursor.getString(_cursorIndexOfTitulo);
            final String _tmpAutor;
            _tmpAutor = _cursor.getString(_cursorIndexOfAutor);
            _result = new Libro(_tmpIsbn,_tmpTitulo,_tmpAutor);
          } else {
            _result = null;
          }
          return _result;
        } finally {
          _cursor.close();
          _statement.release();
        }
      }
    }, $completion);
  }

  @Override
  public Object existeLibro(final String isbnLibro,
      final Continuation<? super Boolean> $completion) {
    final String _sql = "SELECT EXISTS(SELECT 1 FROM tblLibro WHERE isbn= ?)";
    final RoomSQLiteQuery _statement = RoomSQLiteQuery.acquire(_sql, 1);
    int _argIndex = 1;
    _statement.bindString(_argIndex, isbnLibro);
    final CancellationSignal _cancellationSignal = DBUtil.createCancellationSignal();
    return CoroutinesRoom.execute(__db, false, _cancellationSignal, new Callable<Boolean>() {
      @Override
      @NonNull
      public Boolean call() throws Exception {
        final Cursor _cursor = DBUtil.query(__db, _statement, false, null);
        try {
          final Boolean _result;
          if (_cursor.moveToFirst()) {
            final int _tmp;
            _tmp = _cursor.getInt(0);
            _result = _tmp != 0;
          } else {
            _result = false;
          }
          return _result;
        } finally {
          _cursor.close();
          _statement.release();
        }
      }
    }, $completion);
  }

  @Override
  public Object librosConPrestamo(final String isbnLibro,
      final Continuation<? super LibroPresatado> $completion) {
    final String _sql = "SELECT tblLibro.*, tblPrestamo.* FROM tblLibro INNER JOIN tblPrestamo ON tblPrestamo.isbnLibro=tblLibro.isbn WHERE tblPrestamo.isbnLibro= ?";
    final RoomSQLiteQuery _statement = RoomSQLiteQuery.acquire(_sql, 1);
    int _argIndex = 1;
    _statement.bindString(_argIndex, isbnLibro);
    final CancellationSignal _cancellationSignal = DBUtil.createCancellationSignal();
    return CoroutinesRoom.execute(__db, false, _cancellationSignal, new Callable<LibroPresatado>() {
      @Override
      @Nullable
      public LibroPresatado call() throws Exception {
        final Cursor _cursor = DBUtil.query(__db, _statement, false, null);
        try {
          final int _cursorIndexOfIsbn = CursorUtil.getColumnIndexOrThrow(_cursor, "isbn");
          final int _cursorIndexOfTitulo = CursorUtil.getColumnIndexOrThrow(_cursor, "titulo");
          final int _cursorIndexOfAutor = CursorUtil.getColumnIndexOrThrow(_cursor, "autor");
          final int _cursorIndexOfDniPersona = CursorUtil.getColumnIndexOrThrow(_cursor, "dniPersona");
          final LibroPresatado _result;
          if (_cursor.moveToFirst()) {
            final String _tmpDniPersona;
            if (_cursor.isNull(_cursorIndexOfDniPersona)) {
              _tmpDniPersona = null;
            } else {
              _tmpDniPersona = _cursor.getString(_cursorIndexOfDniPersona);
            }
            final Libro _tmpLibro;
            final String _tmpIsbn;
            _tmpIsbn = _cursor.getString(_cursorIndexOfIsbn);
            final String _tmpTitulo;
            _tmpTitulo = _cursor.getString(_cursorIndexOfTitulo);
            final String _tmpAutor;
            _tmpAutor = _cursor.getString(_cursorIndexOfAutor);
            _tmpLibro = new Libro(_tmpIsbn,_tmpTitulo,_tmpAutor);
            _result = new LibroPresatado(_tmpLibro,_tmpDniPersona,null,null);
          } else {
            _result = null;
          }
          return _result;
        } finally {
          _cursor.close();
          _statement.release();
        }
      }
    }, $completion);
  }

  @Override
  public Flow<List<LibroPresatado>> getLibrosConPrestamo() {
    final String _sql = "SELECT tblLibro.*, tblPrestamo.dniPersona FROM tblLibro LEFT JOIN tblPrestamo ON tblLibro.isbn = tblPrestamo.isbnLibro";
    final RoomSQLiteQuery _statement = RoomSQLiteQuery.acquire(_sql, 0);
    return CoroutinesRoom.createFlow(__db, false, new String[] {"tblLibro",
        "tblPrestamo"}, new Callable<List<LibroPresatado>>() {
      @Override
      @NonNull
      public List<LibroPresatado> call() throws Exception {
        final Cursor _cursor = DBUtil.query(__db, _statement, false, null);
        try {
          final int _cursorIndexOfIsbn = CursorUtil.getColumnIndexOrThrow(_cursor, "isbn");
          final int _cursorIndexOfTitulo = CursorUtil.getColumnIndexOrThrow(_cursor, "titulo");
          final int _cursorIndexOfAutor = CursorUtil.getColumnIndexOrThrow(_cursor, "autor");
          final int _cursorIndexOfDniPersona = CursorUtil.getColumnIndexOrThrow(_cursor, "dniPersona");
          final List<LibroPresatado> _result = new ArrayList<LibroPresatado>(_cursor.getCount());
          while (_cursor.moveToNext()) {
            final LibroPresatado _item;
            final String _tmpDniPersona;
            if (_cursor.isNull(_cursorIndexOfDniPersona)) {
              _tmpDniPersona = null;
            } else {
              _tmpDniPersona = _cursor.getString(_cursorIndexOfDniPersona);
            }
            final Libro _tmpLibro;
            final String _tmpIsbn;
            _tmpIsbn = _cursor.getString(_cursorIndexOfIsbn);
            final String _tmpTitulo;
            _tmpTitulo = _cursor.getString(_cursorIndexOfTitulo);
            final String _tmpAutor;
            _tmpAutor = _cursor.getString(_cursorIndexOfAutor);
            _tmpLibro = new Libro(_tmpIsbn,_tmpTitulo,_tmpAutor);
            _item = new LibroPresatado(_tmpLibro,_tmpDniPersona,null,null);
            _result.add(_item);
          }
          return _result;
        } finally {
          _cursor.close();
        }
      }

      @Override
      protected void finalize() {
        _statement.release();
      }
    });
  }

  @NonNull
  public static List<Class<?>> getRequiredConverters() {
    return Collections.emptyList();
  }
}
