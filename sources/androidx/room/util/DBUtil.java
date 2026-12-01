package androidx.room.util;

import android.database.AbstractWindowedCursor;
import android.database.Cursor;
import android.database.SQLException;
import android.os.CancellationSignal;
import androidx.room.PooledConnection;
import androidx.room.RoomDatabase;
import androidx.room.RoomDatabaseKt;
import androidx.room.coroutines.RunBlockingUninterruptible_androidKt;
import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteQuery;
import androidx.sqlite.driver.SupportSQLiteConnection;
import defpackage.bz1;
import defpackage.d72;
import defpackage.gw;
import defpackage.h42;
import defpackage.hl;
import defpackage.hv;
import defpackage.im0;
import defpackage.iv;
import defpackage.lv;
import defpackage.mv;
import defpackage.my1;
import defpackage.ns0;
import defpackage.nv;
import defpackage.oh;
import defpackage.ps0;
import defpackage.qt;
import defpackage.qv;
import defpackage.rv;
import defpackage.sv;
import defpackage.tv;
import defpackage.vo;
import defpackage.y23;
import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.nio.ByteBuffer;
import java.nio.channels.FileChannel;
import java.util.ListIterator;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: loaded from: classes.dex */
public final class DBUtil {
    public static final CancellationSignal createCancellationSignal() {
        return new CancellationSignal();
    }

    public static final void dropFtsSyncTriggers(SQLiteConnection sQLiteConnection) throws Exception {
        sQLiteConnection.getClass();
        ps0 ps0VarF = vo.f();
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT name FROM sqlite_master WHERE type = 'trigger'");
        while (sQLiteStatementPrepare.step()) {
            try {
                ps0VarF.add(sQLiteStatementPrepare.getText(0));
            } catch (Throwable th) {
                try {
                    throw th;
                } catch (Throwable th2) {
                    gw.b(sQLiteStatementPrepare, th);
                    throw th2;
                }
            }
        }
        gw.b(sQLiteStatementPrepare, null);
        ListIterator listIterator = vo.b(ps0VarF).listIterator(0);
        while (true) {
            ns0 ns0Var = (ns0) listIterator;
            if (!ns0Var.hasNext()) {
                return;
            }
            String str = (String) ns0Var.next();
            if (bz1.t(str, "room_fts_content_sync_")) {
                SQLite.execSQL(sQLiteConnection, "DROP TRIGGER IF EXISTS ".concat(str));
            }
        }
    }

    public static final void foreignKeyCheck(SQLiteConnection sQLiteConnection, String str) throws Exception {
        sQLiteConnection.getClass();
        str.getClass();
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("PRAGMA foreign_key_check(`" + str + "`)");
        try {
            if (sQLiteStatementPrepare.step()) {
                throw new SQLException(iv.a(sQLiteStatementPrepare));
            }
            gw.b(sQLiteStatementPrepare, null);
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                gw.b(sQLiteStatementPrepare, th);
                throw th2;
            }
        }
    }

    public static final Object getCoroutineContext(RoomDatabase roomDatabase, boolean z, Continuation<? super CoroutineContext> continuation) {
        h42 h42Var = (h42) continuation.getContext().get(h42.Key);
        CoroutineContext coroutineContext = h42Var != null ? h42Var.a : null;
        if (!roomDatabase.inCompatibilityMode()) {
            CoroutineContext queryContext = roomDatabase.getQueryContext();
            if (coroutineContext == null) {
                coroutineContext = h.INSTANCE;
            }
            return queryContext.plus(coroutineContext);
        }
        if (coroutineContext != null) {
            return roomDatabase.getQueryContext().plus(coroutineContext);
        }
        if (!z) {
            return roomDatabase.getQueryContext();
        }
        CoroutineContext coroutineContext2 = roomDatabase.c;
        if (coroutineContext2 != null) {
            return coroutineContext2;
        }
        im0.v("transactionContext");
        throw null;
    }

    public static final <R> Object internalPerform(RoomDatabase roomDatabase, boolean z, boolean z2, Function2<? super PooledConnection, ? super Continuation<? super R>, ? extends Object> function2, Continuation<? super R> continuation) {
        return roomDatabase.useConnection(z, new hv(roomDatabase, z2, z, function2, null), continuation);
    }

    public static final <R> R performBlocking(RoomDatabase roomDatabase, boolean z, boolean z2, Function1<? super SQLiteConnection, ? extends R> function1) {
        roomDatabase.getClass();
        function1.getClass();
        roomDatabase.assertNotMainThread();
        roomDatabase.assertNotSuspendingTransaction();
        CoroutineContext coroutineContext = roomDatabase.getSuspendingTransactionContext().get();
        if (coroutineContext == null) {
            coroutineContext = h.INSTANCE;
        }
        return (R) RunBlockingUninterruptible_androidKt.a(new mv(coroutineContext, roomDatabase, z2, z, function1, null));
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final <R> Object performInTransactionSuspending(RoomDatabase roomDatabase, Function1<? super Continuation<? super R>, ? extends Object> function1, Continuation<? super R> continuation) throws Throwable {
        nv nvVar;
        if (continuation instanceof nv) {
            nvVar = (nv) continuation;
            int i = nvVar.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                nvVar.g = i - Integer.MIN_VALUE;
            } else {
                nvVar = new nv(continuation);
            }
        } else {
            nvVar = new nv(continuation);
        }
        Object coroutineContext = nvVar.f;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = nvVar.g;
        Continuation continuation2 = null;
        if (i2 == 0) {
            d72.y(coroutineContext);
            byte b = 0;
            if (roomDatabase.inCompatibilityMode()) {
                qv qvVar = new qv(roomDatabase, function1, continuation2, b);
                nvVar.g = 1;
                Object objWithTransactionContext = RoomDatabaseKt.withTransactionContext(roomDatabase, qvVar, nvVar);
                if (objWithTransactionContext != qtVar) {
                    return objWithTransactionContext;
                }
            } else if (roomDatabase.inCompatibilityMode() && roomDatabase.a() && roomDatabase.inTransaction()) {
                rv rvVar = new rv(roomDatabase, function1, null);
                nvVar.g = 2;
                Object objUseConnection = roomDatabase.useConnection(false, rvVar, nvVar);
                if (objUseConnection != qtVar) {
                    return objUseConnection;
                }
            } else {
                nvVar.d = roomDatabase;
                nvVar.e = function1;
                nvVar.g = 3;
                coroutineContext = getCoroutineContext(roomDatabase, true, nvVar);
                if (coroutineContext != qtVar) {
                }
            }
        }
        if (i2 == 1) {
            d72.y(coroutineContext);
            return coroutineContext;
        }
        if (i2 == 2) {
            d72.y(coroutineContext);
            return coroutineContext;
        }
        if (i2 != 3) {
            if (i2 == 4) {
                d72.y(coroutineContext);
                return coroutineContext;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        function1 = nvVar.e;
        roomDatabase = nvVar.d;
        d72.y(coroutineContext);
        hl hlVar = new hl(roomDatabase, function1, (Continuation) null);
        nvVar.d = null;
        nvVar.e = null;
        nvVar.g = 4;
        Object objB = oh.b((CoroutineContext) coroutineContext, hlVar, nvVar);
        return objB == qtVar ? qtVar : objB;
    }

    /* JADX WARN: Code duplicated, block: B:8:0x0016  */
    public static final <R> Object performSuspending(RoomDatabase roomDatabase, boolean z, boolean z2, Function1<? super SQLiteConnection, ? extends R> function1, Continuation<? super R> continuation) throws Throwable {
        sv svVar;
        RoomDatabase roomDatabase2;
        boolean z3;
        Function1<? super SQLiteConnection, ? extends R> function2;
        if (continuation instanceof sv) {
            svVar = (sv) continuation;
            int i = svVar.i;
            if ((i & Integer.MIN_VALUE) != 0) {
                svVar.i = i - Integer.MIN_VALUE;
            } else {
                svVar = new sv(continuation);
            }
        } else {
            svVar = new sv(continuation);
        }
        sv svVar2 = svVar;
        Object obj = svVar2.h;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = svVar2.i;
        if (i2 == 0) {
            d72.y(obj);
            if (roomDatabase.inCompatibilityMode() && roomDatabase.a() && roomDatabase.inTransaction()) {
                tv tvVar = new tv(roomDatabase, z2, z, function1, null);
                svVar2.i = 1;
                Object objUseConnection = roomDatabase.useConnection(z, tvVar, svVar2);
                if (objUseConnection != qtVar) {
                    return objUseConnection;
                }
            } else {
                svVar2.d = roomDatabase;
                svVar2.e = function1;
                svVar2.f = z;
                svVar2.g = z2;
                svVar2.i = 2;
                Object coroutineContext = getCoroutineContext(roomDatabase, z2, svVar2);
                if (coroutineContext != qtVar) {
                    roomDatabase2 = roomDatabase;
                    obj = coroutineContext;
                    z3 = z2;
                    function2 = function1;
                }
            }
        }
        if (i2 == 1) {
            d72.y(obj);
            return obj;
        }
        if (i2 != 2) {
            if (i2 == 3) {
                d72.y(obj);
                return obj;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        boolean z4 = svVar2.g;
        z = svVar2.f;
        Function1<? super SQLiteConnection, ? extends R> function3 = svVar2.e;
        RoomDatabase roomDatabase3 = svVar2.d;
        d72.y(obj);
        z3 = z4;
        function2 = function3;
        roomDatabase2 = roomDatabase3;
        lv lvVar = new lv((Continuation) null, roomDatabase2, z, z3, function2);
        svVar2.d = null;
        svVar2.e = null;
        svVar2.i = 3;
        Object objB = oh.b((CoroutineContext) obj, lvVar, svVar2);
        return objB == qtVar ? qtVar : objB;
    }

    public static final Cursor query(RoomDatabase roomDatabase, SupportSQLiteQuery supportSQLiteQuery, boolean z, CancellationSignal cancellationSignal) {
        roomDatabase.getClass();
        supportSQLiteQuery.getClass();
        Cursor cursorQuery = roomDatabase.query(supportSQLiteQuery, cancellationSignal);
        if (!z || !(cursorQuery instanceof AbstractWindowedCursor)) {
            return cursorQuery;
        }
        AbstractWindowedCursor abstractWindowedCursor = (AbstractWindowedCursor) cursorQuery;
        int count = abstractWindowedCursor.getCount();
        return (abstractWindowedCursor.hasWindow() ? abstractWindowedCursor.getWindow().getNumRows() : count) < count ? CursorUtil.copyAndClose(cursorQuery) : cursorQuery;
    }

    public static final int readVersion(File file) {
        file.getClass();
        FileChannel channel = new FileInputStream(file).getChannel();
        try {
            ByteBuffer byteBufferAllocate = ByteBuffer.allocate(4);
            channel.tryLock(60L, 4L, true);
            channel.position(60L);
            if (channel.read(byteBufferAllocate) != 4) {
                throw new IOException("Bad database header, unable to read 4 bytes at offset 60");
            }
            byteBufferAllocate.rewind();
            int i = byteBufferAllocate.getInt();
            y23.j(channel, null);
            return i;
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                y23.j(channel, th);
                throw th2;
            }
        }
    }

    public static final SQLiteConnection toSQLiteConnection(SupportSQLiteDatabase supportSQLiteDatabase) {
        supportSQLiteDatabase.getClass();
        return new SupportSQLiteConnection(supportSQLiteDatabase);
    }

    public static final Cursor query(RoomDatabase roomDatabase, SupportSQLiteQuery supportSQLiteQuery, boolean z) {
        roomDatabase.getClass();
        supportSQLiteQuery.getClass();
        return query(roomDatabase, supportSQLiteQuery, z, null);
    }

    public static final void foreignKeyCheck(SupportSQLiteDatabase supportSQLiteDatabase, String str) throws Exception {
        supportSQLiteDatabase.getClass();
        str.getClass();
        foreignKeyCheck(new SupportSQLiteConnection(supportSQLiteDatabase), str);
    }

    public static final void dropFtsSyncTriggers(SupportSQLiteDatabase supportSQLiteDatabase) throws Exception {
        supportSQLiteDatabase.getClass();
        dropFtsSyncTriggers(new SupportSQLiteConnection(supportSQLiteDatabase));
    }
}
