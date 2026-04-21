package com.rsl.booktracer.datos.local;

import androidx.annotation.NonNull;
import androidx.room.DatabaseConfiguration;
import androidx.room.InvalidationTracker;
import androidx.room.RoomDatabase;
import androidx.room.RoomOpenHelper;
import androidx.room.migration.AutoMigrationSpec;
import androidx.room.migration.Migration;
import androidx.room.util.DBUtil;
import androidx.room.util.TableInfo;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import java.lang.Class;
import java.lang.Override;
import java.lang.String;
import java.lang.SuppressWarnings;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import javax.annotation.processing.Generated;

@Generated("androidx.room.RoomProcessor")
@SuppressWarnings({"unchecked", "deprecation"})
public final class AppDatabase_Impl extends AppDatabase {
  private volatile LibroDAO _libroDAO;

  private volatile PersonaDAO _personaDAO;

  private volatile PrestamoDAO _prestamoDAO;

  @Override
  @NonNull
  protected SupportSQLiteOpenHelper createOpenHelper(@NonNull final DatabaseConfiguration config) {
    final SupportSQLiteOpenHelper.Callback _openCallback = new RoomOpenHelper(config, new RoomOpenHelper.Delegate(2) {
      @Override
      public void createAllTables(@NonNull final SupportSQLiteDatabase db) {
        db.execSQL("CREATE TABLE IF NOT EXISTS `tblLibro` (`isbn` TEXT NOT NULL, `titulo` TEXT NOT NULL, `autor` TEXT NOT NULL, PRIMARY KEY(`isbn`))");
        db.execSQL("CREATE TABLE IF NOT EXISTS `tblPersona` (`dni` TEXT NOT NULL, `nombre` TEXT NOT NULL, `telefono` TEXT NOT NULL, PRIMARY KEY(`dni`))");
        db.execSQL("CREATE TABLE IF NOT EXISTS `tblPrestamo` (`idPrestamo` INTEGER PRIMARY KEY AUTOINCREMENT, `isbnLibro` TEXT NOT NULL, `dniPersona` TEXT NOT NULL, `fechaPrestamo` TEXT NOT NULL, FOREIGN KEY(`isbnLibro`) REFERENCES `tblLibro`(`isbn`) ON UPDATE NO ACTION ON DELETE CASCADE , FOREIGN KEY(`dniPersona`) REFERENCES `tblPersona`(`dni`) ON UPDATE NO ACTION ON DELETE CASCADE )");
        db.execSQL("CREATE INDEX IF NOT EXISTS `index_tblPrestamo_isbnLibro` ON `tblPrestamo` (`isbnLibro`)");
        db.execSQL("CREATE INDEX IF NOT EXISTS `index_tblPrestamo_dniPersona` ON `tblPrestamo` (`dniPersona`)");
        db.execSQL("CREATE TABLE IF NOT EXISTS room_master_table (id INTEGER PRIMARY KEY,identity_hash TEXT)");
        db.execSQL("INSERT OR REPLACE INTO room_master_table (id,identity_hash) VALUES(42, 'ad3bc6151d9582b13070b1a8bca204ae')");
      }

      @Override
      public void dropAllTables(@NonNull final SupportSQLiteDatabase db) {
        db.execSQL("DROP TABLE IF EXISTS `tblLibro`");
        db.execSQL("DROP TABLE IF EXISTS `tblPersona`");
        db.execSQL("DROP TABLE IF EXISTS `tblPrestamo`");
        final List<? extends RoomDatabase.Callback> _callbacks = mCallbacks;
        if (_callbacks != null) {
          for (RoomDatabase.Callback _callback : _callbacks) {
            _callback.onDestructiveMigration(db);
          }
        }
      }

      @Override
      public void onCreate(@NonNull final SupportSQLiteDatabase db) {
        final List<? extends RoomDatabase.Callback> _callbacks = mCallbacks;
        if (_callbacks != null) {
          for (RoomDatabase.Callback _callback : _callbacks) {
            _callback.onCreate(db);
          }
        }
      }

      @Override
      public void onOpen(@NonNull final SupportSQLiteDatabase db) {
        mDatabase = db;
        db.execSQL("PRAGMA foreign_keys = ON");
        internalInitInvalidationTracker(db);
        final List<? extends RoomDatabase.Callback> _callbacks = mCallbacks;
        if (_callbacks != null) {
          for (RoomDatabase.Callback _callback : _callbacks) {
            _callback.onOpen(db);
          }
        }
      }

      @Override
      public void onPreMigrate(@NonNull final SupportSQLiteDatabase db) {
        DBUtil.dropFtsSyncTriggers(db);
      }

      @Override
      public void onPostMigrate(@NonNull final SupportSQLiteDatabase db) {
      }

      @Override
      @NonNull
      public RoomOpenHelper.ValidationResult onValidateSchema(
          @NonNull final SupportSQLiteDatabase db) {
        final HashMap<String, TableInfo.Column> _columnsTblLibro = new HashMap<String, TableInfo.Column>(3);
        _columnsTblLibro.put("isbn", new TableInfo.Column("isbn", "TEXT", true, 1, null, TableInfo.CREATED_FROM_ENTITY));
        _columnsTblLibro.put("titulo", new TableInfo.Column("titulo", "TEXT", true, 0, null, TableInfo.CREATED_FROM_ENTITY));
        _columnsTblLibro.put("autor", new TableInfo.Column("autor", "TEXT", true, 0, null, TableInfo.CREATED_FROM_ENTITY));
        final HashSet<TableInfo.ForeignKey> _foreignKeysTblLibro = new HashSet<TableInfo.ForeignKey>(0);
        final HashSet<TableInfo.Index> _indicesTblLibro = new HashSet<TableInfo.Index>(0);
        final TableInfo _infoTblLibro = new TableInfo("tblLibro", _columnsTblLibro, _foreignKeysTblLibro, _indicesTblLibro);
        final TableInfo _existingTblLibro = TableInfo.read(db, "tblLibro");
        if (!_infoTblLibro.equals(_existingTblLibro)) {
          return new RoomOpenHelper.ValidationResult(false, "tblLibro(com.rsl.booktracer.datos.local.entities.Libro).\n"
                  + " Expected:\n" + _infoTblLibro + "\n"
                  + " Found:\n" + _existingTblLibro);
        }
        final HashMap<String, TableInfo.Column> _columnsTblPersona = new HashMap<String, TableInfo.Column>(3);
        _columnsTblPersona.put("dni", new TableInfo.Column("dni", "TEXT", true, 1, null, TableInfo.CREATED_FROM_ENTITY));
        _columnsTblPersona.put("nombre", new TableInfo.Column("nombre", "TEXT", true, 0, null, TableInfo.CREATED_FROM_ENTITY));
        _columnsTblPersona.put("telefono", new TableInfo.Column("telefono", "TEXT", true, 0, null, TableInfo.CREATED_FROM_ENTITY));
        final HashSet<TableInfo.ForeignKey> _foreignKeysTblPersona = new HashSet<TableInfo.ForeignKey>(0);
        final HashSet<TableInfo.Index> _indicesTblPersona = new HashSet<TableInfo.Index>(0);
        final TableInfo _infoTblPersona = new TableInfo("tblPersona", _columnsTblPersona, _foreignKeysTblPersona, _indicesTblPersona);
        final TableInfo _existingTblPersona = TableInfo.read(db, "tblPersona");
        if (!_infoTblPersona.equals(_existingTblPersona)) {
          return new RoomOpenHelper.ValidationResult(false, "tblPersona(com.rsl.booktracer.datos.local.entities.Persona).\n"
                  + " Expected:\n" + _infoTblPersona + "\n"
                  + " Found:\n" + _existingTblPersona);
        }
        final HashMap<String, TableInfo.Column> _columnsTblPrestamo = new HashMap<String, TableInfo.Column>(4);
        _columnsTblPrestamo.put("idPrestamo", new TableInfo.Column("idPrestamo", "INTEGER", false, 1, null, TableInfo.CREATED_FROM_ENTITY));
        _columnsTblPrestamo.put("isbnLibro", new TableInfo.Column("isbnLibro", "TEXT", true, 0, null, TableInfo.CREATED_FROM_ENTITY));
        _columnsTblPrestamo.put("dniPersona", new TableInfo.Column("dniPersona", "TEXT", true, 0, null, TableInfo.CREATED_FROM_ENTITY));
        _columnsTblPrestamo.put("fechaPrestamo", new TableInfo.Column("fechaPrestamo", "TEXT", true, 0, null, TableInfo.CREATED_FROM_ENTITY));
        final HashSet<TableInfo.ForeignKey> _foreignKeysTblPrestamo = new HashSet<TableInfo.ForeignKey>(2);
        _foreignKeysTblPrestamo.add(new TableInfo.ForeignKey("tblLibro", "CASCADE", "NO ACTION", Arrays.asList("isbnLibro"), Arrays.asList("isbn")));
        _foreignKeysTblPrestamo.add(new TableInfo.ForeignKey("tblPersona", "CASCADE", "NO ACTION", Arrays.asList("dniPersona"), Arrays.asList("dni")));
        final HashSet<TableInfo.Index> _indicesTblPrestamo = new HashSet<TableInfo.Index>(2);
        _indicesTblPrestamo.add(new TableInfo.Index("index_tblPrestamo_isbnLibro", false, Arrays.asList("isbnLibro"), Arrays.asList("ASC")));
        _indicesTblPrestamo.add(new TableInfo.Index("index_tblPrestamo_dniPersona", false, Arrays.asList("dniPersona"), Arrays.asList("ASC")));
        final TableInfo _infoTblPrestamo = new TableInfo("tblPrestamo", _columnsTblPrestamo, _foreignKeysTblPrestamo, _indicesTblPrestamo);
        final TableInfo _existingTblPrestamo = TableInfo.read(db, "tblPrestamo");
        if (!_infoTblPrestamo.equals(_existingTblPrestamo)) {
          return new RoomOpenHelper.ValidationResult(false, "tblPrestamo(com.rsl.booktracer.datos.local.entities.Prestamo).\n"
                  + " Expected:\n" + _infoTblPrestamo + "\n"
                  + " Found:\n" + _existingTblPrestamo);
        }
        return new RoomOpenHelper.ValidationResult(true, null);
      }
    }, "ad3bc6151d9582b13070b1a8bca204ae", "412aba17f206507ac00242fad5838e81");
    final SupportSQLiteOpenHelper.Configuration _sqliteConfig = SupportSQLiteOpenHelper.Configuration.builder(config.context).name(config.name).callback(_openCallback).build();
    final SupportSQLiteOpenHelper _helper = config.sqliteOpenHelperFactory.create(_sqliteConfig);
    return _helper;
  }

  @Override
  @NonNull
  protected InvalidationTracker createInvalidationTracker() {
    final HashMap<String, String> _shadowTablesMap = new HashMap<String, String>(0);
    final HashMap<String, Set<String>> _viewTables = new HashMap<String, Set<String>>(0);
    return new InvalidationTracker(this, _shadowTablesMap, _viewTables, "tblLibro","tblPersona","tblPrestamo");
  }

  @Override
  public void clearAllTables() {
    super.assertNotMainThread();
    final SupportSQLiteDatabase _db = super.getOpenHelper().getWritableDatabase();
    final boolean _supportsDeferForeignKeys = android.os.Build.VERSION.SDK_INT >= android.os.Build.VERSION_CODES.LOLLIPOP;
    try {
      if (!_supportsDeferForeignKeys) {
        _db.execSQL("PRAGMA foreign_keys = FALSE");
      }
      super.beginTransaction();
      if (_supportsDeferForeignKeys) {
        _db.execSQL("PRAGMA defer_foreign_keys = TRUE");
      }
      _db.execSQL("DELETE FROM `tblLibro`");
      _db.execSQL("DELETE FROM `tblPersona`");
      _db.execSQL("DELETE FROM `tblPrestamo`");
      super.setTransactionSuccessful();
    } finally {
      super.endTransaction();
      if (!_supportsDeferForeignKeys) {
        _db.execSQL("PRAGMA foreign_keys = TRUE");
      }
      _db.query("PRAGMA wal_checkpoint(FULL)").close();
      if (!_db.inTransaction()) {
        _db.execSQL("VACUUM");
      }
    }
  }

  @Override
  @NonNull
  protected Map<Class<?>, List<Class<?>>> getRequiredTypeConverters() {
    final HashMap<Class<?>, List<Class<?>>> _typeConvertersMap = new HashMap<Class<?>, List<Class<?>>>();
    _typeConvertersMap.put(LibroDAO.class, LibroDAO_Impl.getRequiredConverters());
    _typeConvertersMap.put(PersonaDAO.class, PersonaDAO_Impl.getRequiredConverters());
    _typeConvertersMap.put(PrestamoDAO.class, PrestamoDAO_Impl.getRequiredConverters());
    return _typeConvertersMap;
  }

  @Override
  @NonNull
  public Set<Class<? extends AutoMigrationSpec>> getRequiredAutoMigrationSpecs() {
    final HashSet<Class<? extends AutoMigrationSpec>> _autoMigrationSpecsSet = new HashSet<Class<? extends AutoMigrationSpec>>();
    return _autoMigrationSpecsSet;
  }

  @Override
  @NonNull
  public List<Migration> getAutoMigrations(
      @NonNull final Map<Class<? extends AutoMigrationSpec>, AutoMigrationSpec> autoMigrationSpecs) {
    final List<Migration> _autoMigrations = new ArrayList<Migration>();
    return _autoMigrations;
  }

  @Override
  public LibroDAO libroDAO() {
    if (_libroDAO != null) {
      return _libroDAO;
    } else {
      synchronized(this) {
        if(_libroDAO == null) {
          _libroDAO = new LibroDAO_Impl(this);
        }
        return _libroDAO;
      }
    }
  }

  @Override
  public PersonaDAO personaDAO() {
    if (_personaDAO != null) {
      return _personaDAO;
    } else {
      synchronized(this) {
        if(_personaDAO == null) {
          _personaDAO = new PersonaDAO_Impl(this);
        }
        return _personaDAO;
      }
    }
  }

  @Override
  public PrestamoDAO prestamoDAO() {
    if (_prestamoDAO != null) {
      return _prestamoDAO;
    } else {
      synchronized(this) {
        if(_prestamoDAO == null) {
          _prestamoDAO = new PrestamoDAO_Impl(this);
        }
        return _prestamoDAO;
      }
    }
  }
}
