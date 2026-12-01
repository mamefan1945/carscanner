package defpackage;

import androidx.concurrent.futures.AbstractResolvableFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j0 {
    public static final j0 c = new j0();
    public volatile Thread a;
    public volatile j0 b;

    public j0() {
        AbstractResolvableFuture.f.o(this, Thread.currentThread());
    }
}
