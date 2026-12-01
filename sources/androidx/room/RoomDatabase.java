package androidx.room;

import android.app.ActivityManager;
import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.os.CancellationSignal;
import android.os.Looper;
import android.util.Log;
import androidx.arch.core.executor.ArchTaskExecutor;
import androidx.room.coroutines.RunBlockingUninterruptible_androidKt;
import androidx.room.migration.AutoMigrationSpec;
import androidx.room.migration.Migration;
import androidx.room.util.DBUtil;
import androidx.room.util.KClassUtil;
import androidx.room.util.MigrationUtil;
import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteDriver;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SimpleSQLiteQuery;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import androidx.sqlite.db.SupportSQLiteQuery;
import androidx.sqlite.db.SupportSQLiteStatement;
import androidx.sqlite.db.framework.FrameworkSQLiteOpenHelperFactory;
import androidx.sqlite.driver.SupportSQLiteConnection;
import defpackage.ao;
import defpackage.at;
import defpackage.b50;
import defpackage.bz1;
import defpackage.d72;
import defpackage.dm1;
import defpackage.ec;
import defpackage.f70;
import defpackage.f71;
import defpackage.f8;
import defpackage.fm1;
import defpackage.fn0;
import defpackage.g60;
import defpackage.gw;
import defpackage.h42;
import defpackage.im0;
import defpackage.jj1;
import defpackage.kc1;
import defpackage.lc1;
import defpackage.ln;
import defpackage.lz1;
import defpackage.mm1;
import defpackage.my1;
import defpackage.o81;
import defpackage.ob;
import defpackage.oc;
import defpackage.pc;
import defpackage.pj1;
import defpackage.pt;
import defpackage.qs;
import defpackage.rm0;
import defpackage.s52;
import defpackage.sm0;
import defpackage.tz;
import defpackage.uo;
import defpackage.wo;
import defpackage.wv0;
import defpackage.xx;
import defpackage.y23;
import defpackage.y40;
import defpackage.ye1;
import defpackage.z40;
import java.io.File;
import java.io.InputStream;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.TreeMap;
import java.util.concurrent.Callable;
import java.util.concurrent.Executor;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.enums.EnumEntries;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function2;
import kotlin.reflect.KClass;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class RoomDatabase {
    public static final Companion Companion = new Companion(0);
    public static final int MAX_BIND_PARAMETER_CNT = 999;
    public DatabaseConfiguration a;
    public qs b;
    public CoroutineContext c;
    public Executor d;
    public f8 e;
    public r f;
    public InvalidationTracker g;
    public boolean i;
    public ec j;
    protected List<? extends Callback> mCallbacks;
    protected volatile SupportSQLiteDatabase mDatabase;
    public final ao h = new ao(new sm0(0, this, RoomDatabase.class, "onClosed", "onClosed()V", 0, 1));
    public final ThreadLocal k = new ThreadLocal();
    public final LinkedHashMap l = new LinkedHashMap();
    public boolean m = true;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class JournalMode {
        public static final JournalMode AUTOMATIC;
        public static final JournalMode TRUNCATE;
        public static final JournalMode WRITE_AHEAD_LOGGING;
        public static final /* synthetic */ JournalMode[] a;
        public static final /* synthetic */ g60 b;

        static {
            JournalMode journalMode = new JournalMode("AUTOMATIC", 0);
            AUTOMATIC = journalMode;
            JournalMode journalMode2 = new JournalMode("TRUNCATE", 1);
            TRUNCATE = journalMode2;
            JournalMode journalMode3 = new JournalMode("WRITE_AHEAD_LOGGING", 2);
            WRITE_AHEAD_LOGGING = journalMode3;
            JournalMode[] journalModeArr = {journalMode, journalMode2, journalMode3};
            a = journalModeArr;
            b = new g60(journalModeArr);
        }

        public static EnumEntries<JournalMode> getEntries() {
            return b;
        }

        public static JournalMode valueOf(String str) {
            return (JournalMode) Enum.valueOf(JournalMode.class, str);
        }

        public static JournalMode[] values() {
            return (JournalMode[]) a.clone();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class PrepackagedDatabaseCallback {
        public void onOpenPrepackagedDatabase(SupportSQLiteDatabase supportSQLiteDatabase) {
            supportSQLiteDatabase.getClass();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface QueryCallback {
        void a();
    }

    private final <T> T runInTransaction(Function0<? extends T> function0) {
        if (!inCompatibilityMode()) {
            return (T) DBUtil.performBlocking(this, false, true, new defpackage.i(function0, (byte) 10));
        }
        beginTransaction();
        try {
            T tInvoke = function0.invoke();
            setTransactionSuccessful();
            return tInvoke;
        } finally {
            endTransaction();
        }
    }

    public final boolean a() {
        ec ecVar = this.j;
        if (ecVar != null) {
            SupportSQLiteDatabase supportSQLiteDatabase = ecVar.h;
            if (supportSQLiteDatabase != null) {
                return supportSQLiteDatabase.isOpen();
            }
            return false;
        }
        r rVar = this.f;
        if (rVar == null) {
            im0.v("connectionManager");
            throw null;
        }
        SupportSQLiteDatabase supportSQLiteDatabase2 = rVar.h;
        if (supportSQLiteDatabase2 != null) {
            return supportSQLiteDatabase2.isOpen();
        }
        return false;
    }

    public void assertNotMainThread() {
        if (this.i) {
            return;
        }
        if (Looper.getMainLooper().getThread() == Thread.currentThread()) {
            my1.k("Cannot access database on the main thread since it may potentially lock the UI for a long period of time.");
        }
    }

    public void assertNotSuspendingTransaction() {
        if (!inCompatibilityMode() || inTransaction()) {
            return;
        }
        CoroutineContext coroutineContext = (CoroutineContext) this.k.get();
        if ((coroutineContext != null ? (h42) coroutineContext.get(h42.Key) : null) == null) {
            return;
        }
        my1.k("Cannot access database on a different coroutine context inherited from a suspending transaction.");
    }

    public void beginTransaction() {
        assertNotMainThread();
        assertNotMainThread();
        SupportSQLiteDatabase supportSQLiteDatabaseY = getOpenHelper().y();
        if (!supportSQLiteDatabaseY.inTransaction()) {
            InvalidationTracker invalidationTracker = getInvalidationTracker();
            invalidationTracker.getClass();
            RunBlockingUninterruptible_androidKt.a(new rm0(invalidationTracker, null, (byte) 1));
        }
        if (supportSQLiteDatabaseY.C()) {
            supportSQLiteDatabaseY.v();
        } else {
            supportSQLiteDatabaseY.d();
        }
    }

    public abstract void clearAllTables();

    public void close() throws Exception {
        ao aoVar = this.h;
        synchronized (aoVar) {
            if (((AtomicBoolean) aoVar.d).compareAndSet(false, true)) {
                while (((AtomicInteger) aoVar.c).get() != 0) {
                }
                ((sm0) aoVar.b).invoke();
            }
        }
    }

    public SupportSQLiteStatement compileStatement(String str) {
        str.getClass();
        assertNotMainThread();
        assertNotSuspendingTransaction();
        return getOpenHelper().y().k(str);
    }

    public List<Migration> createAutoMigrations(Map<KClass<? extends AutoMigrationSpec>, ? extends AutoMigrationSpec> map) {
        map.getClass();
        LinkedHashMap linkedHashMap = new LinkedHashMap(wv0.B(map.size()));
        Iterator<T> it = map.entrySet().iterator();
        while (it.hasNext()) {
            Map.Entry entry = (Map.Entry) it.next();
            linkedHashMap.put(d72.j((KClass) entry.getKey()), entry.getValue());
        }
        return getAutoMigrations(linkedHashMap);
    }

    public abstract InvalidationTracker createInvalidationTracker();

    public RoomOpenDelegateMarker createOpenDelegate() {
        throw new f71(0);
    }

    public SupportSQLiteOpenHelper createOpenHelper(DatabaseConfiguration databaseConfiguration) {
        databaseConfiguration.getClass();
        throw new f71(0);
    }

    public void endTransaction() {
        getOpenHelper().y().A();
        if (inTransaction()) {
            return;
        }
        getInvalidationTracker().refreshVersionsAsync();
    }

    public List<Migration> getAutoMigrations(Map<Class<? extends AutoMigrationSpec>, AutoMigrationSpec> map) {
        map.getClass();
        return y40.INSTANCE;
    }

    public final CoroutineScope getCoroutineScope() {
        qs qsVar = this.b;
        if (qsVar != null) {
            return qsVar;
        }
        im0.v("coroutineScope");
        throw null;
    }

    public final SQLiteDriver getDriver() {
        DatabaseConfiguration databaseConfiguration = this.a;
        if (databaseConfiguration == null) {
            im0.v("configuration");
            throw null;
        }
        SQLiteDriver sQLiteDriver = databaseConfiguration.sqliteDriver;
        if (sQLiteDriver != null) {
            return sQLiteDriver;
        }
        my1.k("No SQLiteDriver was configured with Room.");
        return null;
    }

    public InvalidationTracker getInvalidationTracker() {
        InvalidationTracker invalidationTracker = this.g;
        if (invalidationTracker != null) {
            return invalidationTracker;
        }
        im0.v("internalTracker");
        throw null;
    }

    public SupportSQLiteOpenHelper getOpenHelper() {
        r rVar = this.f;
        if (rVar == null) {
            im0.v("connectionManager");
            throw null;
        }
        SupportSQLiteOpenHelper supportSQLiteOpenHelper = rVar.g;
        if (supportSQLiteOpenHelper != null) {
            return supportSQLiteOpenHelper;
        }
        my1.k("Cannot return a SupportSQLiteOpenHelper since no SupportSQLiteOpenHelper.Factory was configured with Room.");
        return null;
    }

    public final String getPath() {
        DatabaseConfiguration databaseConfiguration = this.a;
        if (databaseConfiguration == null) {
            im0.v("configuration");
            throw null;
        }
        String str = databaseConfiguration.name;
        if (str == null) {
            return null;
        }
        if (databaseConfiguration != null) {
            return databaseConfiguration.context.getDatabasePath(str).getPath();
        }
        im0.v("configuration");
        throw null;
    }

    public final CoroutineContext getQueryContext() {
        qs qsVar = this.b;
        if (qsVar != null) {
            return qsVar.b;
        }
        im0.v("coroutineScope");
        throw null;
    }

    public Executor getQueryExecutor() {
        Executor executor = this.d;
        if (executor != null) {
            return executor;
        }
        im0.v("internalQueryExecutor");
        throw null;
    }

    public Set<KClass<? extends AutoMigrationSpec>> getRequiredAutoMigrationSpecClasses() {
        Set<Class<? extends AutoMigrationSpec>> requiredAutoMigrationSpecs = getRequiredAutoMigrationSpecs();
        ArrayList arrayList = new ArrayList(wo.z(requiredAutoMigrationSpecs, 10));
        Iterator<T> it = requiredAutoMigrationSpecs.iterator();
        while (it.hasNext()) {
            Class cls = (Class) it.next();
            cls.getClass();
            arrayList.add(pj1.a(cls));
        }
        return uo.a0(arrayList);
    }

    public Set<Class<? extends AutoMigrationSpec>> getRequiredAutoMigrationSpecs() {
        return b50.INSTANCE;
    }

    public Map<KClass<?>, List<KClass<?>>> getRequiredTypeConverterClasses() {
        Set<Map.Entry<Class<?>, List<Class<?>>>> setEntrySet = getRequiredTypeConverters().entrySet();
        int iB = wv0.B(wo.z(setEntrySet, 10));
        if (iB < 16) {
            iB = 16;
        }
        LinkedHashMap linkedHashMap = new LinkedHashMap(iB);
        Iterator<T> it = setEntrySet.iterator();
        while (it.hasNext()) {
            Map.Entry entry = (Map.Entry) it.next();
            Class cls = (Class) entry.getKey();
            List<Class> list = (List) entry.getValue();
            cls.getClass();
            ln lnVarA = pj1.a(cls);
            ArrayList arrayList = new ArrayList(wo.z(list, 10));
            for (Class cls2 : list) {
                cls2.getClass();
                arrayList.add(pj1.a(cls2));
            }
            linkedHashMap.put(lnVarA, arrayList);
        }
        return linkedHashMap;
    }

    public Map<Class<?>, List<Class<?>>> getRequiredTypeConverters() {
        z40 z40Var = z40.INSTANCE;
        z40Var.getClass();
        return z40Var;
    }

    public final ThreadLocal<CoroutineContext> getSuspendingTransactionContext() {
        return this.k;
    }

    public Executor getTransactionExecutor() {
        f8 f8Var = this.e;
        if (f8Var != null) {
            return f8Var;
        }
        im0.v("internalTransactionExecutor");
        throw null;
    }

    public <T> T getTypeConverter(Class<T> cls) {
        cls.getClass();
        return (T) this.l.get(pj1.a(cls));
    }

    public final boolean inCompatibilityMode() {
        r rVar = this.f;
        if (rVar != null) {
            return rVar.g != null;
        }
        im0.v("connectionManager");
        throw null;
    }

    public boolean inTransaction() {
        return a() && getOpenHelper().y().inTransaction();
    }

    public void init(DatabaseConfiguration databaseConfiguration) {
        RoomOpenDelegate roomOpenDelegate;
        RoomDatabase roomDatabase;
        r rVar;
        Executor tzVar;
        CoroutineContext coroutineContextPlus;
        databaseConfiguration.getClass();
        this.a = databaseConfiguration;
        this.m = databaseConfiguration.b;
        try {
            RoomOpenDelegateMarker roomOpenDelegateMarkerCreateOpenDelegate = createOpenDelegate();
            roomOpenDelegateMarkerCreateOpenDelegate.getClass();
            roomOpenDelegate = (RoomOpenDelegate) roomOpenDelegateMarkerCreateOpenDelegate;
        } catch (f71 unused) {
            roomOpenDelegate = null;
        }
        if (roomOpenDelegate == null) {
            rVar = new r(databaseConfiguration, new defpackage.i(this, (byte) 9), new dm1(2, this, mm1.class, "compatTransactionCoroutineExecute", "compatTransactionCoroutineExecute(Landroidx/room/RoomDatabase;Lkotlin/jvm/functions/Function1;Lkotlin/coroutines/Continuation;)Ljava/lang/Object;", 1, (byte) 0));
            roomDatabase = this;
        } else {
            roomDatabase = this;
            rVar = new r(databaseConfiguration, roomOpenDelegate, new dm1(2, roomDatabase, mm1.class, "compatTransactionCoroutineExecute", "compatTransactionCoroutineExecute(Landroidx/room/RoomDatabase;Lkotlin/jvm/functions/Function1;Lkotlin/coroutines/Continuation;)Ljava/lang/Object;", 1, (byte) 1));
        }
        roomDatabase.f = rVar;
        roomDatabase.g = roomDatabase.createInvalidationTracker();
        RoomDatabaseKt.validateAutoMigrations(this, databaseConfiguration);
        RoomDatabaseKt.validateTypeConverters(this, databaseConfiguration);
        CoroutineContext coroutineContext = databaseConfiguration.queryCoroutineContext;
        if (coroutineContext != null) {
            kotlin.coroutines.g gVar = coroutineContext.get(kotlin.coroutines.e.Key);
            gVar.getClass();
            at atVar = (at) gVar;
            f70 f70Var = atVar instanceof f70 ? (f70) atVar : null;
            if (f70Var == null || (tzVar = f70Var.I()) == null) {
                tzVar = new tz(atVar);
            }
            roomDatabase.d = tzVar;
            roomDatabase.e = new f8(tzVar);
            roomDatabase.b = pt.a(databaseConfiguration.queryCoroutineContext.plus(new lz1((fn0) databaseConfiguration.queryCoroutineContext.get(fn0.Key))));
            boolean zInCompatibilityMode = roomDatabase.inCompatibilityMode();
            qs qsVar = roomDatabase.b;
            if (zInCompatibilityMode) {
                if (qsVar == null) {
                    im0.v("coroutineScope");
                    throw null;
                }
                coroutineContextPlus = qsVar.b.plus(atVar.H(1));
            } else {
                if (qsVar == null) {
                    im0.v("coroutineScope");
                    throw null;
                }
                coroutineContextPlus = qsVar.b;
            }
            roomDatabase.c = coroutineContextPlus;
        } else {
            roomDatabase.d = databaseConfiguration.queryExecutor;
            roomDatabase.e = new f8(databaseConfiguration.transactionExecutor);
            Executor executor = roomDatabase.d;
            if (executor == null) {
                im0.v("internalQueryExecutor");
                throw null;
            }
            qs qsVarA = pt.a(kotlin.coroutines.f.d(y23.k(executor), new lz1(null)));
            roomDatabase.b = qsVarA;
            CoroutineContext coroutineContext2 = qsVarA.b;
            f8 f8Var = roomDatabase.e;
            if (f8Var == null) {
                im0.v("internalTransactionExecutor");
                throw null;
            }
            roomDatabase.c = coroutineContext2.plus(y23.k(f8Var));
        }
        roomDatabase.i = databaseConfiguration.allowMainThreadQueries;
        r rVar2 = roomDatabase.f;
        if (rVar2 == null) {
            im0.v("connectionManager");
            throw null;
        }
        SupportSQLiteOpenHelper supportSQLiteOpenHelperA = rVar2.g;
        if (supportSQLiteOpenHelperA != null) {
            while (!(supportSQLiteOpenHelperA instanceof kc1)) {
                if (!(supportSQLiteOpenHelperA instanceof xx)) {
                    supportSQLiteOpenHelperA = null;
                    break;
                }
                supportSQLiteOpenHelperA = ((xx) supportSQLiteOpenHelperA).a();
            }
        } else {
            supportSQLiteOpenHelperA = null;
            break;
        }
        kc1 kc1Var = (kc1) supportSQLiteOpenHelperA;
        if (kc1Var != null) {
            kc1Var.g = databaseConfiguration;
        }
        r rVar3 = roomDatabase.f;
        if (rVar3 == null) {
            im0.v("connectionManager");
            throw null;
        }
        SupportSQLiteOpenHelper supportSQLiteOpenHelperA2 = rVar3.g;
        if (supportSQLiteOpenHelperA2 != null) {
            while (!(supportSQLiteOpenHelperA2 instanceof oc)) {
                if (!(supportSQLiteOpenHelperA2 instanceof xx)) {
                    supportSQLiteOpenHelperA2 = null;
                    break;
                }
                supportSQLiteOpenHelperA2 = ((xx) supportSQLiteOpenHelperA2).a();
            }
        } else {
            supportSQLiteOpenHelperA2 = null;
            break;
        }
        oc ocVar = (oc) supportSQLiteOpenHelperA2;
        if (ocVar != null) {
            ec ecVar = ocVar.b;
            roomDatabase.j = ecVar;
            qs qsVar2 = roomDatabase.b;
            if (qsVar2 == null) {
                im0.v("coroutineScope");
                throw null;
            }
            ecVar.b = qsVar2;
            InvalidationTracker invalidationTracker = roomDatabase.getInvalidationTracker();
            invalidationTracker.getClass();
            invalidationTracker.f = ecVar;
            ecVar.c = new sm0(0, invalidationTracker, InvalidationTracker.class, "onAutoCloseCallback", "onAutoCloseCallback()V", 0, (byte) 0);
        }
        if (databaseConfiguration.multiInstanceInvalidationServiceIntent != null) {
            if (databaseConfiguration.name == null) {
                jj1.h("Required value was null.");
                return;
            }
            InvalidationTracker invalidationTracker2 = roomDatabase.getInvalidationTracker();
            Context context = databaseConfiguration.context;
            String str = databaseConfiguration.name;
            Intent intent = databaseConfiguration.multiInstanceInvalidationServiceIntent;
            invalidationTracker2.getClass();
            context.getClass();
            str.getClass();
            intent.getClass();
            invalidationTracker2.j = intent;
            invalidationTracker2.k = new m(context, str, invalidationTracker2);
        }
    }

    public final void internalInitInvalidationTracker(SQLiteConnection sQLiteConnection) throws Exception {
        sQLiteConnection.getClass();
        InvalidationTracker invalidationTracker = getInvalidationTracker();
        invalidationTracker.getClass();
        s52 s52Var = invalidationTracker.c;
        s52Var.getClass();
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("PRAGMA query_only");
        try {
            sQLiteStatementPrepare.step();
            boolean zS = sQLiteStatementPrepare.s();
            gw.b(sQLiteStatementPrepare, null);
            if (!zS) {
                SQLite.execSQL(sQLiteConnection, "PRAGMA temp_store = MEMORY");
                SQLite.execSQL(sQLiteConnection, "PRAGMA recursive_triggers = 1");
                SQLite.execSQL(sQLiteConnection, "DROP TABLE IF EXISTS room_table_modification_log");
                if (s52Var.d) {
                    SQLite.execSQL(sQLiteConnection, "CREATE TEMP TABLE IF NOT EXISTS room_table_modification_log (table_id INTEGER PRIMARY KEY, invalidated INTEGER NOT NULL DEFAULT 0)");
                } else {
                    SQLite.execSQL(sQLiteConnection, bz1.s("CREATE TEMP TABLE IF NOT EXISTS room_table_modification_log (table_id INTEGER PRIMARY KEY, invalidated INTEGER NOT NULL DEFAULT 0)", "TEMP", ""));
                }
                o81 o81Var = s52Var.h;
                ReentrantLock reentrantLock = o81Var.a;
                reentrantLock.lock();
                try {
                    o81Var.d = true;
                    reentrantLock.unlock();
                } catch (Throwable th) {
                    reentrantLock.unlock();
                    throw th;
                }
            }
            synchronized (invalidationTracker.l) {
                m mVar = invalidationTracker.k;
                if (mVar != null) {
                    Intent intent = invalidationTracker.j;
                    if (intent == null) {
                        throw new IllegalStateException("Required value was null.");
                    }
                    if (mVar.e.compareAndSet(true, false)) {
                        mVar.c.bindService(intent, mVar.k, 1);
                        InvalidationTracker invalidationTracker2 = mVar.b;
                        k kVar = mVar.i;
                        kVar.getClass();
                        invalidationTracker2.a(kVar);
                    }
                }
            }
        } catch (Throwable th2) {
            try {
                throw th2;
            } catch (Throwable th3) {
                gw.b(sQLiteStatementPrepare, th2);
                throw th3;
            }
        }
    }

    public boolean isOpen() {
        ec ecVar = this.j;
        if (ecVar != null) {
            return !ecVar.i;
        }
        r rVar = this.f;
        if (rVar == null) {
            im0.v("connectionManager");
            throw null;
        }
        SupportSQLiteDatabase supportSQLiteDatabase = rVar.h;
        if (supportSQLiteDatabase != null) {
            return supportSQLiteDatabase.isOpen();
        }
        return false;
    }

    public final void performClear(boolean z, String... strArr) {
        strArr.getClass();
        assertNotMainThread();
        assertNotSuspendingTransaction();
        RunBlockingUninterruptible_androidKt.a(new fm1(this, z, strArr, null));
    }

    public Cursor query(SupportSQLiteQuery supportSQLiteQuery, CancellationSignal cancellationSignal) {
        supportSQLiteQuery.getClass();
        assertNotMainThread();
        assertNotSuspendingTransaction();
        return cancellationSignal != null ? getOpenHelper().y().o(supportSQLiteQuery, cancellationSignal) : getOpenHelper().y().B(supportSQLiteQuery);
    }

    public void setTransactionSuccessful() {
        getOpenHelper().y().u();
    }

    public final <R> Object useConnection(boolean z, Function2<? super Transactor, ? super Continuation<? super R>, ? extends Object> function2, Continuation<? super R> continuation) {
        r rVar = this.f;
        if (rVar != null) {
            return rVar.f.p(z, function2, continuation);
        }
        im0.v("connectionManager");
        throw null;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder<T extends RoomDatabase> {
        public Callable A;
        public SQLiteDriver B;
        public CoroutineContext C;
        public final ln a;
        public final Context b;
        public final String c;
        public PrepackagedDatabaseCallback e;
        public QueryCallback f;
        public Executor g;
        public CoroutineContext h;
        public Executor j;
        public Executor k;
        public SupportSQLiteOpenHelper.Factory l;
        public boolean m;
        public Intent o;
        public TimeUnit q;
        public boolean w;
        public boolean x;
        public String y;
        public File z;
        public final ArrayList d = new ArrayList();
        public final ArrayList i = new ArrayList();
        public JournalMode n = JournalMode.AUTOMATIC;
        public long p = -1;
        public final MigrationContainer r = new MigrationContainer();
        public final LinkedHashSet s = new LinkedHashSet();
        public final LinkedHashSet t = new LinkedHashSet();
        public final ArrayList u = new ArrayList();
        public boolean v = true;
        public boolean D = true;

        public Builder(Context context, Class cls, String str) {
            this.a = pj1.a(cls);
            this.b = context;
            this.c = str;
        }

        public Builder<T> addAutoMigrationSpec(AutoMigrationSpec autoMigrationSpec) {
            autoMigrationSpec.getClass();
            this.u.add(autoMigrationSpec);
            return this;
        }

        public Builder<T> addCallback(Callback callback) {
            callback.getClass();
            this.d.add(callback);
            return this;
        }

        public Builder<T> addMigrations(Migration... migrationArr) {
            migrationArr.getClass();
            for (Migration migration : migrationArr) {
                Integer numValueOf = Integer.valueOf(migration.startVersion);
                LinkedHashSet linkedHashSet = this.t;
                linkedHashSet.add(numValueOf);
                linkedHashSet.add(Integer.valueOf(migration.endVersion));
            }
            this.r.addMigrations((Migration[]) Arrays.copyOf(migrationArr, migrationArr.length));
            return this;
        }

        public Builder<T> addTypeConverter(Object obj) {
            obj.getClass();
            this.i.add(obj);
            return this;
        }

        public Builder<T> allowMainThreadQueries() {
            this.m = true;
            return this;
        }

        public T build() {
            SupportSQLiteOpenHelper.Factory ye1Var;
            CoroutineContext coroutineContextK;
            Executor executor = this.j;
            if (executor == null && this.k == null) {
                Executor iOThreadExecutor = ArchTaskExecutor.getIOThreadExecutor();
                this.k = iOThreadExecutor;
                this.j = iOThreadExecutor;
            } else if (executor != null && this.k == null) {
                this.k = executor;
            } else if (executor == null) {
                this.j = this.k;
            }
            LinkedHashSet linkedHashSet = this.t;
            LinkedHashSet linkedHashSet2 = this.s;
            RoomDatabaseKt.validateMigrationsNotRequired(linkedHashSet, linkedHashSet2);
            SQLiteDriver sQLiteDriver = this.B;
            if (sQLiteDriver == null && this.l == null) {
                ye1Var = new FrameworkSQLiteOpenHelperFactory();
            } else {
                SupportSQLiteOpenHelper.Factory factory = this.l;
                if (sQLiteDriver == null) {
                    ye1Var = factory;
                } else {
                    if (factory != null) {
                        jj1.h("A RoomDatabase cannot be configured with both a SQLiteDriver and a SupportOpenHelper.Factory.");
                        return null;
                    }
                    ye1Var = null;
                }
            }
            long j = this.p;
            boolean z = j > 0;
            boolean z2 = (this.y == null && this.z == null && this.A == null) ? false : true;
            boolean z3 = this.f != null;
            if (ye1Var != null) {
                String str = this.c;
                if (z) {
                    if (str == null) {
                        jj1.h("Cannot create auto-closing database for an in-memory database.");
                        return null;
                    }
                    TimeUnit timeUnit = this.q;
                    if (timeUnit == null) {
                        jj1.h("Required value was null.");
                        return null;
                    }
                    ye1Var = new pc(ye1Var, new ec(j, timeUnit));
                }
                if (z2) {
                    if (str == null) {
                        jj1.h("Cannot create from asset or file for an in-memory database.");
                        return null;
                    }
                    String str2 = this.y;
                    int i = str2 == null ? 0 : 1;
                    File file = this.z;
                    int i2 = file == null ? 0 : 1;
                    Callable callable = this.A;
                    if (i + i2 + (callable != null ? 1 : 0) != 1) {
                        jj1.h("More than one of createFromAsset(), createFromInputStream(), and createFromFile() were called on this Builder, but the database can only be created using one of the three configurations.");
                        return null;
                    }
                    ye1Var = new lc1(str2, file, callable, ye1Var);
                }
                if (z3) {
                    Executor executor2 = this.g;
                    if (executor2 != null) {
                        coroutineContextK = y23.k(executor2);
                    } else {
                        coroutineContextK = this.h;
                        if (coroutineContextK == null) {
                            jj1.h("Required value was null.");
                            return null;
                        }
                    }
                    qs qsVarA = pt.a(coroutineContextK);
                    QueryCallback queryCallback = this.f;
                    if (queryCallback == null) {
                        jj1.h("Required value was null.");
                        return null;
                    }
                    ye1Var = new ye1(ye1Var, qsVarA, queryCallback);
                }
            } else {
                ye1Var = null;
            }
            if (ye1Var == null) {
                if (z) {
                    jj1.h("Auto Closing Database is not supported when an SQLiteDriver is configured.");
                    return null;
                }
                if (z2) {
                    jj1.h("Pre-Package Database is not supported when an SQLiteDriver is configured.");
                    return null;
                }
                if (z3) {
                    jj1.h("Query Callback is not supported when an SQLiteDriver is configured.");
                    return null;
                }
            }
            boolean z4 = this.m;
            JournalMode journalMode = this.n;
            journalMode.getClass();
            JournalMode journalMode2 = JournalMode.AUTOMATIC;
            Context context = this.b;
            if (journalMode == journalMode2) {
                Object systemService = context.getSystemService("activity");
                ActivityManager activityManager = systemService instanceof ActivityManager ? (ActivityManager) systemService : null;
                journalMode = (activityManager == null || activityManager.isLowRamDevice()) ? JournalMode.TRUNCATE : JournalMode.WRITE_AHEAD_LOGGING;
            }
            JournalMode journalMode3 = journalMode;
            Executor executor3 = this.j;
            if (executor3 == null) {
                jj1.h("Required value was null.");
                return null;
            }
            Executor executor4 = this.k;
            if (executor4 == null) {
                jj1.h("Required value was null.");
                return null;
            }
            DatabaseConfiguration databaseConfiguration = new DatabaseConfiguration(context, this.c, ye1Var, this.r, this.d, z4, journalMode3, executor3, executor4, this.o, this.v, this.w, linkedHashSet2, this.y, this.z, this.A, this.e, this.i, this.u, this.x, this.B, this.C);
            databaseConfiguration.b = this.D;
            T t = (T) KClassUtil.findAndInstantiateDatabaseImpl(d72.j(this.a), "_Impl");
            t.init(databaseConfiguration);
            return t;
        }

        public Builder<T> createFromAsset(String str, PrepackagedDatabaseCallback prepackagedDatabaseCallback) {
            str.getClass();
            prepackagedDatabaseCallback.getClass();
            this.e = prepackagedDatabaseCallback;
            this.y = str;
            return this;
        }

        public Builder<T> createFromFile(File file, PrepackagedDatabaseCallback prepackagedDatabaseCallback) {
            file.getClass();
            prepackagedDatabaseCallback.getClass();
            this.e = prepackagedDatabaseCallback;
            this.z = file;
            return this;
        }

        public Builder<T> createFromInputStream(Callable<InputStream> callable, PrepackagedDatabaseCallback prepackagedDatabaseCallback) {
            callable.getClass();
            prepackagedDatabaseCallback.getClass();
            this.e = prepackagedDatabaseCallback;
            this.A = callable;
            return this;
        }

        public Builder<T> enableMultiInstanceInvalidation() {
            this.o = this.c != null ? new Intent(this.b, (Class<?>) MultiInstanceInvalidationService.class) : null;
            return this;
        }

        public final Builder<T> fallbackToDestructiveMigration(boolean z) {
            this.v = false;
            this.w = true;
            this.x = z;
            return this;
        }

        public Builder<T> fallbackToDestructiveMigrationFrom(boolean z, int... iArr) {
            iArr.getClass();
            for (int i : iArr) {
                this.s.add(Integer.valueOf(i));
            }
            this.x = z;
            return this;
        }

        public final Builder<T> fallbackToDestructiveMigrationOnDowngrade(boolean z) {
            this.v = true;
            this.w = true;
            this.x = z;
            return this;
        }

        public Builder<T> openHelperFactory(SupportSQLiteOpenHelper.Factory factory) {
            this.l = factory;
            return this;
        }

        public Builder<T> setAutoCloseTimeout(long j, TimeUnit timeUnit) {
            timeUnit.getClass();
            if (j < 0) {
                jj1.h("autoCloseTimeout must be >= 0");
                return null;
            }
            this.p = j;
            this.q = timeUnit;
            return this;
        }

        public final Builder<T> setDriver(SQLiteDriver sQLiteDriver) {
            sQLiteDriver.getClass();
            this.B = sQLiteDriver;
            return this;
        }

        public final Builder<T> setInMemoryTrackingMode(boolean z) {
            this.D = z;
            return this;
        }

        public Builder<T> setJournalMode(JournalMode journalMode) {
            journalMode.getClass();
            this.n = journalMode;
            return this;
        }

        public Builder<T> setMultiInstanceInvalidationServiceIntent(Intent intent) {
            intent.getClass();
            if (this.c == null) {
                intent = null;
            }
            this.o = intent;
            return this;
        }

        public Builder<T> setQueryCallback(QueryCallback queryCallback, Executor executor) {
            queryCallback.getClass();
            executor.getClass();
            this.f = queryCallback;
            this.g = executor;
            this.h = null;
            return this;
        }

        public final Builder<T> setQueryCoroutineContext(CoroutineContext coroutineContext) {
            coroutineContext.getClass();
            if (this.j != null || this.k != null) {
                jj1.h("This builder has already been configured with an Executor. A RoomDatabase canonly be configured with either an Executor or a CoroutineContext.");
                return null;
            }
            if (coroutineContext.get(kotlin.coroutines.e.Key) != null) {
                this.C = coroutineContext;
                return this;
            }
            jj1.h("It is required that the coroutine context contain a dispatcher.");
            return null;
        }

        public Builder<T> setQueryExecutor(Executor executor) {
            executor.getClass();
            if (this.C == null) {
                this.j = executor;
                return this;
            }
            jj1.h("This builder has already been configured with a CoroutineContext. A RoomDatabasecan only be configured with either an Executor or a CoroutineContext.");
            return null;
        }

        public Builder<T> setTransactionExecutor(Executor executor) {
            executor.getClass();
            if (this.C == null) {
                this.k = executor;
                return this;
            }
            jj1.h("This builder has already been configured with a CoroutineContext. A RoomDatabasecan only be configured with either an Executor or a CoroutineContext.");
            return null;
        }

        public Builder<T> fallbackToDestructiveMigrationOnDowngrade() {
            this.v = true;
            this.w = true;
            return this;
        }

        public Builder<T> fallbackToDestructiveMigration() {
            this.v = false;
            this.w = true;
            return this;
        }

        public Builder<T> createFromAsset(String str) {
            str.getClass();
            this.y = str;
            return this;
        }

        public Builder<T> createFromFile(File file) {
            file.getClass();
            this.z = file;
            return this;
        }

        public Builder<T> createFromInputStream(Callable<InputStream> callable) {
            callable.getClass();
            this.A = callable;
            return this;
        }

        public final Builder<T> setQueryCallback(CoroutineContext coroutineContext, QueryCallback queryCallback) {
            coroutineContext.getClass();
            queryCallback.getClass();
            this.f = queryCallback;
            this.g = null;
            this.h = coroutineContext;
            return this;
        }

        public Builder<T> fallbackToDestructiveMigrationFrom(int... iArr) {
            iArr.getClass();
            for (int i : iArr) {
                this.s.add(Integer.valueOf(i));
            }
            return this;
        }
    }

    public final <T> T getTypeConverter(KClass<T> kClass) {
        kClass.getClass();
        T t = (T) this.l.get(kClass);
        t.getClass();
        return t;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Callback {
        public void onCreate(SQLiteConnection sQLiteConnection) {
            sQLiteConnection.getClass();
            if (sQLiteConnection instanceof SupportSQLiteConnection) {
                onCreate(((SupportSQLiteConnection) sQLiteConnection).getDb());
            }
        }

        public void onDestructiveMigration(SQLiteConnection sQLiteConnection) {
            sQLiteConnection.getClass();
            if (sQLiteConnection instanceof SupportSQLiteConnection) {
                onDestructiveMigration(((SupportSQLiteConnection) sQLiteConnection).getDb());
            }
        }

        public void onOpen(SQLiteConnection sQLiteConnection) {
            sQLiteConnection.getClass();
            if (sQLiteConnection instanceof SupportSQLiteConnection) {
                onOpen(((SupportSQLiteConnection) sQLiteConnection).getDb());
            }
        }

        public void onCreate(SupportSQLiteDatabase supportSQLiteDatabase) {
            supportSQLiteDatabase.getClass();
        }

        public void onDestructiveMigration(SupportSQLiteDatabase supportSQLiteDatabase) {
            supportSQLiteDatabase.getClass();
        }

        public void onOpen(SupportSQLiteDatabase supportSQLiteDatabase) {
            supportSQLiteDatabase.getClass();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class MigrationContainer {
        public final LinkedHashMap a = new LinkedHashMap();

        public final void addMigration(Migration migration) {
            migration.getClass();
            int i = migration.startVersion;
            int i2 = migration.endVersion;
            Integer numValueOf = Integer.valueOf(i);
            LinkedHashMap linkedHashMap = this.a;
            Object treeMap = linkedHashMap.get(numValueOf);
            if (treeMap == null) {
                treeMap = new TreeMap();
                linkedHashMap.put(numValueOf, treeMap);
            }
            TreeMap treeMap2 = (TreeMap) treeMap;
            if (treeMap2.containsKey(Integer.valueOf(i2))) {
                Log.w(Room.LOG_TAG, "Overriding migration " + treeMap2.get(Integer.valueOf(i2)) + " with " + migration);
            }
            treeMap2.put(Integer.valueOf(i2), migration);
        }

        public void addMigrations(List<? extends Migration> list) {
            list.getClass();
            Iterator<T> it = list.iterator();
            while (it.hasNext()) {
                addMigration((Migration) it.next());
            }
        }

        public final boolean contains(int i, int i2) {
            Map<Integer, Map<Integer, Migration>> migrations = getMigrations();
            if (!migrations.containsKey(Integer.valueOf(i))) {
                return false;
            }
            Map<Integer, Migration> map = migrations.get(Integer.valueOf(i));
            if (map == null) {
                map = z40.INSTANCE;
                map.getClass();
            }
            return map.containsKey(Integer.valueOf(i2));
        }

        public List<Migration> findMigrationPath(int i, int i2) {
            return MigrationUtil.a(this, i, i2);
        }

        public Map<Integer, Map<Integer, Migration>> getMigrations() {
            return this.a;
        }

        public void addMigrations(Migration... migrationArr) {
            migrationArr.getClass();
            for (Migration migration : migrationArr) {
                addMigration(migration);
            }
        }
    }

    public final Cursor query(SupportSQLiteQuery supportSQLiteQuery) {
        supportSQLiteQuery.getClass();
        return query(supportSQLiteQuery, (CancellationSignal) null);
    }

    public Cursor query(String str, Object[] objArr) {
        str.getClass();
        assertNotMainThread();
        assertNotSuspendingTransaction();
        return getOpenHelper().y().B(new SimpleSQLiteQuery(str, objArr));
    }

    public <V> V runInTransaction(Callable<V> callable) {
        callable.getClass();
        return (V) runInTransaction(new ob(callable, (byte) 15));
    }

    public void runInTransaction(Runnable runnable) {
        runnable.getClass();
        runInTransaction(new ob(runnable, (byte) 14));
    }

    public void internalInitInvalidationTracker(SupportSQLiteDatabase supportSQLiteDatabase) throws Exception {
        supportSQLiteDatabase.getClass();
        internalInitInvalidationTracker(new SupportSQLiteConnection(supportSQLiteDatabase));
    }
}
