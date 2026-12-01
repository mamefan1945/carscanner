package defpackage;

import android.database.SQLException;
import androidx.room.BaseRoomConnectionManager;
import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.f;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zq implements vq {
    public final ub1 a;
    public final ub1 b;
    public final uq c;
    public final ThreadLocal d;
    public volatile boolean e;
    public final long f;

    public zq(final BaseRoomConnectionManager.DriverWrapper driverWrapper, final String str, int i, int i2, int i3) {
        long jE;
        str.getClass();
        this.c = new uq();
        this.d = new ThreadLocal();
        p10 p10Var = q10.Companion;
        v10 v10Var = v10.SECONDS;
        v10Var.getClass();
        if (v10Var.compareTo(v10Var) <= 0) {
            v10 v10Var2 = v10.NANOSECONDS;
            v10Var2.getClass();
            jE = t10.c(v10Var2.a.convert(30L, v10Var.a));
        } else {
            jE = t10.e(30L, v10Var);
        }
        this.f = jE;
        if (i <= 0) {
            jj1.h("Maximum number of readers must be greater than 0");
            throw null;
        }
        if (i2 <= 0) {
            jj1.h("Maximum number of writers must be greater than 0");
            throw null;
        }
        final byte b = 0;
        this.a = new ub1(i, new Function0() { // from class: wq
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() throws Exception {
                byte b2 = b;
                String str2 = str;
                BaseRoomConnectionManager.DriverWrapper driverWrapper2 = driverWrapper;
                switch (b2) {
                    case 0:
                        SQLiteConnection sQLiteConnectionOpen = driverWrapper2.open(str2);
                        SQLite.execSQL(sQLiteConnectionOpen, "PRAGMA query_only = 1");
                        return sQLiteConnectionOpen;
                    default:
                        return driverWrapper2.open(str2);
                }
            }
        }, i3);
        final byte b2 = 1;
        this.b = new ub1(i2, new Function0() { // from class: wq
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() throws Exception {
                byte b3 = b2;
                String str2 = str;
                BaseRoomConnectionManager.DriverWrapper driverWrapper2 = driverWrapper;
                switch (b3) {
                    case 0:
                        SQLiteConnection sQLiteConnectionOpen = driverWrapper2.open(str2);
                        SQLite.execSQL(sQLiteConnectionOpen, "PRAGMA query_only = 1");
                        return sQLiteConnectionOpen;
                    default:
                        return driverWrapper2.open(str2);
                }
            }
        }, i3);
    }

    @Override // java.lang.AutoCloseable
    public final void close() {
        if (this.e) {
            return;
        }
        this.e = true;
        this.a.c();
        this.b.c();
    }

    /* JADX WARN: Code duplicated, block: B:68:0x013c  */
    /* JADX WARN: Code duplicated, block: B:71:0x0148 A[Catch: all -> 0x019f, TRY_LEAVE, TryCatch #4 {all -> 0x019f, blocks: (B:64:0x0121, B:69:0x013d, B:71:0x0148, B:86:0x01a3, B:87:0x01aa), top: B:115:0x0121 }] */
    /* JADX WARN: Code duplicated, block: B:74:0x0177  */
    /* JADX WARN: Code duplicated, block: B:77:0x017f  */
    /* JADX WARN: Code duplicated, block: B:79:0x0183  */
    /* JADX WARN: Code duplicated, block: B:7:0x001b  */
    /* JADX WARN: Code duplicated, block: B:81:0x0190  */
    /* JADX WARN: Code duplicated, block: B:86:0x01a3 A[Catch: all -> 0x019f, TRY_ENTER, TryCatch #4 {all -> 0x019f, blocks: (B:64:0x0121, B:69:0x013d, B:71:0x0148, B:86:0x01a3, B:87:0x01aa), top: B:115:0x0121 }] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r11v1, types: [xq] */
    /* JADX WARN: Type inference failed for: r13v1 */
    /* JADX WARN: Type inference failed for: r13v2 */
    /* JADX WARN: Type inference failed for: r13v3, types: [java.lang.Object] */
    /* JADX WARN: Type inference failed for: r13v6 */
    /* JADX WARN: Type inference failed for: r13v7 */
    /* JADX WARN: Type inference failed for: r13v8 */
    /* JADX WARN: Type inference failed for: r2v1 */
    /* JADX WARN: Type inference failed for: r2v13 */
    /* JADX WARN: Type inference failed for: r2v14 */
    /* JADX WARN: Type inference failed for: r2v3 */
    /* JADX WARN: Type inference failed for: r2v7 */
    /* JADX WARN: Type inference failed for: r2v8, types: [ub1] */
    /* JADX WARN: Type inference failed for: r2v9, types: [ub1] */
    /* JADX WARN: Type inference failed for: r3v23 */
    /* JADX WARN: Type inference failed for: r3v24 */
    /* JADX WARN: Type inference failed for: r3v8, types: [java.lang.Object, ub1] */
    @Override // defpackage.vq
    public final Object p(boolean z, Function2 function2, Continuation continuation) throws Exception {
        yq yqVar;
        oj1 oj1Var;
        Throwable th;
        ?? r2;
        CoroutineContext coroutineContext;
        Function2 function3;
        uq uqVar;
        ?? r13;
        oj1 oj1Var2;
        ?? r14;
        boolean z2;
        Object obj;
        oj1 oj1Var3;
        ?? r3;
        dc1 dc1Var;
        final boolean z3 = z;
        if (continuation instanceof yq) {
            yqVar = (yq) continuation;
            int i = yqVar.m;
            if ((i & Integer.MIN_VALUE) != 0) {
                yqVar.m = i - Integer.MIN_VALUE;
            } else {
                yqVar = new yq(this, continuation);
            }
        } else {
            yqVar = new yq(this, continuation);
        }
        Object objB = yqVar.k;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = yqVar.m;
        Continuation continuation2 = null;
        if (i2 != 0) {
            if (i2 == 1) {
                d72.y(objB);
                return objB;
            }
            if (i2 == 2) {
                d72.y(objB);
                return objB;
            }
            if (i2 == 3) {
                z3 = yqVar.d;
                uqVar = yqVar.j;
                oj1 oj1Var4 = yqVar.i;
                CoroutineContext coroutineContext2 = yqVar.h;
                oj1 oj1Var5 = yqVar.g;
                ub1 ub1Var = (ub1) yqVar.f;
                function3 = (Function2) yqVar.e;
                try {
                    d72.y(objB);
                    oj1Var2 = oj1Var4;
                    oj1Var = oj1Var5;
                    coroutineContext = coroutineContext2;
                    r13 = ub1Var;
                    try {
                        er erVar = (er) objB;
                        erVar.getClass();
                        coroutineContext.getClass();
                        erVar.c = coroutineContext;
                        erVar.d = new Throwable();
                        if (this.a == this.b && z3) {
                            z2 = true;
                        } else {
                            z2 = false;
                        }
                        oj1Var2.element = new dc1(uqVar, erVar, z2);
                        obj = oj1Var.element;
                        if (obj != null) {
                            throw new IllegalArgumentException("Required value was null.");
                        }
                        dc1 dc1Var2 = (dc1) obj;
                        CoroutineContext coroutineContextD = f.d(new tq(this.c, dc1Var2), new c22(dc1Var2, this.d));
                        hl hlVar = new hl(function3, oj1Var, continuation2, (byte) 6);
                        yqVar.e = r13;
                        yqVar.f = oj1Var;
                        yqVar.g = null;
                        yqVar.h = null;
                        yqVar.i = null;
                        yqVar.j = null;
                        yqVar.m = 4;
                        objB = oh.b(coroutineContextD, hlVar, yqVar);
                        if (objB != qtVar) {
                            oj1Var3 = oj1Var;
                            r3 = r13;
                        }
                        return qtVar;
                    } catch (Throwable th2) {
                        th = th2;
                        r14 = r13;
                        r2 = r14;
                        throw th;
                    }
                } catch (Throwable th3) {
                    th = th3;
                    oj1Var = oj1Var5;
                    r14 = ub1Var;
                    r2 = r14;
                    throw th;
                }
            }
            if (i2 != 4) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            oj1Var3 = (oj1) yqVar.f;
            ub1 ub1Var2 = (ub1) yqVar.e;
            try {
                d72.y(objB);
                r3 = ub1Var2;
            } catch (Throwable th4) {
                oj1Var = oj1Var3;
                th = th4;
                r2 = ub1Var2;
            }
            dc1Var = (dc1) oj1Var3.element;
            if (dc1Var != null) {
                if (!dc1Var.e) {
                    dc1Var.e = true;
                    if (dc1Var.b.a.inTransaction()) {
                        SQLite.execSQL(dc1Var.b, "ROLLBACK TRANSACTION");
                    }
                }
                er erVar2 = dc1Var.b;
                erVar2.c = null;
                erVar2.d = null;
                r3.e(erVar2);
            }
            return objB;
        }
        d72.y(objB);
        if (this.e) {
            throw b2.h(21, "Connection pool is closed");
        }
        dc1 dc1Var3 = (dc1) this.d.get();
        if (dc1Var3 == null) {
            CoroutineContext coroutineContext3 = yqVar.b;
            coroutineContext3.getClass();
            tq tqVar = (tq) coroutineContext3.get(this.c);
            dc1Var3 = tqVar != null ? tqVar.b : null;
        }
        if (dc1Var3 == null) {
            ?? r4 = z3 ? this.a : this.b;
            oj1Var = new oj1();
            try {
                coroutineContext = yqVar.b;
                coroutineContext.getClass();
                uq uqVar2 = this.c;
                long j = this.f;
                ?? r11 = new Function0() { // from class: xq
                    @Override // kotlin.jvm.functions.Function0
                    public final Object invoke() {
                        String str = z3 ? "reader" : "writer";
                        StringBuilder sb = new StringBuilder();
                        sb.append("Timed out attempting to acquire a " + str + " connection.");
                        sb.append("\n\nWriter pool:\n");
                        zq zqVar = this.a;
                        zqVar.b.d(sb);
                        sb.append("Reader pool:");
                        sb.append('\n');
                        zqVar.a.d(sb);
                        try {
                            SQLite.throwSQLiteException(5, sb.toString());
                            throw new tp();
                        } catch (SQLException e) {
                            e.printStackTrace();
                            return w82.INSTANCE;
                        }
                    }
                };
                yqVar.e = function2;
                yqVar.f = r4;
                yqVar.g = oj1Var;
                yqVar.h = coroutineContext;
                yqVar.i = oj1Var;
                yqVar.j = uqVar2;
                yqVar.d = z3;
                yqVar.m = 3;
                Object objB2 = r4.b(j, r11, yqVar);
                if (objB2 != qtVar) {
                    function3 = function2;
                    uqVar = uqVar2;
                    r13 = r4;
                    objB = objB2;
                    oj1Var2 = oj1Var;
                    er erVar3 = (er) objB;
                    erVar3.getClass();
                    coroutineContext.getClass();
                    erVar3.c = coroutineContext;
                    erVar3.d = new Throwable();
                    if (this.a == this.b) {
                        z2 = false;
                    } else {
                        z2 = false;
                    }
                    oj1Var2.element = new dc1(uqVar, erVar3, z2);
                    obj = oj1Var.element;
                    if (obj != null) {
                        throw new IllegalArgumentException("Required value was null.");
                    }
                    dc1 dc1Var4 = (dc1) obj;
                    CoroutineContext coroutineContextD2 = f.d(new tq(this.c, dc1Var4), new c22(dc1Var4, this.d));
                    hl hlVar2 = new hl(function3, oj1Var, continuation2, (byte) 6);
                    yqVar.e = r13;
                    yqVar.f = oj1Var;
                    yqVar.g = null;
                    yqVar.h = null;
                    yqVar.i = null;
                    yqVar.j = null;
                    yqVar.m = 4;
                    objB = oh.b(coroutineContextD2, hlVar2, yqVar);
                    if (objB != qtVar) {
                        oj1Var3 = oj1Var;
                        r3 = r13;
                        dc1Var = (dc1) oj1Var3.element;
                        if (dc1Var != null) {
                            if (!dc1Var.e) {
                                dc1Var.e = true;
                                if (dc1Var.b.a.inTransaction()) {
                                    SQLite.execSQL(dc1Var.b, "ROLLBACK TRANSACTION");
                                }
                            }
                            er erVar4 = dc1Var.b;
                            erVar4.c = null;
                            erVar4.d = null;
                            r3.e(erVar4);
                        }
                        return objB;
                    }
                }
            } catch (Throwable th5) {
                th = th5;
                r2 = r4;
            }
        } else {
            if (!z3 && dc1Var3.c) {
                throw b2.h(1, "Cannot upgrade connection from reader to writer");
            }
            CoroutineContext coroutineContext4 = yqVar.b;
            coroutineContext4.getClass();
            if (coroutineContext4.get(this.c) == null) {
                CoroutineContext coroutineContextD3 = f.d(new tq(this.c, dc1Var3), new c22(dc1Var3, this.d));
                hl hlVar3 = new hl(function2, dc1Var3, continuation2, (byte) 5);
                yqVar.m = 1;
                Object objB3 = oh.b(coroutineContextD3, hlVar3, yqVar);
                if (objB3 != qtVar) {
                    return objB3;
                }
            } else {
                yqVar.m = 2;
                Object objInvoke = function2.invoke(dc1Var3, yqVar);
                if (objInvoke != qtVar) {
                    return objInvoke;
                }
            }
        }
        return qtVar;
        try {
            throw th;
        } catch (Throwable th6) {
            try {
                dc1 dc1Var5 = (dc1) oj1Var.element;
                if (dc1Var5 == null) {
                    throw th6;
                }
                if (!dc1Var5.e) {
                    dc1Var5.e = true;
                    if (dc1Var5.b.a.inTransaction()) {
                        SQLite.execSQL(dc1Var5.b, "ROLLBACK TRANSACTION");
                    }
                }
                er erVar5 = dc1Var5.b;
                erVar5.c = null;
                erVar5.d = null;
                r2.e(erVar5);
                throw th6;
            } catch (Throwable th7) {
                e03.a(th, th7);
                throw th6;
            }
        }
    }

    public zq(BaseRoomConnectionManager.DriverWrapper driverWrapper, int i) {
        long jE;
        this.c = new uq();
        this.d = new ThreadLocal();
        p10 p10Var = q10.Companion;
        v10 v10Var = v10.SECONDS;
        v10Var.getClass();
        if (v10Var.compareTo(v10Var) <= 0) {
            v10 v10Var2 = v10.NANOSECONDS;
            v10Var2.getClass();
            jE = t10.c(v10Var2.a.convert(30L, v10Var.a));
        } else {
            jE = t10.e(30L, v10Var);
        }
        this.f = jE;
        ub1 ub1Var = new ub1(1, new ob(driverWrapper, (byte) 2), i);
        this.a = ub1Var;
        this.b = ub1Var;
    }
}
