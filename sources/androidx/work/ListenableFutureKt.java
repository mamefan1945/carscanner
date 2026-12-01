package androidx.work;

import androidx.concurrent.futures.CallbackToFutureAdapter;
import androidx.work.impl.utils.taskexecutor.SerialExecutor;
import com.google.common.util.concurrent.ListenableFuture;
import defpackage.gx;
import defpackage.tt;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ListenableFutureKt {
    public static final ListenableFuture a(SerialExecutor serialExecutor, String str, Function0 function0) {
        serialExecutor.getClass();
        ListenableFuture future = CallbackToFutureAdapter.getFuture(new gx((Object) serialExecutor, (Object) str, (Object) function0, (byte) 3));
        future.getClass();
        return future;
    }

    public static ListenableFuture b(CoroutineContext coroutineContext, Function2 function2) {
        tt ttVar = tt.DEFAULT;
        coroutineContext.getClass();
        ttVar.getClass();
        ListenableFuture future = CallbackToFutureAdapter.getFuture(new gx((Object) coroutineContext, (Object) ttVar, (Object) function2, (byte) 2));
        future.getClass();
        return future;
    }
}
