package kotlinx.atomicfu.locks;

import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class SynchronousMutexKt {
    public static final <T> T withLock(SynchronousMutex synchronousMutex, Function0<? extends T> function0) {
        synchronousMutex.getClass();
        function0.getClass();
        synchronousMutex.lock();
        try {
            return function0.invoke();
        } finally {
            synchronousMutex.unlock();
        }
    }
}
