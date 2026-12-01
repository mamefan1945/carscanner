package androidx.lifecycle;

import defpackage.gt;
import defpackage.p7;
import defpackage.w82;
import java.time.Duration;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CoroutineLiveDataKt {
    public static final long DEFAULT_TIMEOUT = 5000;

    public static final <T> LiveData<T> liveData(Duration duration, CoroutineContext coroutineContext, Function2<? super LiveDataScope<T>, ? super Continuation<? super w82>, ? extends Object> function2) {
        duration.getClass();
        coroutineContext.getClass();
        function2.getClass();
        p7.INSTANCE.getClass();
        return new gt(coroutineContext, p7.a(duration), function2);
    }

    public static final <T> LiveData<T> liveData(Function2<? super LiveDataScope<T>, ? super Continuation<? super w82>, ? extends Object> function2) {
        function2.getClass();
        return liveData(kotlin.coroutines.h.INSTANCE, 5000L, function2);
    }

    public static final <T> LiveData<T> liveData(CoroutineContext coroutineContext, long j, Function2<? super LiveDataScope<T>, ? super Continuation<? super w82>, ? extends Object> function2) {
        coroutineContext.getClass();
        function2.getClass();
        return new gt(coroutineContext, j, function2);
    }

    public static final <T> LiveData<T> liveData(Duration duration, Function2<? super LiveDataScope<T>, ? super Continuation<? super w82>, ? extends Object> function2) {
        duration.getClass();
        function2.getClass();
        return liveData(duration, kotlin.coroutines.h.INSTANCE, function2);
    }

    public static final <T> LiveData<T> liveData(CoroutineContext coroutineContext, Function2<? super LiveDataScope<T>, ? super Continuation<? super w82>, ? extends Object> function2) {
        coroutineContext.getClass();
        function2.getClass();
        return liveData(coroutineContext, 5000L, function2);
    }
}
