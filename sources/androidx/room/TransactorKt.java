package androidx.room;

import defpackage.qt;
import defpackage.vs1;
import defpackage.w82;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TransactorKt {
    public static final <R> Object deferredTransaction(Transactor transactor, Function2<? super TransactionScope<R>, ? super Continuation<? super R>, ? extends Object> function2, Continuation<? super R> continuation) {
        return transactor.a(Transactor.SQLiteTransactionType.DEFERRED, function2, continuation);
    }

    public static final <R> Object exclusiveTransaction(Transactor transactor, Function2<? super TransactionScope<R>, ? super Continuation<? super R>, ? extends Object> function2, Continuation<? super R> continuation) {
        return transactor.a(Transactor.SQLiteTransactionType.EXCLUSIVE, function2, continuation);
    }

    public static final Object execSQL(PooledConnection pooledConnection, String str, Continuation<? super w82> continuation) {
        Object objD = pooledConnection.d(str, new vs1((byte) 2), continuation);
        return objD == qt.COROUTINE_SUSPENDED ? objD : w82.INSTANCE;
    }

    public static final <R> Object immediateTransaction(Transactor transactor, Function2<? super TransactionScope<R>, ? super Continuation<? super R>, ? extends Object> function2, Continuation<? super R> continuation) {
        return transactor.a(Transactor.SQLiteTransactionType.IMMEDIATE, function2, continuation);
    }
}
