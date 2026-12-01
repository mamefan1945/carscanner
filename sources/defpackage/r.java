package defpackage;

import androidx.work.impl.utils.futures.AbstractFuture;
import com.google.common.util.concurrent.ListenableFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r implements Runnable {
    public final AbstractFuture a;
    public final ListenableFuture b;

    public r(AbstractFuture abstractFuture, ListenableFuture listenableFuture) {
        this.a = abstractFuture;
        this.b = listenableFuture;
    }

    @Override // java.lang.Runnable
    public final void run() {
        if (this.a.a != this) {
            return;
        }
        if (AbstractFuture.f.c(this.a, this, AbstractFuture.f(this.b))) {
            AbstractFuture.c(this.a);
        }
    }
}
