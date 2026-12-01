package androidx.room;

import androidx.room.migration.Migration;
import androidx.room.util.MigrationUtil;
import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteDriver;
import androidx.sqlite.SQLiteStatement;
import defpackage.a70;
import defpackage.bz1;
import defpackage.g9;
import defpackage.gw;
import defpackage.im0;
import defpackage.ns0;
import defpackage.ps0;
import defpackage.rl1;
import defpackage.sl1;
import defpackage.vo;
import defpackage.w82;
import defpackage.we;
import defpackage.z91;
import java.nio.channels.FileChannel;
import java.util.Iterator;
import java.util.List;
import java.util.ListIterator;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class BaseRoomConnectionManager {
    public static final int BUSY_TIMEOUT_MS = 3000;
    public static final Companion Companion = new Companion(0);
    public boolean a;
    public boolean b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public final class DriverWrapper implements SQLiteDriver {
        public final SQLiteDriver a;
        public final /* synthetic */ BaseRoomConnectionManager b;

        public DriverWrapper(BaseRoomConnectionManager baseRoomConnectionManager, SQLiteDriver sQLiteDriver) {
            sQLiteDriver.getClass();
            this.b = baseRoomConnectionManager;
            this.a = sQLiteDriver;
        }

        @Override // androidx.sqlite.SQLiteDriver
        public boolean hasConnectionPool() {
            return this.a.hasConnectionPool();
        }

        /* JADX WARN: Code duplicated, block: B:44:0x0070 A[Catch: all -> 0x0071, TRY_ENTER, TryCatch #0 {all -> 0x0071, blocks: (B:44:0x0070, B:47:0x0073, B:48:0x008b), top: B:51:0x006e }] */
        /* JADX WARN: Code duplicated, block: B:47:0x0073 A[Catch: all -> 0x0071, TryCatch #0 {all -> 0x0071, blocks: (B:44:0x0070, B:47:0x0073, B:48:0x008b), top: B:51:0x006e }] */
        /* JADX WARN: Instruction removed from duplicated block: B:47:0x0073, please report this as an issue */
        @Override // androidx.sqlite.SQLiteDriver
        public SQLiteConnection open(String str) {
            FileChannel fileChannel;
            FileChannel fileChannel2;
            str.getClass();
            BaseRoomConnectionManager baseRoomConnectionManager = this.b;
            String strC = baseRoomConnectionManager.c(str);
            byte b = 0;
            a70 a70Var = new a70(strC, (baseRoomConnectionManager.a || baseRoomConnectionManager.b || strC.equals(":memory:")) ? false : true);
            we weVar = new we(baseRoomConnectionManager, this, strC, b);
            ReentrantLock reentrantLock = a70Var.a;
            reentrantLock.lock();
            g9 g9Var = a70Var.b;
            if (g9Var != null) {
                try {
                    g9Var.v();
                } catch (Throwable th) {
                    th = th;
                    try {
                        if (b != 0) {
                            throw th;
                        }
                        throw new IllegalStateException("Unable to open database '" + strC + "'. Was a proper path / name used in Room's database builder?", th);
                    } catch (Throwable th2) {
                        reentrantLock.unlock();
                        throw th2;
                    }
                }
            }
            try {
                try {
                    Object objInvoke = weVar.invoke();
                    if (g9Var != null && (fileChannel2 = (FileChannel) g9Var.c) != null) {
                        try {
                            fileChannel2.close();
                            g9Var.c = null;
                        } catch (Throwable th3) {
                            g9Var.c = null;
                            throw th3;
                        }
                    }
                    reentrantLock.unlock();
                    return (SQLiteConnection) objInvoke;
                } catch (Throwable th4) {
                    if (g9Var != null && (fileChannel = (FileChannel) g9Var.c) != null) {
                        try {
                            fileChannel.close();
                        } finally {
                            g9Var.c = null;
                        }
                    }
                    throw th4;
                }
            } catch (Throwable th5) {
                th = th5;
                b = 1;
                if (b != 0) {
                    throw th;
                }
                throw new IllegalStateException("Unable to open database '" + strC + "'. Was a proper path / name used in Room's database builder?", th);
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final /* synthetic */ class WhenMappings {
        public static final /* synthetic */ int[] $EnumSwitchMapping$0;

        static {
            int[] iArr = new int[RoomDatabase.JournalMode.values().length];
            try {
                iArr[RoomDatabase.JournalMode.TRUNCATE.ordinal()] = 1;
            } catch (NoSuchFieldError unused) {
            }
            try {
                iArr[RoomDatabase.JournalMode.WRITE_AHEAD_LOGGING.ordinal()] = 2;
            } catch (NoSuchFieldError unused2) {
            }
            $EnumSwitchMapping$0 = iArr;
        }
    }

    public static void a(SQLiteConnection sQLiteConnection) throws Exception {
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("PRAGMA busy_timeout");
        try {
            sQLiteStatementPrepare.step();
            long j = sQLiteStatementPrepare.getLong(0);
            gw.b(sQLiteStatementPrepare, null);
            if (j < 3000) {
                SQLite.execSQL(sQLiteConnection, "PRAGMA busy_timeout = 3000");
            }
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                gw.b(sQLiteStatementPrepare, th);
                throw th2;
            }
        }
    }

    public final void b(SQLiteConnection sQLiteConnection) throws Exception {
        Object rl1Var;
        a(sQLiteConnection);
        RoomDatabase.JournalMode journalMode = getConfiguration().journalMode;
        RoomDatabase.JournalMode journalMode2 = RoomDatabase.JournalMode.WRITE_AHEAD_LOGGING;
        if (journalMode == journalMode2) {
            SQLite.execSQL(sQLiteConnection, "PRAGMA journal_mode = WAL");
        } else {
            SQLite.execSQL(sQLiteConnection, "PRAGMA journal_mode = TRUNCATE");
        }
        if (getConfiguration().journalMode == journalMode2) {
            SQLite.execSQL(sQLiteConnection, "PRAGMA synchronous = NORMAL");
        } else {
            SQLite.execSQL(sQLiteConnection, "PRAGMA synchronous = FULL");
        }
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("PRAGMA user_version");
        try {
            sQLiteStatementPrepare.step();
            int i = (int) sQLiteStatementPrepare.getLong(0);
            gw.b(sQLiteStatementPrepare, null);
            if (i != getOpenDelegate().getVersion()) {
                SQLite.execSQL(sQLiteConnection, "BEGIN EXCLUSIVE TRANSACTION");
                try {
                    if (i == 0) {
                        onCreate(sQLiteConnection);
                    } else {
                        onMigrate(sQLiteConnection, i, getOpenDelegate().getVersion());
                    }
                    SQLite.execSQL(sQLiteConnection, "PRAGMA user_version = " + getOpenDelegate().getVersion());
                    rl1Var = w82.INSTANCE;
                } catch (Throwable th) {
                    rl1Var = new rl1(th);
                }
                if (!(rl1Var instanceof rl1)) {
                    SQLite.execSQL(sQLiteConnection, "END TRANSACTION");
                }
                Throwable thA = sl1.a(rl1Var);
                if (thA != null) {
                    SQLite.execSQL(sQLiteConnection, "ROLLBACK TRANSACTION");
                    throw thA;
                }
            }
            onOpen(sQLiteConnection);
        } catch (Throwable th2) {
            try {
                throw th2;
            } catch (Throwable th3) {
                gw.b(sQLiteStatementPrepare, th2);
                throw th3;
            }
        }
    }

    public String c(String str) {
        str.getClass();
        return str;
    }

    public final void d(SQLiteConnection sQLiteConnection) throws Exception {
        SQLite.execSQL(sQLiteConnection, RoomMasterTable.CREATE_QUERY);
        SQLite.execSQL(sQLiteConnection, RoomMasterTable.createInsertQuery(getOpenDelegate().getIdentityHash()));
    }

    public abstract List<RoomDatabase.Callback> getCallbacks();

    public abstract DatabaseConfiguration getConfiguration();

    public final int getMaxNumberOfReaders(RoomDatabase.JournalMode journalMode) {
        journalMode.getClass();
        int i = WhenMappings.$EnumSwitchMapping$0[journalMode.ordinal()];
        if (i == 1) {
            return 1;
        }
        if (i == 2) {
            return 4;
        }
        throw new IllegalStateException(("Can't get max number of reader for journal mode '" + journalMode + '\'').toString());
    }

    public final int getMaxNumberOfWriters(RoomDatabase.JournalMode journalMode) {
        journalMode.getClass();
        int i = WhenMappings.$EnumSwitchMapping$0[journalMode.ordinal()];
        if (i == 1 || i == 2) {
            return 1;
        }
        throw new IllegalStateException(("Can't get max number of writers for journal mode '" + journalMode + '\'').toString());
    }

    public abstract RoomOpenDelegate getOpenDelegate();

    public final void onCreate(SQLiteConnection sQLiteConnection) throws Exception {
        sQLiteConnection.getClass();
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT count(*) FROM sqlite_master WHERE name != 'android_metadata'");
        try {
            boolean z = false;
            if (sQLiteStatementPrepare.step() && sQLiteStatementPrepare.getLong(0) == 0) {
                z = true;
            }
            gw.b(sQLiteStatementPrepare, null);
            getOpenDelegate().createAllTables(sQLiteConnection);
            if (!z) {
                RoomOpenDelegate.ValidationResult validationResultOnValidateSchema = getOpenDelegate().onValidateSchema(sQLiteConnection);
                if (!validationResultOnValidateSchema.isValid) {
                    throw new IllegalStateException(("Pre-packaged database has an invalid schema: " + validationResultOnValidateSchema.expectedFoundMsg).toString());
                }
            }
            d(sQLiteConnection);
            getOpenDelegate().onCreate(sQLiteConnection);
            Iterator<T> it = getCallbacks().iterator();
            while (it.hasNext()) {
                ((RoomDatabase.Callback) it.next()).onCreate(sQLiteConnection);
            }
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                gw.b(sQLiteStatementPrepare, th);
                throw th2;
            }
        }
    }

    public final void onMigrate(SQLiteConnection sQLiteConnection, int i, int i2) throws Exception {
        sQLiteConnection.getClass();
        List listA = MigrationUtil.a(getConfiguration().migrationContainer, i, i2);
        if (listA != null) {
            getOpenDelegate().onPreMigrate(sQLiteConnection);
            Iterator it = listA.iterator();
            while (it.hasNext()) {
                ((Migration) it.next()).migrate(sQLiteConnection);
            }
            RoomOpenDelegate.ValidationResult validationResultOnValidateSchema = getOpenDelegate().onValidateSchema(sQLiteConnection);
            if (validationResultOnValidateSchema.isValid) {
                getOpenDelegate().onPostMigrate(sQLiteConnection);
                d(sQLiteConnection);
                return;
            } else {
                throw new IllegalStateException(("Migration didn't properly handle: " + validationResultOnValidateSchema.expectedFoundMsg).toString());
            }
        }
        if (MigrationUtil.b(getConfiguration(), i, i2)) {
            throw new IllegalStateException(("A migration from " + i + " to " + i2 + " was required but not found. Please provide the necessary Migration path via RoomDatabase.Builder.addMigration(...) or allow for destructive migrations via one of the RoomDatabase.Builder.fallbackToDestructiveMigration* functions.").toString());
        }
        if (getConfiguration().allowDestructiveMigrationForAllTables) {
            SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT name, type FROM sqlite_master WHERE type = 'table' OR type = 'view'");
            try {
                ps0 ps0VarF = vo.f();
                while (sQLiteStatementPrepare.step()) {
                    String text = sQLiteStatementPrepare.getText(0);
                    if (!bz1.t(text, "sqlite_") && !text.equals("android_metadata")) {
                        ps0VarF.add(new z91(text, Boolean.valueOf(im0.c(sQLiteStatementPrepare.getText(1), "view"))));
                    }
                }
                ps0 ps0VarB = vo.b(ps0VarF);
                gw.b(sQLiteStatementPrepare, null);
                ListIterator listIterator = ps0VarB.listIterator(0);
                while (true) {
                    ns0 ns0Var = (ns0) listIterator;
                    if (!ns0Var.hasNext()) {
                        break;
                    }
                    z91 z91Var = (z91) ns0Var.next();
                    String str = (String) z91Var.a;
                    if (((Boolean) z91Var.b).booleanValue()) {
                        SQLite.execSQL(sQLiteConnection, "DROP VIEW IF EXISTS `" + str + '`');
                    } else {
                        SQLite.execSQL(sQLiteConnection, "DROP TABLE IF EXISTS `" + str + '`');
                    }
                }
            } catch (Throwable th) {
                try {
                    throw th;
                } catch (Throwable th2) {
                    gw.b(sQLiteStatementPrepare, th);
                    throw th2;
                }
            }
        } else {
            getOpenDelegate().dropAllTables(sQLiteConnection);
        }
        Iterator<T> it2 = getCallbacks().iterator();
        while (it2.hasNext()) {
            ((RoomDatabase.Callback) it2.next()).onDestructiveMigration(sQLiteConnection);
        }
        getOpenDelegate().createAllTables(sQLiteConnection);
    }

    public final void onOpen(SQLiteConnection sQLiteConnection) throws Exception {
        Object rl1Var;
        sQLiteConnection.getClass();
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'room_master_table'");
        try {
            boolean z = sQLiteStatementPrepare.step() && sQLiteStatementPrepare.getLong(0) != 0;
            gw.b(sQLiteStatementPrepare, null);
            if (z) {
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection.prepare(RoomMasterTable.READ_QUERY);
                try {
                    String text = sQLiteStatementPrepare2.step() ? sQLiteStatementPrepare2.getText(0) : null;
                    gw.b(sQLiteStatementPrepare2, null);
                    if (!im0.c(getOpenDelegate().getIdentityHash(), text) && !im0.c(getOpenDelegate().getLegacyIdentityHash(), text)) {
                        throw new IllegalStateException(("Room cannot verify the data integrity. Looks like you've changed schema but forgot to update the version number. You can simply fix this by increasing the version number. Expected identity hash: " + getOpenDelegate().getIdentityHash() + ", found: " + text).toString());
                    }
                } catch (Throwable th) {
                    try {
                        throw th;
                    } catch (Throwable th2) {
                        gw.b(sQLiteStatementPrepare2, th);
                        throw th2;
                    }
                }
            } else {
                SQLite.execSQL(sQLiteConnection, "BEGIN EXCLUSIVE TRANSACTION");
                try {
                    RoomOpenDelegate.ValidationResult validationResultOnValidateSchema = getOpenDelegate().onValidateSchema(sQLiteConnection);
                    if (!validationResultOnValidateSchema.isValid) {
                        throw new IllegalStateException(("Pre-packaged database has an invalid schema: " + validationResultOnValidateSchema.expectedFoundMsg).toString());
                    }
                    getOpenDelegate().onPostMigrate(sQLiteConnection);
                    d(sQLiteConnection);
                    rl1Var = w82.INSTANCE;
                    if (!(rl1Var instanceof rl1)) {
                        SQLite.execSQL(sQLiteConnection, "END TRANSACTION");
                    }
                    Throwable thA = sl1.a(rl1Var);
                    if (thA != null) {
                        SQLite.execSQL(sQLiteConnection, "ROLLBACK TRANSACTION");
                        throw thA;
                    }
                } catch (Throwable th3) {
                    rl1Var = new rl1(th3);
                }
            }
            getOpenDelegate().onOpen(sQLiteConnection);
            Iterator<T> it = getCallbacks().iterator();
            while (it.hasNext()) {
                ((RoomDatabase.Callback) it.next()).onOpen(sQLiteConnection);
            }
            this.a = true;
        } catch (Throwable th4) {
            try {
                throw th4;
            } catch (Throwable th5) {
                gw.b(sQLiteStatementPrepare, th4);
                throw th5;
            }
        }
    }

    public abstract <R> Object useConnection(boolean z, Function2<? super Transactor, ? super Continuation<? super R>, ? extends Object> function2, Continuation<? super R> continuation);

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }
}
