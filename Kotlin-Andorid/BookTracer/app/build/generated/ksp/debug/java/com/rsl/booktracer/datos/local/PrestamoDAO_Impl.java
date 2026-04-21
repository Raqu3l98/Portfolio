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
import com.rsl.booktracer.datos.local.entities.Prestamo;
import java.lang.Class;
import java.lang.Exception;
import java.lang.Integer;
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
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.Flow;

@Generated("androidx.room.RoomProcessor")
@SuppressWarnings({"unchecked", "deprecation"})
public final class PrestamoDAO_Impl implements PrestamoDAO {
  private final RoomDatabase __db;

  private final EntityInsertionAdapter<Prestamo> __insertionAdapterOfPrestamo;

  private final SharedSQLiteStatement __preparedStmtOfEliminarPrestamo;

  public PrestamoDAO_Impl(@NonNull final RoomDatabase __db) {
    this.__db = __db;
    this.__insertionAdapterOfPrestamo = new EntityInsertionAdapter<Prestamo>(__db) {
      @Override
      @NonNull
      protected String createQuery() {
        return "INSERT OR ABORT INTO `tblPrestamo` (`idPrestamo`,`isbnLibro`,`dniPersona`,`fechaPrestamo`) VALUES (?,?,?,?)";
      }

      @Override
      protected void bind(@NonNull final SupportSQLiteStatement statement,
          @NonNull final Prestamo entity) {
        if (entity.getIdPrestamo() == null) {
          statement.bindNull(1);
        } else {
          statement.bindLong(1, entity.getIdPrestamo());
        }
        statement.bindString(2, entity.getIsbnLibro());
        statement.bindString(3, entity.getDniPersona());
        statement.bindString(4, entity.getFechaPrestamo());
      }
    };
    this.__preparedStmtOfEliminarPrestamo = new SharedSQLiteStatement(__db) {
      @Override
      @NonNull
      public String createQuery() {
        final String _query = "DELETE FROM tblPrestamo WHERE isbnLibro = ?";
        return _query;
      }
    };
  }

  @Override
  public Object altaPrestamo(final Prestamo prestamo,
      final Continuation<? super Long> $completion) {
    return CoroutinesRoom.execute(__db, true, new Callable<Long>() {
      @Override
      @NonNull
      public Long call() throws Exception {
        __db.beginTransaction();
        try {
          final Long _result = __insertionAdapterOfPrestamo.insertAndReturnId(prestamo);
          __db.setTransactionSuccessful();
          return _result;
        } finally {
          __db.endTransaction();
        }
      }
    }, $completion);
  }

  @Override
  public Object eliminarPrestamo(final String isbn,
      final Continuation<? super Integer> $completion) {
    return CoroutinesRoom.execute(__db, true, new Callable<Integer>() {
      @Override
      @NonNull
      public Integer call() throws Exception {
        final SupportSQLiteStatement _stmt = __preparedStmtOfEliminarPrestamo.acquire();
        int _argIndex = 1;
        _stmt.bindString(_argIndex, isbn);
        try {
          __db.beginTransaction();
          try {
            final Integer _result = _stmt.executeUpdateDelete();
            __db.setTransactionSuccessful();
            return _result;
          } finally {
            __db.endTransaction();
          }
        } finally {
          __preparedStmtOfEliminarPrestamo.release(_stmt);
        }
      }
    }, $completion);
  }

  @Override
  public Flow<List<Prestamo>> getPrestamos() {
    final String _sql = "SELECT * FROM tblPrestamo";
    final RoomSQLiteQuery _statement = RoomSQLiteQuery.acquire(_sql, 0);
    return CoroutinesRoom.createFlow(__db, false, new String[] {"tblPrestamo"}, new Callable<List<Prestamo>>() {
      @Override
      @NonNull
      public List<Prestamo> call() throws Exception {
        final Cursor _cursor = DBUtil.query(__db, _statement, false, null);
        try {
          final int _cursorIndexOfIdPrestamo = CursorUtil.getColumnIndexOrThrow(_cursor, "idPrestamo");
          final int _cursorIndexOfIsbnLibro = CursorUtil.getColumnIndexOrThrow(_cursor, "isbnLibro");
          final int _cursorIndexOfDniPersona = CursorUtil.getColumnIndexOrThrow(_cursor, "dniPersona");
          final int _cursorIndexOfFechaPrestamo = CursorUtil.getColumnIndexOrThrow(_cursor, "fechaPrestamo");
          final List<Prestamo> _result = new ArrayList<Prestamo>(_cursor.getCount());
          while (_cursor.moveToNext()) {
            final Prestamo _item;
            final Long _tmpIdPrestamo;
            if (_cursor.isNull(_cursorIndexOfIdPrestamo)) {
              _tmpIdPrestamo = null;
            } else {
              _tmpIdPrestamo = _cursor.getLong(_cursorIndexOfIdPrestamo);
            }
            final String _tmpIsbnLibro;
            _tmpIsbnLibro = _cursor.getString(_cursorIndexOfIsbnLibro);
            final String _tmpDniPersona;
            _tmpDniPersona = _cursor.getString(_cursorIndexOfDniPersona);
            final String _tmpFechaPrestamo;
            _tmpFechaPrestamo = _cursor.getString(_cursorIndexOfFechaPrestamo);
            _item = new Prestamo(_tmpIdPrestamo,_tmpIsbnLibro,_tmpDniPersona,_tmpFechaPrestamo);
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
  public Object getPrestamo(final long idPrestamo,
      final Continuation<? super Prestamo> $completion) {
    final String _sql = "SELECT * FROM tblPrestamo WHERE idPrestamo= ?";
    final RoomSQLiteQuery _statement = RoomSQLiteQuery.acquire(_sql, 1);
    int _argIndex = 1;
    _statement.bindLong(_argIndex, idPrestamo);
    final CancellationSignal _cancellationSignal = DBUtil.createCancellationSignal();
    return CoroutinesRoom.execute(__db, false, _cancellationSignal, new Callable<Prestamo>() {
      @Override
      @Nullable
      public Prestamo call() throws Exception {
        final Cursor _cursor = DBUtil.query(__db, _statement, false, null);
        try {
          final int _cursorIndexOfIdPrestamo = CursorUtil.getColumnIndexOrThrow(_cursor, "idPrestamo");
          final int _cursorIndexOfIsbnLibro = CursorUtil.getColumnIndexOrThrow(_cursor, "isbnLibro");
          final int _cursorIndexOfDniPersona = CursorUtil.getColumnIndexOrThrow(_cursor, "dniPersona");
          final int _cursorIndexOfFechaPrestamo = CursorUtil.getColumnIndexOrThrow(_cursor, "fechaPrestamo");
          final Prestamo _result;
          if (_cursor.moveToFirst()) {
            final Long _tmpIdPrestamo;
            if (_cursor.isNull(_cursorIndexOfIdPrestamo)) {
              _tmpIdPrestamo = null;
            } else {
              _tmpIdPrestamo = _cursor.getLong(_cursorIndexOfIdPrestamo);
            }
            final String _tmpIsbnLibro;
            _tmpIsbnLibro = _cursor.getString(_cursorIndexOfIsbnLibro);
            final String _tmpDniPersona;
            _tmpDniPersona = _cursor.getString(_cursorIndexOfDniPersona);
            final String _tmpFechaPrestamo;
            _tmpFechaPrestamo = _cursor.getString(_cursorIndexOfFechaPrestamo);
            _result = new Prestamo(_tmpIdPrestamo,_tmpIsbnLibro,_tmpDniPersona,_tmpFechaPrestamo);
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

  @NonNull
  public static List<Class<?>> getRequiredConverters() {
    return Collections.emptyList();
  }
}
