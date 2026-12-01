package defpackage;

import android.database.SQLException;
import androidx.room.Transactor;
import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import java.util.concurrent.atomic.AtomicInteger;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ma1 implements Transactor, ui1 {
    public final Function2 a;
    public final SQLiteConnection b;
    public final AtomicInteger c;
    public Transactor.SQLiteTransactionType d;

    public ma1(Function2 function2, SQLiteConnection sQLiteConnection) {
        sQLiteConnection.getClass();
        this.a = function2;
        this.b = sQLiteConnection;
        this.c = new AtomicInteger(0);
    }

    @Override // androidx.room.Transactor
    public final Object a(Transactor.SQLiteTransactionType sQLiteTransactionType, Function2 function2, Continuation continuation) {
        return this.a.invoke(new la1(this, sQLiteTransactionType, function2, null), continuation);
    }

    @Override // androidx.room.Transactor
    public final Boolean b(Continuation continuation) {
        return Boolean.valueOf(this.d != null || this.b.inTransaction());
    }

    @Override // defpackage.ui1
    public final SQLiteConnection c() {
        return this.b;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    @Override // androidx.room.PooledConnection
    public final Object d(String str, Function1 function1, Continuation continuation) throws Exception {
        ja1 ja1Var;
        if (continuation instanceof ja1) {
            ja1Var = (ja1) continuation;
            int i = ja1Var.h;
            if ((i & Integer.MIN_VALUE) != 0) {
                ja1Var.h = i - Integer.MIN_VALUE;
            } else {
                ja1Var = new ja1(this, continuation);
            }
        } else {
            ja1Var = new ja1(this, continuation);
        }
        Object objB = ja1Var.f;
        Object obj = qt.COROUTINE_SUSPENDED;
        int i2 = ja1Var.h;
        if (i2 == 0) {
            d72.y(objB);
            ja1Var.d = str;
            ja1Var.e = function1;
            ja1Var.h = 1;
            objB = b(ja1Var);
            if (objB != obj) {
            }
        }
        if (i2 != 1) {
            if (i2 == 2) {
                d72.y(objB);
                return objB;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        function1 = ja1Var.e;
        str = ja1Var.d;
        d72.y(objB);
        if (((Boolean) objB).booleanValue()) {
            ka1 ka1Var = new ka1(this, str, function1, null);
            ja1Var.d = null;
            ja1Var.e = null;
            ja1Var.h = 2;
            Object objInvoke = this.a.invoke(ka1Var, ja1Var);
            return objInvoke == obj ? obj : objInvoke;
        }
        SQLiteStatement sQLiteStatementPrepare = this.b.prepare(str);
        try {
            Object objInvoke2 = function1.invoke(sQLiteStatementPrepare);
            gw.b(sQLiteStatementPrepare, null);
            return objInvoke2;
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                gw.b(sQLiteStatementPrepare, th);
                throw th2;
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public final Object e(Transactor.SQLiteTransactionType sQLiteTransactionType, Function2 function2, Continuation continuation) {
        ia1 ia1Var;
        if (continuation instanceof ia1) {
            ia1Var = (ia1) continuation;
            int i = ia1Var.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                ia1Var.g = i - Integer.MIN_VALUE;
            } else {
                ia1Var = new ia1(this, continuation);
            }
        } else {
            ia1Var = new ia1(this, continuation);
        }
        Object objInvoke = ia1Var.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = ia1Var.g;
        AtomicInteger atomicInteger = this.c;
        boolean z = true;
        SQLiteConnection sQLiteConnection = this.b;
        try {
            if (i2 == 0) {
                d72.y(objInvoke);
                int i3 = ha1.$EnumSwitchMapping$0[sQLiteTransactionType.ordinal()];
                if (i3 == 1) {
                    SQLite.execSQL(sQLiteConnection, "BEGIN DEFERRED TRANSACTION");
                } else if (i3 == 2) {
                    SQLite.execSQL(sQLiteConnection, "BEGIN IMMEDIATE TRANSACTION");
                } else {
                    if (i3 != 3) {
                        throw new tp();
                    }
                    SQLite.execSQL(sQLiteConnection, "BEGIN EXCLUSIVE TRANSACTION");
                }
                if (atomicInteger.incrementAndGet() > 0) {
                    this.d = sQLiteTransactionType;
                }
                ga1 ga1Var = new ga1(this);
                ia1Var.d = true;
                ia1Var.g = 1;
                objInvoke = function2.invoke(ga1Var, ia1Var);
                if (objInvoke == qtVar) {
                    return qtVar;
                }
            } else {
                if (i2 != 1) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                z = ia1Var.d;
                d72.y(objInvoke);
            }
            if (atomicInteger.decrementAndGet() == 0) {
                this.d = null;
            }
            if (z) {
                SQLite.execSQL(sQLiteConnection, "END TRANSACTION");
                return objInvoke;
            }
            SQLite.execSQL(sQLiteConnection, "ROLLBACK TRANSACTION");
            return objInvoke;
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                try {
                    if (atomicInteger.decrementAndGet() == 0) {
                        this.d = null;
                    }
                    SQLite.execSQL(sQLiteConnection, "ROLLBACK TRANSACTION");
                } catch (SQLException e) {
                    e03.a(th, e);
                }
                throw th2;
            }
        }
    }
}
