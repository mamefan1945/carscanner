package defpackage;

import androidx.concurrent.futures.AbstractResolvableFuture;
import com.google.common.util.concurrent.ListenableFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h0 implements Runnable {
    public final AbstractResolvableFuture a;
    public final ListenableFuture b;

    public h0(AbstractResolvableFuture abstractResolvableFuture, ListenableFuture listenableFuture) {
        this.a = abstractResolvableFuture;
        this.b = listenableFuture;
    }

    @Override // java.lang.Runnable
    public final void run() {
        if (this.a.a != this) {
            return;
        }
        if (AbstractResolvableFuture.f.c(this.a, this, AbstractResolvableFuture.f(this.b))) {
            AbstractResolvableFuture.c(this.a);
        }
    }
}
