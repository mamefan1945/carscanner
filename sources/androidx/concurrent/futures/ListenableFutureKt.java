package androidx.concurrent.futures;

import com.google.common.util.concurrent.ListenableFuture;
import defpackage.d32;
import defpackage.gj;
import defpackage.ht0;
import defpackage.pl0;
import java.util.concurrent.ExecutionException;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ListenableFutureKt {
    public static final <T> Object await(ListenableFuture<T> listenableFuture, Continuation<? super T> continuation) throws Throwable {
        try {
            if (listenableFuture.isDone()) {
                return AbstractResolvableFuture.g(listenableFuture);
            }
            gj gjVar = new gj(1, pl0.v(continuation));
            gjVar.v();
            listenableFuture.addListener(new d32(listenableFuture, gjVar, (byte) 1), DirectExecutor.INSTANCE);
            gjVar.g(new ht0(listenableFuture, (byte) 0));
            return gjVar.u();
        } catch (ExecutionException e) {
            Throwable cause = e.getCause();
            cause.getClass();
            throw cause;
        }
    }
}
