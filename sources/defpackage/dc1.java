package defpackage;

import android.database.SQLException;
import androidx.room.Transactor;
import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dc1 implements Transactor, ui1 {
    public final uq a;
    public final er b;
    public final boolean c;
    public final cb d;
    public volatile boolean e;

    public dc1(uq uqVar, er erVar, boolean z) {
        uqVar.getClass();
        this.a = uqVar;
        this.b = erVar;
        this.c = z;
        this.d = new cb();
    }

    @Override // androidx.room.Transactor
    public final Object a(Transactor.SQLiteTransactionType sQLiteTransactionType, Function2 function2, Continuation continuation) {
        if (this.e) {
            throw b2.h(21, "Connection is recycled");
        }
        tq tqVar = (tq) continuation.getContext().get(this.a);
        if (tqVar == null || tqVar.b != this) {
            throw b2.h(21, "Attempted to use connection on a different coroutine");
        }
        return g(sQLiteTransactionType, function2, continuation);
    }

    @Override // androidx.room.Transactor
    public final Boolean b(Continuation continuation) {
        if (this.e) {
            throw b2.h(21, "Connection is recycled");
        }
        CoroutineContext coroutineContext = ((ss) continuation).b;
        coroutineContext.getClass();
        tq tqVar = (tq) coroutineContext.get(this.a);
        if (tqVar == null || tqVar.b != this) {
            throw b2.h(21, "Attempted to use connection on a different coroutine");
        }
        return Boolean.valueOf(!this.d.isEmpty() || this.b.a.inTransaction());
    }

    @Override // defpackage.ui1
    public final SQLiteConnection c() {
        return this.b;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    @Override // androidx.room.PooledConnection
    public final Object d(String str, Function1 function1, Continuation continuation) {
        cc1 cc1Var;
        er erVar;
        if (continuation instanceof cc1) {
            cc1Var = (cc1) continuation;
            int i = cc1Var.i;
            if ((i & Integer.MIN_VALUE) != 0) {
                cc1Var.i = i - Integer.MIN_VALUE;
            } else {
                cc1Var = new cc1(this, continuation);
            }
        } else {
            cc1Var = new cc1(this, continuation);
        }
        Object obj = cc1Var.g;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = cc1Var.i;
        if (i2 == 0) {
            d72.y(obj);
            if (this.e) {
                throw b2.h(21, "Connection is recycled");
            }
            CoroutineContext coroutineContext = cc1Var.b;
            coroutineContext.getClass();
            tq tqVar = (tq) coroutineContext.get(this.a);
            if (tqVar == null || tqVar.b != this) {
                throw b2.h(21, "Attempted to use connection on a different coroutine");
            }
            erVar = this.b;
            cc1Var.d = str;
            cc1Var.e = function1;
            cc1Var.f = erVar;
            cc1Var.i = 1;
            if (erVar.b.a(cc1Var) == qtVar) {
                return qtVar;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            er erVar2 = cc1Var.f;
            function1 = cc1Var.e;
            String str2 = cc1Var.d;
            d72.y(obj);
            erVar = erVar2;
            str = str2;
        }
        try {
            vb1 vb1Var = new vb1(this, this.b.prepare(str));
            try {
                Object objInvoke = function1.invoke(vb1Var);
                gw.b(vb1Var, null);
                erVar.c(null);
                return objInvoke;
            } catch (Throwable th) {
                try {
                    throw th;
                } catch (Throwable th2) {
                    gw.b(vb1Var, th);
                    throw th2;
                }
            }
        } catch (Throwable th3) {
            erVar.c(null);
            throw th3;
        }
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0017  */
    public final Object e(Transactor.SQLiteTransactionType sQLiteTransactionType, ss ssVar) {
        zb1 zb1Var;
        er erVar;
        cb cbVar = this.d;
        if (ssVar instanceof zb1) {
            zb1Var = (zb1) ssVar;
            int i = zb1Var.h;
            if ((i & Integer.MIN_VALUE) != 0) {
                zb1Var.h = i - Integer.MIN_VALUE;
            } else {
                zb1Var = new zb1(this, ssVar);
            }
        } else {
            zb1Var = new zb1(this, ssVar);
        }
        Object obj = zb1Var.f;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = zb1Var.h;
        er erVar2 = this.b;
        if (i2 == 0) {
            d72.y(obj);
            zb1Var.d = sQLiteTransactionType;
            zb1Var.e = erVar2;
            zb1Var.h = 1;
            if (erVar2.b.a(zb1Var) == qtVar) {
                return qtVar;
            }
            erVar = erVar2;
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            er erVar3 = zb1Var.e;
            Transactor.SQLiteTransactionType sQLiteTransactionType2 = zb1Var.d;
            d72.y(obj);
            erVar = erVar3;
            sQLiteTransactionType = sQLiteTransactionType2;
        }
        try {
            int i3 = cbVar.c;
            if (cbVar.isEmpty()) {
                int i4 = yb1.$EnumSwitchMapping$0[sQLiteTransactionType.ordinal()];
                if (i4 == 1) {
                    SQLite.execSQL(erVar2, "BEGIN DEFERRED TRANSACTION");
                } else if (i4 == 2) {
                    SQLite.execSQL(erVar2, "BEGIN IMMEDIATE TRANSACTION");
                } else {
                    if (i4 != 3) {
                        throw new tp();
                    }
                    SQLite.execSQL(erVar2, "BEGIN EXCLUSIVE TRANSACTION");
                }
            } else {
                SQLite.execSQL(erVar2, "SAVEPOINT '" + i3 + '\'');
            }
            cbVar.addLast(new xb1(i3));
            w82 w82Var = w82.INSTANCE;
            erVar.c(null);
            return w82Var;
        } catch (Throwable th) {
            erVar.c(null);
            throw th;
        }
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0019  */
    public final Object f(boolean z, ss ssVar) {
        ac1 ac1Var;
        er erVar;
        cb cbVar = this.d;
        if (ssVar instanceof ac1) {
            ac1Var = (ac1) ssVar;
            int i = ac1Var.h;
            if ((i & Integer.MIN_VALUE) != 0) {
                ac1Var.h = i - Integer.MIN_VALUE;
            } else {
                ac1Var = new ac1(this, ssVar);
            }
        } else {
            ac1Var = new ac1(this, ssVar);
        }
        Object obj = ac1Var.f;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = ac1Var.h;
        er erVar2 = this.b;
        if (i2 == 0) {
            d72.y(obj);
            ac1Var.e = erVar2;
            ac1Var.d = z;
            ac1Var.h = 1;
            if (erVar2.b.a(ac1Var) == qtVar) {
                return qtVar;
            }
            erVar = erVar2;
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            z = ac1Var.d;
            erVar = ac1Var.e;
            d72.y(obj);
        }
        try {
            if (cbVar.isEmpty()) {
                throw new IllegalStateException("Not in a transaction");
            }
            xb1 xb1Var = (xb1) ap.C(cbVar);
            if (z) {
                xb1Var.getClass();
                if (cbVar.isEmpty()) {
                    SQLite.execSQL(erVar2, "END TRANSACTION");
                } else {
                    SQLite.execSQL(erVar2, "RELEASE SAVEPOINT '" + xb1Var.a + '\'');
                }
            } else if (cbVar.isEmpty()) {
                SQLite.execSQL(erVar2, "ROLLBACK TRANSACTION");
            } else {
                SQLite.execSQL(erVar2, "ROLLBACK TRANSACTION TO SAVEPOINT '" + xb1Var.a + '\'');
            }
            w82 w82Var = w82.INSTANCE;
            erVar.c(null);
            return w82Var;
        } catch (Throwable th) {
            erVar.c(null);
            throw th;
        }
    }

    /* JADX WARN: Code duplicated, block: B:43:0x0089 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:53:0x00a2  */
    /* JADX WARN: Code duplicated, block: B:55:0x00a6  */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r9v7, types: [java.lang.Object] */
    public final Object g(Transactor.SQLiteTransactionType sQLiteTransactionType, Function2 function2, Continuation continuation) throws Throwable {
        bc1 bc1Var;
        SQLException e;
        Throwable th;
        if (continuation instanceof bc1) {
            bc1Var = (bc1) continuation;
            int i = bc1Var.i;
            if ((i & Integer.MIN_VALUE) != 0) {
                bc1Var.i = i - Integer.MIN_VALUE;
            } else {
                bc1Var = new bc1(this, continuation);
            }
        } else {
            bc1Var = new bc1(this, continuation);
        }
        Object objInvoke = bc1Var.g;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = bc1Var.i;
        boolean z = true;
        try {
            if (i2 == 0) {
                d72.y(objInvoke);
                if (sQLiteTransactionType == null) {
                    sQLiteTransactionType = Transactor.SQLiteTransactionType.DEFERRED;
                }
                bc1Var.d = function2;
                bc1Var.i = 1;
                if (e(sQLiteTransactionType, bc1Var) != qtVar) {
                }
                return qtVar;
            }
            if (i2 == 1) {
                function2 = (Function2) bc1Var.d;
                d72.y(objInvoke);
            } else {
                if (i2 != 2) {
                    if (i2 == 3 || i2 == 4) {
                        Object obj = bc1Var.d;
                        d72.y(objInvoke);
                        return obj;
                    }
                    if (i2 != 5) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    th = bc1Var.e;
                    th = (Throwable) bc1Var.d;
                    try {
                        d72.y(objInvoke);
                        throw th;
                    } catch (SQLException e2) {
                        e = e2;
                        if (th != null) {
                            throw e;
                        }
                        e03.a(th, e);
                        throw th;
                    }
                }
                z = bc1Var.f;
                d72.y(objInvoke);
            }
            bc1Var.d = objInvoke;
            bc1Var.i = 3;
            this = f(z, bc1Var);
            if (this != qtVar) {
                return qtVar;
            }
            return objInvoke;
            wb1 wb1Var = new wb1(this);
            bc1Var.d = null;
            bc1Var.f = true;
            bc1Var.i = 2;
            objInvoke = function2.invoke(wb1Var, bc1Var);
            if (objInvoke != qtVar) {
                bc1Var.d = objInvoke;
                bc1Var.i = 3;
                this = f(z, bc1Var);
                if (this != qtVar) {
                    return objInvoke;
                }
            }
            return qtVar;
        } catch (Throwable th2) {
            th = th2;
            try {
                throw th;
            } catch (Throwable th3) {
                try {
                    bc1Var.d = th;
                    bc1Var.e = th3;
                    bc1Var.i = 5;
                    if (this.f(false, bc1Var) != qtVar) {
                        throw th3;
                    }
                } catch (SQLException e3) {
                    e = e3;
                    th = th3;
                    if (th != null) {
                        throw e;
                    }
                    e03.a(th, e);
                    throw th;
                }
            }
        }
    }
}
