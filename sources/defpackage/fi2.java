package defpackage;

import androidx.work.ListenableWorker;
import com.google.common.util.concurrent.ListenableFuture;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fi2 implements Function1 {
    public final /* synthetic */ ListenableWorker a;
    public final /* synthetic */ ListenableFuture b;

    public fi2(ListenableWorker listenableWorker, ListenableFuture listenableFuture) {
        this.a = listenableWorker;
        this.b = listenableFuture;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        Throwable th = (Throwable) obj;
        if (th instanceof qh2) {
            this.a.stop(((qh2) th).a);
        }
        this.b.cancel(false);
        return w82.INSTANCE;
    }
}
