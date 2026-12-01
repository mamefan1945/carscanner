package defpackage;

import androidx.work.impl.utils.futures.AbstractFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t {
    public static final t c = new t();
    public volatile Thread a;
    public volatile t b;

    public t() {
        AbstractFuture.f.n(this, Thread.currentThread());
    }
}
