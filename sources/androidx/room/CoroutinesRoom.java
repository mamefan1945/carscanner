package androidx.room;

import android.os.CancellationSignal;
import androidx.room.coroutines.FlowUtil;
import androidx.room.util.DBUtil;
import defpackage.d72;
import defpackage.gj;
import defpackage.my1;
import defpackage.oh;
import defpackage.pl0;
import defpackage.qt;
import java.util.concurrent.Callable;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CoroutinesRoom {
    public static final Companion Companion = new Companion(0);

    private CoroutinesRoom() {
    }

    public static final <R> Flow<R> createFlow(RoomDatabase roomDatabase, boolean z, String[] strArr, Callable<R> callable) {
        return Companion.createFlow(roomDatabase, z, strArr, callable);
    }

    public static final <R> Object execute(RoomDatabase roomDatabase, boolean z, CancellationSignal cancellationSignal, Callable<R> callable, Continuation<? super R> continuation) {
        return Companion.execute(roomDatabase, z, cancellationSignal, callable, continuation);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final <R> Flow<R> createFlow(RoomDatabase roomDatabase, boolean z, String[] strArr, Callable<R> callable) {
            roomDatabase.getClass();
            strArr.getClass();
            callable.getClass();
            return FlowUtil.createFlow(roomDatabase, z, strArr, new defpackage.i(callable, (byte) 1));
        }

        /* JADX WARN: Code duplicated, block: B:7:0x0013  */
        public final <R> Object execute(RoomDatabase roomDatabase, boolean z, CancellationSignal cancellationSignal, Callable<R> callable, Continuation<? super R> continuation) {
            c cVar;
            if (continuation instanceof c) {
                cVar = (c) continuation;
                int i = cVar.j;
                if ((i & Integer.MIN_VALUE) != 0) {
                    cVar.j = i - Integer.MIN_VALUE;
                } else {
                    cVar = new c(this, continuation);
                }
            } else {
                cVar = new c(this, continuation);
            }
            Object coroutineContext = cVar.h;
            qt qtVar = qt.COROUTINE_SUSPENDED;
            int i2 = cVar.j;
            if (i2 == 0) {
                d72.y(coroutineContext);
                if (roomDatabase.a() && roomDatabase.inTransaction()) {
                    return callable.call();
                }
                cVar.d = roomDatabase;
                cVar.e = cancellationSignal;
                cVar.f = callable;
                cVar.j = 1;
                coroutineContext = DBUtil.getCoroutineContext(roomDatabase, z, cVar);
                if (coroutineContext != qtVar) {
                }
            }
            if (i2 != 1) {
                if (i2 == 2) {
                    d72.y(coroutineContext);
                    return coroutineContext;
                }
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            callable = cVar.f;
            cancellationSignal = cVar.e;
            roomDatabase = cVar.d;
            d72.y(coroutineContext);
            CoroutineContext coroutineContext2 = (CoroutineContext) coroutineContext;
            cVar.d = roomDatabase;
            cVar.e = cancellationSignal;
            cVar.f = callable;
            cVar.g = coroutineContext2;
            cVar.j = 2;
            gj gjVar = new gj(1, pl0.v(cVar));
            gjVar.v();
            gjVar.g(new d(cancellationSignal, oh.a(roomDatabase.getCoroutineScope(), coroutineContext2, null, new e(callable, gjVar, null), 2)));
            Object objU = gjVar.u();
            return objU == qtVar ? qtVar : objU;
        }

        private Companion() {
        }

        /* JADX WARN: Code duplicated, block: B:7:0x0013  */
        public final <R> Object execute(RoomDatabase roomDatabase, boolean z, Callable<R> callable, Continuation<? super R> continuation) throws Throwable {
            a aVar;
            if (continuation instanceof a) {
                aVar = (a) continuation;
                int i = aVar.g;
                if ((i & Integer.MIN_VALUE) != 0) {
                    aVar.g = i - Integer.MIN_VALUE;
                } else {
                    aVar = new a(this, continuation);
                }
            } else {
                aVar = new a(this, continuation);
            }
            Object coroutineContext = aVar.e;
            qt qtVar = qt.COROUTINE_SUSPENDED;
            int i2 = aVar.g;
            if (i2 == 0) {
                d72.y(coroutineContext);
                if (roomDatabase.a() && roomDatabase.inTransaction()) {
                    return callable.call();
                }
                aVar.d = callable;
                aVar.g = 1;
                coroutineContext = DBUtil.getCoroutineContext(roomDatabase, z, aVar);
                if (coroutineContext != qtVar) {
                }
            }
            if (i2 != 1) {
                if (i2 == 2) {
                    d72.y(coroutineContext);
                    return coroutineContext;
                }
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            callable = aVar.d;
            d72.y(coroutineContext);
            b bVar = new b(callable, null);
            aVar.d = null;
            aVar.g = 2;
            Object objB = oh.b((CoroutineContext) coroutineContext, bVar, aVar);
            return objB == qtVar ? qtVar : objB;
        }
    }

    public static final <R> Object execute(RoomDatabase roomDatabase, boolean z, Callable<R> callable, Continuation<? super R> continuation) {
        return Companion.execute(roomDatabase, z, callable, continuation);
    }
}
