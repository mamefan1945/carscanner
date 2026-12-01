package defpackage;

import android.content.Context;
import android.database.DatabaseErrorHandler;
import android.database.sqlite.SQLiteDatabase;
import android.database.sqlite.SQLiteException;
import android.database.sqlite.SQLiteOpenHelper;
import android.util.Log;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import androidx.sqlite.util.ProcessLock;
import java.io.File;
import java.util.UUID;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qe0 extends SQLiteOpenHelper {
    public static final oe0 Companion = new oe0();
    public final Context a;
    public final gv0 b;
    public final SupportSQLiteOpenHelper.Callback c;
    public final boolean d;
    public boolean e;
    public final ProcessLock f;
    public boolean g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public qe0(Context context, String str, final gv0 gv0Var, final SupportSQLiteOpenHelper.Callback callback, boolean z) {
        String string;
        super(context, str, null, callback.version, new DatabaseErrorHandler() { // from class: le0
            @Override // android.database.DatabaseErrorHandler
            public final void onCorruption(SQLiteDatabase sQLiteDatabase) {
                oe0 oe0Var = qe0.Companion;
                sQLiteDatabase.getClass();
                oe0Var.getClass();
                gv0 gv0Var2 = gv0Var;
                je0 je0Var = (je0) gv0Var2.b;
                if (je0Var == null || !je0Var.a.equals(sQLiteDatabase)) {
                    je0Var = new je0(sQLiteDatabase);
                    gv0Var2.b = je0Var;
                }
                callback.onCorruption(je0Var);
            }
        });
        context.getClass();
        callback.getClass();
        this.a = context;
        this.b = gv0Var;
        this.c = callback;
        this.d = z;
        if (str == null) {
            string = UUID.randomUUID().toString();
            string.getClass();
        } else {
            string = str;
        }
        this.f = new ProcessLock(string, context.getCacheDir(), false);
    }

    public final SupportSQLiteDatabase a(boolean z) {
        ProcessLock processLock = this.f;
        try {
            processLock.lock((this.g || getDatabaseName() == null) ? false : true);
            this.e = false;
            SQLiteDatabase sQLiteDatabaseI = i(z);
            if (!this.e) {
                return c(sQLiteDatabaseI);
            }
            close();
            return a(z);
        } finally {
            processLock.unlock();
        }
    }

    public final je0 c(SQLiteDatabase sQLiteDatabase) {
        Companion.getClass();
        gv0 gv0Var = this.b;
        je0 je0Var = (je0) gv0Var.b;
        if (je0Var != null && je0Var.a.equals(sQLiteDatabase)) {
            return je0Var;
        }
        je0 je0Var2 = new je0(sQLiteDatabase);
        gv0Var.b = je0Var2;
        return je0Var2;
    }

    @Override // android.database.sqlite.SQLiteOpenHelper, java.lang.AutoCloseable
    public final void close() {
        ProcessLock processLock = this.f;
        try {
            processLock.lock(processLock.a);
            super.close();
            this.b.b = null;
            this.g = false;
        } finally {
            processLock.unlock();
        }
    }

    public final SQLiteDatabase i(boolean z) throws Throwable {
        SQLiteDatabase readableDatabase;
        SQLiteDatabase readableDatabase2;
        File parentFile;
        String databaseName = getDatabaseName();
        boolean z2 = this.g;
        Context context = this.a;
        if (databaseName != null && !z2 && (parentFile = context.getDatabasePath(databaseName).getParentFile()) != null) {
            parentFile.mkdirs();
            if (!parentFile.isDirectory()) {
                Log.w("SupportSQLite", "Invalid database parent file, not a directory: " + parentFile);
            }
        }
        try {
            if (z) {
                SQLiteDatabase writableDatabase = getWritableDatabase();
                writableDatabase.getClass();
                return writableDatabase;
            }
            SQLiteDatabase readableDatabase3 = getReadableDatabase();
            readableDatabase3.getClass();
            return readableDatabase3;
        } catch (Throwable unused) {
            try {
                Thread.sleep(500L);
            } catch (InterruptedException unused2) {
            }
            try {
                if (z) {
                    readableDatabase2 = getWritableDatabase();
                    readableDatabase2.getClass();
                } else {
                    readableDatabase2 = getReadableDatabase();
                    readableDatabase2.getClass();
                }
                return readableDatabase2;
            } catch (Throwable th) {
                th = th;
                if (th instanceof me0) {
                    me0 me0Var = (me0) th;
                    int i = pe0.$EnumSwitchMapping$0[me0Var.a.ordinal()];
                    th = me0Var.b;
                    if (i == 1 || i == 2 || i == 3 || i == 4) {
                        throw th;
                    }
                    if (i != 5) {
                        throw new tp();
                    }
                    if (!(th instanceof SQLiteException)) {
                        throw th;
                    }
                }
                if (!(th instanceof SQLiteException) || databaseName == null || !this.d) {
                    throw th;
                }
                context.deleteDatabase(databaseName);
                try {
                    if (z) {
                        readableDatabase = getWritableDatabase();
                        readableDatabase.getClass();
                    } else {
                        readableDatabase = getReadableDatabase();
                        readableDatabase.getClass();
                    }
                    return readableDatabase;
                } catch (me0 e) {
                    throw e.b;
                }
            }
        }
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    public final void onConfigure(SQLiteDatabase sQLiteDatabase) {
        sQLiteDatabase.getClass();
        boolean z = this.e;
        SupportSQLiteOpenHelper.Callback callback = this.c;
        if (!z && callback.version != sQLiteDatabase.getVersion()) {
            sQLiteDatabase.setMaxSqlCacheSize(1);
        }
        try {
            callback.onConfigure(c(sQLiteDatabase));
        } catch (Throwable th) {
            throw new me0(ne0.ON_CONFIGURE, th);
        }
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    public final void onCreate(SQLiteDatabase sQLiteDatabase) {
        sQLiteDatabase.getClass();
        try {
            this.c.onCreate(c(sQLiteDatabase));
        } catch (Throwable th) {
            throw new me0(ne0.ON_CREATE, th);
        }
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    public final void onDowngrade(SQLiteDatabase sQLiteDatabase, int i, int i2) {
        sQLiteDatabase.getClass();
        this.e = true;
        try {
            this.c.onDowngrade(c(sQLiteDatabase), i, i2);
        } catch (Throwable th) {
            throw new me0(ne0.ON_DOWNGRADE, th);
        }
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    public final void onOpen(SQLiteDatabase sQLiteDatabase) {
        sQLiteDatabase.getClass();
        if (!this.e) {
            try {
                this.c.onOpen(c(sQLiteDatabase));
            } catch (Throwable th) {
                throw new me0(ne0.ON_OPEN, th);
            }
        }
        this.g = true;
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    public final void onUpgrade(SQLiteDatabase sQLiteDatabase, int i, int i2) {
        sQLiteDatabase.getClass();
        this.e = true;
        try {
            this.c.onUpgrade(c(sQLiteDatabase), i, i2);
        } catch (Throwable th) {
            throw new me0(ne0.ON_UPGRADE, th);
        }
    }
}
