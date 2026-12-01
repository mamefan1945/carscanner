package androidx.room;

import android.database.Cursor;
import androidx.room.migration.Migration;
import androidx.sqlite.db.SimpleSQLiteQuery;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import androidx.sqlite.driver.SupportSQLiteConnection;
import defpackage.im0;
import defpackage.jj1;
import defpackage.ns0;
import defpackage.ps0;
import defpackage.vo;
import defpackage.y23;
import defpackage.z91;
import java.io.IOException;
import java.util.Iterator;
import java.util.List;
import java.util.ListIterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class RoomOpenHelper extends SupportSQLiteOpenHelper.Callback {
    public static final Companion Companion = new Companion(0);
    public DatabaseConfiguration a;
    public final List b;
    public final Delegate c;
    public final String d;
    public final String e;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Delegate {
        public final int version;

        public Delegate(int i) {
            this.version = i;
        }

        public abstract void createAllTables(SupportSQLiteDatabase supportSQLiteDatabase);

        public abstract void dropAllTables(SupportSQLiteDatabase supportSQLiteDatabase);

        public abstract void onCreate(SupportSQLiteDatabase supportSQLiteDatabase);

        public abstract void onOpen(SupportSQLiteDatabase supportSQLiteDatabase);

        public void onPostMigrate(SupportSQLiteDatabase supportSQLiteDatabase) {
            supportSQLiteDatabase.getClass();
        }

        public void onPreMigrate(SupportSQLiteDatabase supportSQLiteDatabase) {
            supportSQLiteDatabase.getClass();
        }

        public ValidationResult onValidateSchema(SupportSQLiteDatabase supportSQLiteDatabase) {
            supportSQLiteDatabase.getClass();
            validateMigration(supportSQLiteDatabase);
            return new ValidationResult(true, null);
        }

        public void validateMigration(SupportSQLiteDatabase supportSQLiteDatabase) {
            supportSQLiteDatabase.getClass();
            throw new UnsupportedOperationException("validateMigration is deprecated");
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class ValidationResult {
        public final String expectedFoundMsg;
        public final boolean isValid;

        public ValidationResult(boolean z, String str) {
            this.isValid = z;
            this.expectedFoundMsg = str;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public RoomOpenHelper(DatabaseConfiguration databaseConfiguration, Delegate delegate, String str, String str2) {
        super(delegate.version);
        databaseConfiguration.getClass();
        delegate.getClass();
        str.getClass();
        str2.getClass();
        this.b = databaseConfiguration.callbacks;
        this.a = databaseConfiguration;
        this.c = delegate;
        this.d = str;
        this.e = str2;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public final void onConfigure(SupportSQLiteDatabase supportSQLiteDatabase) {
        supportSQLiteDatabase.getClass();
        super.onConfigure(supportSQLiteDatabase);
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public void onCreate(SupportSQLiteDatabase supportSQLiteDatabase) throws IOException {
        supportSQLiteDatabase.getClass();
        Companion.getClass();
        Cursor cursorZ = supportSQLiteDatabase.z("SELECT count(*) FROM sqlite_master WHERE name != 'android_metadata'");
        try {
            boolean z = false;
            if (cursorZ.moveToFirst() && cursorZ.getInt(0) == 0) {
                z = true;
            }
            cursorZ.close();
            Delegate delegate = this.c;
            delegate.createAllTables(supportSQLiteDatabase);
            if (!z) {
                ValidationResult validationResultOnValidateSchema = delegate.onValidateSchema(supportSQLiteDatabase);
                if (!validationResultOnValidateSchema.isValid) {
                    jj1.c(validationResultOnValidateSchema.expectedFoundMsg, "Pre-packaged database has an invalid schema: ");
                    return;
                }
            }
            supportSQLiteDatabase.h(RoomMasterTable.CREATE_QUERY);
            supportSQLiteDatabase.h(RoomMasterTable.createInsertQuery(this.d));
            delegate.onCreate(supportSQLiteDatabase);
            List list = this.b;
            if (list != null) {
                Iterator it = list.iterator();
                while (it.hasNext()) {
                    ((RoomDatabase.Callback) it.next()).onCreate(supportSQLiteDatabase);
                }
            }
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                y23.j(cursorZ, th);
                throw th2;
            }
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public final void onDowngrade(SupportSQLiteDatabase supportSQLiteDatabase, int i, int i2) throws IOException {
        supportSQLiteDatabase.getClass();
        onUpgrade(supportSQLiteDatabase, i, i2);
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public final void onOpen(SupportSQLiteDatabase supportSQLiteDatabase) throws IOException {
        supportSQLiteDatabase.getClass();
        super.onOpen(supportSQLiteDatabase);
        Companion.getClass();
        Cursor cursorZ = supportSQLiteDatabase.z("SELECT 1 FROM sqlite_master WHERE type = 'table' AND name='room_master_table'");
        try {
            boolean z = cursorZ.moveToFirst() && cursorZ.getInt(0) != 0;
            cursorZ.close();
            Delegate delegate = this.c;
            String str = this.d;
            if (z) {
                Cursor cursorB = supportSQLiteDatabase.B(new SimpleSQLiteQuery(RoomMasterTable.READ_QUERY));
                try {
                    String string = cursorB.moveToFirst() ? cursorB.getString(0) : null;
                    cursorB.close();
                    if (!im0.c(str, string) && !im0.c(this.e, string)) {
                        jj1.i("Room cannot verify the data integrity. Looks like you've changed schema but forgot to update the version number. You can simply fix this by increasing the version number. Expected identity hash: ", str, ", found: ", string);
                        return;
                    }
                } catch (Throwable th) {
                    try {
                        throw th;
                    } catch (Throwable th2) {
                        y23.j(cursorB, th);
                        throw th2;
                    }
                }
            } else {
                ValidationResult validationResultOnValidateSchema = delegate.onValidateSchema(supportSQLiteDatabase);
                if (!validationResultOnValidateSchema.isValid) {
                    jj1.c(validationResultOnValidateSchema.expectedFoundMsg, "Pre-packaged database has an invalid schema: ");
                    return;
                } else {
                    delegate.onPostMigrate(supportSQLiteDatabase);
                    supportSQLiteDatabase.h(RoomMasterTable.CREATE_QUERY);
                    supportSQLiteDatabase.h(RoomMasterTable.createInsertQuery(str));
                }
            }
            delegate.onOpen(supportSQLiteDatabase);
            List list = this.b;
            if (list != null) {
                Iterator it = list.iterator();
                while (it.hasNext()) {
                    ((RoomDatabase.Callback) it.next()).onOpen(supportSQLiteDatabase);
                }
            }
            this.a = null;
        } catch (Throwable th3) {
            try {
                throw th3;
            } catch (Throwable th4) {
                y23.j(cursorZ, th3);
                throw th4;
            }
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Callback
    public void onUpgrade(SupportSQLiteDatabase supportSQLiteDatabase, int i, int i2) throws IOException {
        List<Migration> listFindMigrationPath;
        supportSQLiteDatabase.getClass();
        DatabaseConfiguration databaseConfiguration = this.a;
        Delegate delegate = this.c;
        if (databaseConfiguration != null && (listFindMigrationPath = databaseConfiguration.migrationContainer.findMigrationPath(i, i2)) != null) {
            delegate.onPreMigrate(supportSQLiteDatabase);
            Iterator<T> it = listFindMigrationPath.iterator();
            while (it.hasNext()) {
                ((Migration) it.next()).migrate(new SupportSQLiteConnection(supportSQLiteDatabase));
            }
            ValidationResult validationResultOnValidateSchema = delegate.onValidateSchema(supportSQLiteDatabase);
            if (!validationResultOnValidateSchema.isValid) {
                jj1.c(validationResultOnValidateSchema.expectedFoundMsg, "Migration didn't properly handle: ");
                return;
            }
            delegate.onPostMigrate(supportSQLiteDatabase);
            supportSQLiteDatabase.h(RoomMasterTable.CREATE_QUERY);
            supportSQLiteDatabase.h(RoomMasterTable.createInsertQuery(this.d));
            return;
        }
        DatabaseConfiguration databaseConfiguration2 = this.a;
        if (databaseConfiguration2 == null || databaseConfiguration2.isMigrationRequired(i, i2)) {
            throw new IllegalStateException("A migration from " + i + " to " + i2 + " was required but not found. Please provide the necessary Migration path via RoomDatabase.Builder.addMigration(Migration ...) or allow for destructive migrations via one of the RoomDatabase.Builder.fallbackToDestructiveMigration* methods.");
        }
        if (databaseConfiguration2.allowDestructiveMigrationForAllTables) {
            Companion.getClass();
            Cursor cursorZ = supportSQLiteDatabase.z("SELECT name, type FROM sqlite_master WHERE type = 'table' OR type = 'view'");
            try {
                ps0 ps0VarF = vo.f();
                while (cursorZ.moveToNext()) {
                    String string = cursorZ.getString(0);
                    string.getClass();
                    if (!string.startsWith("sqlite_") && !string.equals("android_metadata")) {
                        ps0VarF.add(new z91(string, Boolean.valueOf(im0.c(cursorZ.getString(1), "view"))));
                    }
                }
                ps0 ps0VarB = vo.b(ps0VarF);
                cursorZ.close();
                ListIterator listIterator = ps0VarB.listIterator(0);
                while (true) {
                    ns0 ns0Var = (ns0) listIterator;
                    if (!ns0Var.hasNext()) {
                        break;
                    }
                    z91 z91Var = (z91) ns0Var.next();
                    String str = (String) z91Var.a;
                    if (((Boolean) z91Var.b).booleanValue()) {
                        supportSQLiteDatabase.h("DROP VIEW IF EXISTS " + str);
                    } else {
                        supportSQLiteDatabase.h("DROP TABLE IF EXISTS " + str);
                    }
                }
            } catch (Throwable th) {
                try {
                    throw th;
                } catch (Throwable th2) {
                    y23.j(cursorZ, th);
                    throw th2;
                }
            }
        } else {
            delegate.dropAllTables(supportSQLiteDatabase);
        }
        List list = this.b;
        if (list != null) {
            Iterator it2 = list.iterator();
            while (it2.hasNext()) {
                ((RoomDatabase.Callback) it2.next()).onDestructiveMigration(supportSQLiteDatabase);
            }
        }
        delegate.createAllTables(supportSQLiteDatabase);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public RoomOpenHelper(DatabaseConfiguration databaseConfiguration, Delegate delegate, String str) {
        this(databaseConfiguration, delegate, "", str);
        databaseConfiguration.getClass();
        delegate.getClass();
        str.getClass();
    }
}
