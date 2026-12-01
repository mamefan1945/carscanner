package androidx.room;

import androidx.sqlite.SQLiteDriver;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import androidx.sqlite.driver.SupportSQLiteDriver;
import defpackage.cm1;
import defpackage.dm1;
import defpackage.jj1;
import defpackage.pa1;
import defpackage.uo;
import defpackage.vq;
import defpackage.y40;
import defpackage.zq;
import java.util.List;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r extends BaseRoomConnectionManager {
    public final DatabaseConfiguration c;
    public final RoomOpenDelegate d;
    public final List e;
    public final vq f;
    public final SupportSQLiteOpenHelper g;
    public SupportSQLiteDatabase h;

    public r(DatabaseConfiguration databaseConfiguration, RoomOpenDelegate roomOpenDelegate, dm1 dm1Var) {
        vq zqVar;
        this.c = databaseConfiguration;
        this.d = roomOpenDelegate;
        List list = databaseConfiguration.callbacks;
        this.e = list == null ? y40.INSTANCE : list;
        SQLiteDriver sQLiteDriver = databaseConfiguration.sqliteDriver;
        SupportSQLiteOpenHelper supportSQLiteOpenHelperCreate = null;
        if (sQLiteDriver != null) {
            this.g = null;
            if (sQLiteDriver.hasConnectionPool()) {
                BaseRoomConnectionManager.DriverWrapper driverWrapper = new BaseRoomConnectionManager.DriverWrapper(this, databaseConfiguration.sqliteDriver);
                String str = databaseConfiguration.name;
                zqVar = new pa1(driverWrapper, str != null ? str : ":memory:", dm1Var);
            } else {
                String str2 = databaseConfiguration.name;
                SQLiteDriver sQLiteDriver2 = databaseConfiguration.sqliteDriver;
                if (str2 == null) {
                    zqVar = new zq(new BaseRoomConnectionManager.DriverWrapper(this, sQLiteDriver2), databaseConfiguration.c);
                } else {
                    BaseRoomConnectionManager.DriverWrapper driverWrapper2 = new BaseRoomConnectionManager.DriverWrapper(this, sQLiteDriver2);
                    String str3 = databaseConfiguration.name;
                    int maxNumberOfReaders = getMaxNumberOfReaders(databaseConfiguration.journalMode);
                    int maxNumberOfWriters = getMaxNumberOfWriters(databaseConfiguration.journalMode);
                    byte b = databaseConfiguration.c;
                    str3.getClass();
                    zqVar = new zq(driverWrapper2, str3, maxNumberOfReaders, maxNumberOfWriters, b);
                }
            }
            this.f = zqVar;
        } else {
            if (databaseConfiguration.sqliteOpenHelperFactory == null) {
                jj1.h("SQLiteManager was constructed with both null driver and open helper factory!");
                throw null;
            }
            supportSQLiteOpenHelperCreate = databaseConfiguration.sqliteOpenHelperFactory.create(SupportSQLiteOpenHelper.Configuration.Companion.builder(databaseConfiguration.context).name(databaseConfiguration.name).callback(new cm1(this, roomOpenDelegate.getVersion())).build());
            this.g = supportSQLiteOpenHelperCreate;
            SupportSQLiteDriver supportSQLiteDriver = new SupportSQLiteDriver(supportSQLiteOpenHelperCreate);
            String str4 = databaseConfiguration.name;
            this.f = new pa1(supportSQLiteDriver, str4 != null ? str4 : ":memory:", dm1Var);
        }
        boolean z = databaseConfiguration.journalMode == RoomDatabase.JournalMode.WRITE_AHEAD_LOGGING;
        if (supportSQLiteOpenHelperCreate != null) {
            supportSQLiteOpenHelperCreate.setWriteAheadLoggingEnabled(z);
        }
    }

    @Override // androidx.room.BaseRoomConnectionManager
    public final String c(String str) {
        str.getClass();
        if (str.equals(":memory:")) {
            return str;
        }
        String absolutePath = this.c.context.getDatabasePath(str).getAbsolutePath();
        absolutePath.getClass();
        return absolutePath;
    }

    @Override // androidx.room.BaseRoomConnectionManager
    public final List getCallbacks() {
        return this.e;
    }

    @Override // androidx.room.BaseRoomConnectionManager
    public final DatabaseConfiguration getConfiguration() {
        return this.c;
    }

    @Override // androidx.room.BaseRoomConnectionManager
    public final RoomOpenDelegate getOpenDelegate() {
        return this.d;
    }

    @Override // androidx.room.BaseRoomConnectionManager
    public final Object useConnection(boolean z, Function2 function2, Continuation continuation) {
        return this.f.p(z, function2, continuation);
    }

    public r(DatabaseConfiguration databaseConfiguration, defpackage.i iVar, dm1 dm1Var) {
        this.c = databaseConfiguration;
        this.d = new p(-1, "", "");
        List list = databaseConfiguration.callbacks;
        this.e = list == null ? y40.INSTANCE : list;
        SupportSQLiteOpenHelper supportSQLiteOpenHelper = (SupportSQLiteOpenHelper) iVar.invoke(databaseConfiguration.copy(databaseConfiguration.context, databaseConfiguration.name, databaseConfiguration.sqliteOpenHelperFactory, databaseConfiguration.migrationContainer, uo.Q(list == null ? y40.INSTANCE : list, new q(new defpackage.i(this, (byte) 8))), databaseConfiguration.allowMainThreadQueries, databaseConfiguration.journalMode, databaseConfiguration.queryExecutor, databaseConfiguration.transactionExecutor, databaseConfiguration.multiInstanceInvalidationServiceIntent, databaseConfiguration.requireMigration, databaseConfiguration.allowDestructiveMigrationOnDowngrade, databaseConfiguration.a, databaseConfiguration.copyFromAssetPath, databaseConfiguration.copyFromFile, databaseConfiguration.copyFromInputStream, databaseConfiguration.prepackagedDatabaseCallback, databaseConfiguration.typeConverters, databaseConfiguration.autoMigrationSpecs, databaseConfiguration.allowDestructiveMigrationForAllTables, databaseConfiguration.sqliteDriver, databaseConfiguration.queryCoroutineContext));
        this.g = supportSQLiteOpenHelper;
        SupportSQLiteDriver supportSQLiteDriver = new SupportSQLiteDriver(supportSQLiteOpenHelper);
        String str = databaseConfiguration.name;
        this.f = new pa1(supportSQLiteDriver, str == null ? ":memory:" : str, dm1Var);
        boolean z = databaseConfiguration.journalMode == RoomDatabase.JournalMode.WRITE_AHEAD_LOGGING;
        if (supportSQLiteOpenHelper != null) {
            supportSQLiteOpenHelper.setWriteAheadLoggingEnabled(z);
        }
    }
}
