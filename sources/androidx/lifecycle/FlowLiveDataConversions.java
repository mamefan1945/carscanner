package androidx.lifecycle;

import androidx.arch.core.executor.ArchTaskExecutor;
import defpackage.hl;
import defpackage.ka0;
import defpackage.p7;
import defpackage.wm3;
import defpackage.ya0;
import java.time.Duration;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FlowLiveDataConversions {
    public static final <T> Flow<T> asFlow(LiveData<T> liveData) {
        liveData.getClass();
        return ka0.a(wm3.b(new ya0(liveData, null)));
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static final <T> LiveData<T> asLiveData(Flow<? extends T> flow, CoroutineContext coroutineContext, long j) {
        flow.getClass();
        coroutineContext.getClass();
        MediatorLiveData mediatorLiveData = (LiveData<T>) CoroutineLiveDataKt.liveData(coroutineContext, j, new hl(flow, (Continuation) null, (byte) 9));
        if (flow instanceof StateFlow) {
            if (ArchTaskExecutor.getInstance().isMainThread()) {
                mediatorLiveData.setValue(((StateFlow) flow).getValue());
                return mediatorLiveData;
            }
            mediatorLiveData.postValue(((StateFlow) flow).getValue());
        }
        return mediatorLiveData;
    }

    public static final <T> LiveData<T> asLiveData(Flow<? extends T> flow) {
        flow.getClass();
        return asLiveData(flow, kotlin.coroutines.h.INSTANCE, 5000L);
    }

    public static final <T> LiveData<T> asLiveData(Flow<? extends T> flow, CoroutineContext coroutineContext) {
        flow.getClass();
        coroutineContext.getClass();
        return asLiveData(flow, coroutineContext, 5000L);
    }

    public static final <T> LiveData<T> asLiveData(Flow<? extends T> flow, Duration duration, CoroutineContext coroutineContext) {
        flow.getClass();
        duration.getClass();
        coroutineContext.getClass();
        p7.INSTANCE.getClass();
        return asLiveData(flow, coroutineContext, p7.a(duration));
    }
}
